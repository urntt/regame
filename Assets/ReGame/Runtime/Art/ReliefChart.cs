using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Draw the invariant landscape once. Interactive markers and structures are separate overlays.</summary>
    internal sealed class ReliefChart
    {
        private const int Size = 448;
        private static readonly Color32
            Deep = C(0x103246), Marine = C(0x195968), Shelf = C(0x328c99),
            Shoal = C(0x9cd7c8), Sand = C(0xe6d18e), Path = C(0xe2c481),
            Forest = C(0x327661), Meadow = C(0x94bd69), Hill = C(0xb7bf81);

        private readonly Color32[] colors = new Color32[Size*Size];
        private readonly float[] south = new float[Size];
        private int row;
        public float Progress => (float)row/Size;

        // Yield at scan line boundaries. Only upload the completed texture to the GPU.
        public Texture2D Draw(Island land, ChartGrid grid, long until)
        {
            float step = grid.Width/Size;
            while (row < Size)
            {
                int j = row++;
                float west = 0;
                Vector3 start = grid.Ground(new Vector2(.5f/Size,1-(j+.5f)/Size));
                float z = start.z;
                bool horizontal = Mathf.Repeat(z+.5f*step,10) < step;
                for (int i = 0; i < Size; i++)
                {
                    float x = start.x+i*step;
                    var kind = grid.Surface(x,z,out float height,out float rim);
                    Color32 color;
                    if (kind == SurfaceKind.Sky)
                    {
                        float depth = -rim;
                        color = Color32.Lerp(Marine,Deep,depth/12);
                        if (depth <= 2) color = Color32.Lerp(Shelf,Marine,depth*.5f);
                        if (depth < step*2 || Mathf.Abs(depth-3.53f) < step*.68f ||
                            Mathf.Abs(depth-1.73f) < step*.64f)
                            color = Color32.Lerp(color,Shoal,depth < 1 ? .67f : .255f);
                        if (horizontal || Mathf.Repeat(x+step*.5f,10) < step)
                            color = Color32.Lerp(color,Shoal,.118f);
                    }
                    else if (kind == SurfaceKind.Deck)
                        color = (i+j)%5 == 0 ? C(0x855436) : C(0xc7904e);
                    else if (rim < step*1.42f) color = C(0x243e43);
                    else if (rim < .84f) color = Sand;
                    else if (kind == SurfaceKind.Headland)
                    {
                        float r = BeaconArt.HeadlandRadius-rim;
                        color = r < 5.8f ? Sand : Meadow;
                    }
                    else if (land.Zone == Region.Vault)
                    {
                        float r = Mathf.Sqrt(x*x+z*z);
                        color = Color32.Lerp(C(0x685283),C(0x312e5c),r/20);
                        if (Mathf.Abs(r-16) < .29f || Mathf.Abs(r-5) < .17f) color = Sand;
                        if (Mathf.Abs(x) < 1.83f && z < 0) color = C(0x8878a0);
                    }
                    else
                    {
                        float noise = Mathf.PerlinNoise(x*.158f+15,z*.158f+29);
                        bool wild = land.Zone == Region.Wilds;
                        color = Color32.Lerp(Forest,Meadow,wild ? .04f+noise*.82f : .36f+noise*.69f);
                        float gradient = (south[i]-west)/step;
                        color = Color32.Lerp(color,Hill,(height-1.35f)*.146f);
                        color = Shade(color,1+Mathf.Clamp(gradient*.217f,-.22f,.22f));
                        if (Mathf.Abs(height) > .16f && Mathf.Repeat(height,1.85f) < .083f)
                            color = Shade(color,.81f);
                        if (land.Zone == Region.Harbor)
                        {
                            float radius = Mathf.Sqrt(x*x+z*z);
                            if (radius < 14.3f) color = C(0xcd986c);
                            if (Mathf.Abs(radius-9.5f) < .49f) color = C(0xf9db98);
                        }
                        float path = land.Trail(x,z);
                        color = Color32.Lerp(color,Path,Mathf.Clamp01((1.32f-path+noise*.37f)*1.83f));
                        if (land.Zone == Region.Harbor && x*x+z*z < 2.76f*2.76f)
                            color = x*x+z*z < 2.4f*2.4f ? C(0x49b9af) : Cream;
                    }
                    south[i] = west = height;
                    int grain = ((i*132721+j*31397)^(i*j*827)) & 15;
                    colors[i+j*Size] = Shade(color,.971f+.004f*grain);
                }
                if (System.Diagnostics.Stopwatch.GetTimestamp() >= until) return null;
            }
            var image = new Texture2D(Size,Size,TextureFormat.RGBA32,true)
            {
                name = "Relief / "+land.Zone, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            };
            image.SetPixels32(colors);
            image.Apply(true,true);
            return image;
        }
    }
}
