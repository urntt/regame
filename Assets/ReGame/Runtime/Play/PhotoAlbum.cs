using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ReGame.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ReGame
{
    /// <summary>Only local screenshots from this game. A single decoded texture is resident while browsing.</summary>
    internal sealed class PhotoAlbum : IDisposable
    {
        private readonly struct Entry
        {
            public readonly string Path;
            public readonly Region Region;
            public readonly DateTime Taken;
            public Entry(string path, Region region, DateTime taken)
            {
                Path = path;
                Region = region;
                Taken = taken;
            }
        }

        private const string Stamp = "yyyyMMdd-HHmmss-fff";
        private readonly List<Entry> photos = new List<Entry>();
        private readonly string directory;
        public int Index { get; private set; }
        public int Count => photos.Count;
        public Texture2D Image { get; private set; }
        public string FileName => Path.GetFileName(photos[Index].Path);
        public Region Region => photos[Index].Region;
        public DateTime Taken => photos[Index].Taken;

        public PhotoAlbum(string directory) => this.directory = directory;

        private static bool ReadName(string path, out Entry entry)
        {
            entry = default;
            string[] parts = Path.GetFileNameWithoutExtension(path).Split('-');
            if (parts.Length != 6 || parts[0] != "Windrest" ||
                !Guid.TryParseExact(parts[5],"N",out _) ||
                !Enum.TryParse<Region>(parts[4],out var region) || region.ToString() != parts[4] ||
                !Enum.IsDefined(typeof(Region),region) ||
                !DateTime.TryParseExact(parts[1]+"-"+parts[2]+"-"+parts[3],Stamp,CultureInfo.InvariantCulture,
                    DateTimeStyles.None,out var when)) return false;
            entry = new Entry(path,region,when);
            return true;
        }

        public void Scan()
        {
            Dispose();
            if (!Directory.Exists(directory)) return;
            foreach (string path in Directory.EnumerateFiles(directory,"Windrest-*.png"))
                if (ReadName(path,out var photo)) photos.Add(photo);
            photos.Sort((a,b) => string.CompareOrdinal(b.Path,a.Path));
            if (Count > 0) Select(0);
        }

        private static int ReadInt(byte[] bytes, int at) =>
            bytes[at]<<24 | bytes[at+1]<<16 | bytes[at+2]<<8 | bytes[at+3];

        public void Select(int delta)
        {
            if (Count == 0) return;
            Index = (Index+delta+Count)%Count;
            if (Image) Object.Destroy(Image);
            Image = null;
            string path = photos[Index].Path;
            var file = new FileInfo(path);
            if (!file.Exists || file.Length < 45 || file.Length > 160L*1024*1024) return;
            byte[] bytes = File.ReadAllBytes(path);
            if (bytes.Length < 45 || ReadInt(bytes,0) != unchecked((int)0x89504e47) ||
                ReadInt(bytes,4) != 0x0d0a1a0a || ReadInt(bytes,12) != 0x49484452) return;
            int width = ReadInt(bytes,16), height = ReadInt(bytes,20);
            if (width < 1 || height < 1 || width > SystemInfo.maxTextureSize || height > SystemInfo.maxTextureSize ||
                (long)width*height > 40_000_000) return;
            var texture = new Texture2D(2,2,TextureFormat.RGBA32,false) { name = "Travel photo" };
            try
            {
                if (texture.LoadImage(bytes,true)) Image = texture;
            }
            finally
            {
                if (Image == null) Object.Destroy(texture);
            }
        }

        /// <summary>Publish only complete captures and never replace an existing file.</summary>
        public void Save(Texture2D image, Region region)
        {
            if (image == null || !Enum.IsDefined(typeof(Region),region)) throw new ArgumentException("Invalid photo.");
            string when = DateTime.Now.ToString(Stamp,CultureInfo.InvariantCulture);
            string name = $"Windrest-{when}-{region}-{Guid.NewGuid():N}.png";
            string final = Path.Combine(directory,name);
            string pending = final+".pending";
            Directory.CreateDirectory(directory);
            byte[] png = image.EncodeToPNG();
            if (png == null || png.Length == 0) throw new IOException("Screenshot encoding failed.");
            using (var stream = new FileStream(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                stream.Write(png,0,png.Length);
            File.Move(pending,final);
        }

        public void Dispose()
        {
            if (Image) Object.Destroy(Image);
            Image = null;
            Index = 0;
            photos.Clear();
        }
    }
}
