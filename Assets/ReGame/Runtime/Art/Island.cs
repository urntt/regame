using ReGame.Core;
using UnityEngine;
using Random = System.Random;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>All landmarks, terrain vertices and loose detail sample the same ground function.</summary>
    internal sealed class Island
    {
        public readonly Region Zone;
        public readonly float Radius;
        public readonly Transform Root;
        public readonly Palette Paint;
        public readonly Random Rng;
        public static readonly Vector3 BridgeHead = V(-9.4f,0,16.35f);
        public static readonly Vector3 BridgeAxis = Turn(-29)*Vector3.forward;
        public static readonly Vector3 BeaconPoint = BridgeHead+BridgeAxis*31.6f+Y(5.24f);

        public Island(Region zone, Transform root, Palette paint)
        {
            Zone = zone;
            Root = root;
            Paint = paint;
            Radius = zone switch
            {
                Region.Harbor => 33,
                Region.Wilds => 53,
                Region.Vault => 26,
                Region.Tideforge => 20,
                _ => 31
            };
            Rng = new Random(2237 + (int)zone * 104729);
        }

        public float Rim(float angle)
        {
            float jag = Mathf.Sin(angle * 5f + 1f) * 0.065f + Mathf.Sin(angle * 11f) * 0.038f
                + Mathf.Sin(angle * 3f) * 0.055f + Mathf.Cos(angle * 19f) * 0.024f;
            return Radius * (1 + jag);
        }

        public Vector3 Point(float x, float z) => V(x, Height(x, z), z);

        public float Height(float x, float z)
        {
            if (Zone == Region.Tideforge) return 0;
            float radius = Mathf.Sqrt(x * x + z * z);
            if (Zone == Region.Vault) return radius < 19 ? 0 : (radius - 19) * 0.08f;
            float t = radius / Radius;
            if (Zone == Region.Home && Mathf.Abs(x) < 16.5f && Mathf.Abs(z) < 13.5f) return 0;
            if (Zone == Region.Harbor)
            {
                if (t < .69f) return 0;
                // Level approach to the western pier.
                if (x < 0 && Mathf.Abs(z-1.5f) < 7) return 0;
            }
            float h = (Mathf.PerlinNoise(x * 0.074f + 51f, z * 0.074f + 37f) - 0.47f) * 1.6f
                + (Mathf.PerlinNoise(x * 0.035f + 33f, z * 0.035f + 71f) - 0.40f) * 2.8f;
            if (Zone == Region.Wilds)
            {
                float hill = Mathf.SmoothStep(0, 1, (radius - 6) / 21);
                return hill * (h * 1.72f + Mathf.Max(0, z - 8) * 0.134f - 0.5f);
            }
            float edge = Zone == Region.Home
                ? Mathf.Max(Mathf.Abs(x) - 16.5f, Mathf.Abs(z) - 13.5f)
                : Mathf.Min(radius - Radius * .69f, x < 0 ? Mathf.Abs(z-1.5f)-7 : radius);
            float rise = Mathf.Clamp01(1 - V(x - 16, 0, z - 17).magnitude / 13);
            float ground = Mathf.SmoothStep(0, 1, edge / 7) * (h + rise * 3.2f);
            if (Zone == Region.Home && x < 0 && z > 12.5f)
            {
                var delta = V(x,0,z)-BridgeHead;
                float along = Mathf.Clamp(Vector3.Dot(delta,BridgeAxis),0,17);
                float clearance = (delta-along*BridgeAxis).magnitude;
                ground *= Mathf.SmoothStep(0,1,(clearance-2.1f)/3);
            }
            return ground;
        }

        public float Trail(float x, float z)
        {
            if (Zone == Region.Vault) return 0;
            float r = Mathf.Sqrt(x * x + z * z);
            if (Zone == Region.Harbor) return Mathf.Min(Mathf.Abs(x), Mathf.Abs(z), Mathf.Abs(r - 9.5f));
            float center = Mathf.Abs(x - Mathf.Sin(z * 0.34f) * 0.8f);
            float fork = Mathf.Abs(0.59f * x - z + 4.3f) * 0.85f;
            float left = Mathf.Abs(-0.58f * x - z + 5f) * 0.86f;
            if (Zone == Region.Home)
            {
                if (x > 0 && x < 18 && z > 0.8f) center = Mathf.Min(center, fork);
                if (x < 0 && x > -12 && z > 1.4f) center = Mathf.Min(center, left);
                if (x < -4 && z > 9)
                {
                    var delta = V(x,0,z)-BridgeHead;
                    float along = Mathf.Clamp(Vector3.Dot(delta,BridgeAxis),-6.2f,14f);
                    float approach = (delta-along*BridgeAxis).magnitude;
                    if (z > 23) return approach;
                    center = Mathf.Min(center,approach);
                }
                return z < -13 || z > 23 ? 20 : center;
            }
            float ring = Mathf.Abs(r - 28 - Mathf.Sin(x * 0.15f) * 2.0f);
            return Mathf.Min(center, Mathf.Min(ring, Mathf.Min(fork, left)));
        }

        private Color32 TopColor(Vector3 p)
        {
            if (Zone == Region.Vault)
            {
                float distance = p.magnitude;
                var c = distance < 16 ? C(0x776e9a) : C(0x514567);
                return Shade(c, Rng.Range(0.89f, 1.05f));
            }
            float noise = Mathf.PerlinNoise(131 + p.x * 0.108f, 6 + p.z * 0.108f);
            var grass = Zone == Region.Wilds
                ? Color32.Lerp(C(0x408058), C(0xc2c65a), noise)
                : Color32.Lerp(C(0x67ab53), C(0xcfe45b), noise);
            float path = Trail(p.x, p.z);
            var dust = Zone == Region.Harbor ? C(0xdab48f) : C(0xe9be79);
            float strength = Mathf.SmoothStep(1, 0, (path - 0.68f - noise * 0.58f) / 0.62f);
            return Shade(Color32.Lerp(grass, dust, strength), Rng.Range(0.972f, 1.035f));
        }

        public void Terrain()
        {
            var mesh = new MeshDraft(50000);
            const int divisions = 144;
            int rings = Mathf.RoundToInt(Radius * 1.32f);
            var inner = new Vector3[divisions];
            var outer = new Vector3[divisions];
            var colors = new Color32[divisions];
            var next = new Color32[divisions];
            // All triangles in the first fan share a single point. Varying its color makes a visible pinwheel.
            for (int i = 0; i < divisions; i++)
            {
                Color32 sample = TopColor(Vector3.zero);
                colors[i] = i == 0 ? sample : colors[0];
            }
            for (int ring = 1; ring <= rings; ring++)
            {
                for (int i = 0; i < divisions; i++)
                {
                    float angle = (i + (ring % 2) * 0.49f) * Mathf.PI * 2 / divisions;
                    float r = ring / (float)rings;
                    Vector3 p = Polar(angle, r * Mathf.Lerp(Radius, Rim(angle), r * r));
                    p.y = Height(p.x, p.z);
                    outer[i] = p;
                    next[i] = TopColor(p);
                }
                for (int i = 0; i < divisions; i++)
                {
                    int j = (i + 1) % divisions;
                    mesh.Tri(inner[i], outer[i], outer[j], colors[i], next[i], next[j]);
                    if (ring != 1) mesh.Tri(inner[i], outer[j], inner[j], colors[i], next[j], colors[j]);
                }
                (inner, outer) = (outer, inner);
                (colors, next) = (next, colors);
            }
            mesh.Spawn(Root, "Highland", Paint.Surface, true);

            var cliff = new MeshDraft(6800);
            for (int layer = 0; layer < 5; layer++)
            {
                for (int i = 0; i < divisions; i++)
                {
                    float angle = i * Mathf.PI * 2 / divisions;
                    float reach = layer switch { 0 => 1, 1 => 0.99f, 2 => 0.80f, 3 => 0.58f, _ => 0.17f };
                    float depth = layer switch { 0 => 0.52f, 1 => 2.2f, 2 => 6f, 3 => 13f, _ => 24f };
                    float progress = layer * 0.25f;
                    outer[i] = Polar(angle, Rim(angle) * reach * Rng.Range(0.985f - progress * 0.08f, 1.017f));
                    outer[i].y = layer == 0 ? inner[i].y - depth :
                        -depth * Rng.Range(0.84f, 1.2f) + Mathf.Min(0, inner[i].y + depth * 0.5f);
                    next[i] = layer == 0 ?
                        (Zone == Region.Vault ? C(0x423856) : C(0x5d863a)) :
                        Shade(Color32.Lerp(C(0xa8785b), C(0x3a3857), progress), Rng.Range(0.7f, 1.18f));
                }
                for (int i = 0; i < divisions; i++)
                {
                    int j = (i + 1) % divisions;
                    cliff.Tri(inner[i], outer[i], outer[j], colors[i], next[i], next[j]);
                    cliff.Tri(inner[i], outer[j], inner[j], colors[i], next[j], colors[j]);
                    if (layer == 4) cliff.Tri(outer[j], outer[i], Y(-24), next[i]);
                }
                (inner, outer) = (outer, inner);
                (colors, next) = (next, colors);
            }
            cliff.Spawn(Root, "Cliffs", Paint.Surface);
        }
    }
}
