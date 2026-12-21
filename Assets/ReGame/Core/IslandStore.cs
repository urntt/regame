using System;
using System.IO;
using System.Text;

namespace ReGame.Core
{
    public enum LoadState { Empty, Ready, Recovered, Damaged, Newer, Inaccessible }

    /// <summary>
    /// Transactional single-slot storage. The platform supplies the profile codec and directory.
    /// An unrecognized or unreadable save blocks writes. Recovery preserves the original for inspection.
    /// </summary>
    public sealed class IslandStore
    {
        private readonly string directory;
        private readonly Func<Profile, string> encode;
        private readonly Func<string, Profile> decode;
        private readonly string path;
        private bool writable;
        private bool recovering;
        private bool restorePending;
        private byte[] observed;
        private byte[] beforeMigration;
        private int previousVersion;
        private long observedSize;
        public const int MaxFileBytes = 4 * 1024 * 1024;

        public IslandStore(string directory, Func<Profile, string> encode, Func<string, Profile> decode)
        {
            this.directory = directory ?? throw new ArgumentNullException(nameof(directory));
            this.encode = encode ?? throw new ArgumentNullException(nameof(encode));
            this.decode = decode ?? throw new ArgumentNullException(nameof(decode));
            path = Path.Combine(directory, "island.json");
        }

        private LoadState Inspect(string file, out Profile profile)
        {
            profile = null;
            try
            {
                var info = new FileInfo(file);
                if (file == path)
                {
                    observed = null;
                    observedSize = info.Exists ? info.Length : -1;
                }
                if (!info.Exists) return LoadState.Empty;
                if (info.Length < 2 || info.Length > MaxFileBytes) return LoadState.Damaged;
                byte[] bytes = File.ReadAllBytes(file);
                if (file == path) observed = bytes;
                string json = new UTF8Encoding(false, true).GetString(bytes).Trim().TrimStart('\uFEFF');
                if (!json.EndsWith("}", StringComparison.Ordinal)) return LoadState.Damaged;
                var parsed = decode(json);
                if (parsed == null) return LoadState.Damaged;
                if (parsed.Schema > Profile.Version) return LoadState.Newer;
                int source = parsed.Schema;
                if (!parsed.Migrate() || !parsed.IsValid()) return LoadState.Damaged;
                if (source != Profile.Version)
                {
                    beforeMigration = bytes;
                    previousVersion = source;
                }
                profile = parsed;
                return LoadState.Ready;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                return LoadState.Inaccessible;
            }
            catch (Exception e) when (e is ArgumentException || e is FormatException || e is OverflowException)
            {
                return LoadState.Damaged;
            }
        }

        /// <summary>Read primary, then the last confirmed version or a complete first save interrupted before rename.</summary>
        public LoadState Load(out Profile result)
        {
            writable = recovering = restorePending = false;
            beforeMigration = null;
            LoadState state = Inspect(path, out result);
            if (state == LoadState.Ready) { writable = true; return state; }
            if (state == LoadState.Newer || state == LoadState.Inaccessible) return state;
            foreach (string suffix in new[] { ".bak", ".pending" })
            {
                var other = Inspect(path + suffix, out result);
                if (other == LoadState.Ready)
                {
                    writable = recovering = true;
                    restorePending = suffix == ".pending";
                    return LoadState.Recovered;
                }
                if (other == LoadState.Newer || other == LoadState.Inaccessible) return other;
                if (other == LoadState.Damaged) state = LoadState.Damaged;
            }
            writable = state == LoadState.Empty;
            return state;
        }

        private void CheckUnchanged()
        {
            var current = new FileInfo(path);
            if ((current.Exists ? current.Length : -1) != observedSize ||
                (observed != null && !observed.AsSpan().SequenceEqual(File.ReadAllBytes(path))))
                throw new IOException("Another session changed this island.");
        }

        /// <summary>Save a validated profile or throw an IO/format error without discarding the last good copy.</summary>
        public void Save(Profile profile)
        {
            if (!writable) throw new InvalidOperationException("Load the slot and resolve any failure before saving.");
            if (profile == null || !profile.IsValid()) throw new ArgumentException("Invalid island profile.");
            string json = encode(profile);
            var bytes = Encoding.UTF8.GetBytes(json);
            if (bytes.Length > MaxFileBytes) throw new InvalidDataException("Island exceeds the save file limit.");
            Directory.CreateDirectory(directory);
            using var access = new FileStream(directory + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            CheckUnchanged();
            if (beforeMigration != null)
            {
                // Automatic saves rotate .bak quickly. Keep the pre-upgrade bytes separately.
                using (var output = new FileStream(UniqueName("v"+previousVersion),FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {
                    output.Write(beforeMigration,0,beforeMigration.Length);
                    output.Flush(true);
                }
                beforeMigration = null;
            }
            string pending = path + ".pending";
            if (restorePending)
            {
                // A second interruption must leave this first valid save discoverable by Load.
                if (File.Exists(path + ".bak")) File.Move(path + ".bak", UniqueName("backup"));
                File.Move(pending, path + ".bak");
                restorePending = false;
            }
            else if (recovering && File.Exists(pending)) File.Move(pending, UniqueName("pending"));
            using (var stream = new FileStream(pending, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
            if (File.Exists(path))
                File.Replace(pending, path, recovering ? UniqueName("previous") : path + ".bak");
            else
                File.Move(pending, path);
            observed = bytes;
            observedSize = bytes.Length;
            recovering = false;
        }

        private string UniqueName(string purpose) => path + "." + purpose + "-" + Guid.NewGuid().ToString("N");

        /// <summary>Move the entire slot, including backups, to a new, non-overwriting sibling directory.</summary>
        public void Archive()
        {
            if (Directory.Exists(directory))
            {
                using var access = new FileStream(directory + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                CheckUnchanged();
                string target = directory + "-archive-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-"
                    + Guid.NewGuid().ToString("N").Substring(0, 6);
                Directory.Move(directory, target);
            }
            writable = false;
            recovering = false;
        }
    }
}
