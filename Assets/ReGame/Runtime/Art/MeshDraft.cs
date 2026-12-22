using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Builds flat shaded triangles with per-vertex color, wind and emission; one draw per mesh pass.</summary>
    internal sealed class MeshDraft
    {
        private readonly List<Vector3> positions;
        private readonly List<Vector3> normals;
        private readonly List<Color32> colors;
        private readonly List<int> indices;
        private readonly List<Vector2> effects;
        private readonly Stack<Matrix4x4> matrices = new Stack<Matrix4x4>();
        private Matrix4x4 basis = Matrix4x4.identity;
        public int Count => positions.Count;
        // Positive values emit continuously. Negative values fade in with starlight.
        public float Glow;
        public float Wind;

        public MeshDraft(int capacity = 256)
        {
            positions = new List<Vector3>(capacity);
            normals = new List<Vector3>(capacity);
            indices = new List<int>(capacity);
            colors = new List<Color32>(capacity);
            effects = new List<Vector2>(capacity);
        }

        public void Push(Vector3 local, Quaternion? q = null, float scale = 1f)
        {
            matrices.Push(basis);
            basis *= Matrix4x4.TRS(local, q ?? Quaternion.identity, Vector3.one * scale);
        }

        public void Pop() => basis = matrices.Pop();

        private void Vertex(Vector3 p, Vector3 n, Color32 color, float weight)
        {
            positions.Add(basis.MultiplyPoint3x4(p));
            normals.Add(n);
            colors.Add(color);
            effects.Add(new Vector2(Wind * weight, Glow));
        }

        public void Tri(Vector3 a, Vector3 b, Vector3 c, Color32 color, Vector3 normal = default)
        {
            Tri(a, b, c, color, color, color, normal);
        }

        public void Tri(Vector3 a, Vector3 b, Vector3 c, Color32 ca, Color32 cb, Color32 cc,
            Vector3 normal = default, bool pinBase = false)
        {
            int first = positions.Count;
            Vector3 n = normal == default ? Vector3.Cross(b - a, c - a) : normal;
            n = basis.MultiplyVector(n).normalized;
            Vertex(a, n, ca, pinBase ? 0f : 1f);
            Vertex(b, n, cb, pinBase ? 0f : 1f);
            Vertex(c, n, cc, 1);
            indices.Add(first);
            indices.Add(first + 1);
            indices.Add(first + 2);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 color, Vector3 normal = default)
        {
            Quad(a, b, c, d, color, color, normal);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 low, Color32 high,
            Vector3 normal = default, bool pinBase = false)
        {
            int i = positions.Count;
            Vector3 n = normal == default ? Vector3.Cross(b - a, d - a) : normal;
            n = basis.MultiplyVector(n).normalized;
            Vertex(a, n, low, pinBase ? 0 : 1);
            Vertex(b, n, low, pinBase ? 0 : 1);
            Vertex(c, n, high, 1);
            Vertex(d, n, high, 1);
            indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
            indices.Add(i); indices.Add(i + 2); indices.Add(i + 3);
        }

        // Dimensions are full extents. The bottom receives a little baked sky occlusion.
        public void Block(Vector3 center, Vector3 size, Color32 color, Quaternion? rot = null)
        {
            var x = V(size.x * 0.5f, 0, 0);
            var y = Y(size.y * 0.5f);
            var z = V(0, 0, size.z * 0.5f);
            if (rot is Quaternion turn) { x = turn * x; y = turn * y; z = turn * z; }
            var a = center - x - y - z;
            var b = center + x - y - z;
            var c = center + x - y + z;
            var d = center - x - y + z;
            var h = 2 * y;
            Color32 bottom = Shade(color, 0.85f);
            Quad(a, d, d + h, a + h, bottom, color, -x);
            Quad(b, a, a + h, b + h, bottom, color, -z);
            Quad(c, b, b + h, c + h, bottom, color, x);
            Quad(d, c, c + h, d + h, bottom, color, z);
            Quad(a + h, d + h, c + h, b + h, color, y);
            Quad(a, b, c, d, bottom, -y);
        }

        public void Beam(Vector3 a, Vector3 b, float width, float depth, Color32 color)
        {
            var axis = b - a;
            if (axis.sqrMagnitude < 0.000001f) return;
            Vector3 up = Mathf.Abs(axis.normalized.y) > 0.995f ? Vector3.back : Vector3.up;
            Block((a + b) * 0.5f, V(width, depth, axis.magnitude), color, Quaternion.LookRotation(axis, up));
        }

        public void Pipe(Vector3 a, Vector3 b, float r, Color32 color, int sides = 7)
        {
            Cone(a, b, r, r, color, sides);
        }

        public void Cone(Vector3 a, Vector3 b, float r1, float r2, Color32 color, int sides = 7,
            float start = 0, Color32? cap = null)
        {
            Vector3 axis = b - a;
            if (axis.sqrMagnitude < 0.000001f) return;
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, axis);
            Vector3 from = rotation * Radial(start);
            for (int i = 0; i < sides; i++)
            {
                Vector3 to = rotation * Radial(start + (i + 1) * (Mathf.PI * 2 / sides));
                Vector3 v0 = a + from * r1, v1 = a + to * r1;
                Vector3 v2 = b + to * r2, v3 = b + from * r2;
                float slope = (r1 - r2) / axis.magnitude;
                Vector3 normal = (from + to).normalized + axis.normalized * slope;
                var face = Shade(color, 0.975f + Mathf.Sin(i * 5.45f) * 0.037f);
                if (r1 == 0) Tri(v0, v2, v3, face, normal);
                else if (r2 == 0) Tri(v0, v1, v2, face, normal);
                else Quad(v0, v1, v2, v3, Shade(face, 0.90f), face, normal);
                if (r1 > 0) Tri(a, v1, v0, Shade(color, 0.80f), -axis);
                if (r2 > 0) Tri(b, v3, v2, cap ?? color, axis);
                from = to;
            }
        }

        // A twisted stack of rings gives trees, stone and clouds different silhouettes without imported meshes.
        public void Gem(Vector3 center, Vector3 radius, Color32 color, int sides = 7, int bands = 4,
            float roughness = 0.08f, Quaternion? rot = null)
        {
            float phase = center.x * 1.7f + center.y * 0.9f + center.z * 1.2f;
            Vector3 Point(int i, int row)
            {
                if (row == 0) return center - (rot.HasValue ? rot.Value * Y(radius.y) : Y(radius.y));
                if (row == bands) return center + (rot.HasValue ? rot.Value * Y(radius.y) : Y(radius.y));
                float t = row * Mathf.PI / bands;
                float arc = (i % sides + row * 0.43f) * (Mathf.PI * 2 / sides) + phase;
                float noise = Mathf.Sin((i % sides) * 31.7f + row * 7.123f + phase) * roughness;
                Vector3 d = Polar(arc, Mathf.Sin(t) * (1 + noise)) + Y(-Mathf.Cos(t) + noise * 0.32f);
                d.Scale(radius);
                return center + (rot.HasValue ? rot.Value * d : d);
            }
            for (int j = 0; j < bands; j++)
            {
                var a = Point(0, j);
                var b = Point(0, j + 1);
                for (int i = 1; i <= sides; i++)
                {
                    var c = Point(i, j);
                    var d = Point(i, j + 1);
                    float light = 0.81f + 0.25f * (j + 0.5f) / bands;
                    if (j != 0) Tri(a, c, b, Shade(color, light + 0.024f * Mathf.Sin(i * 5)));
                    if (j != bands - 1) Tri(c, d, b, Shade(color, light + 0.049f * Mathf.Sin(i * 13.8f)));
                    a = c;
                    b = d;
                }
            }
        }

        public void Ring(Vector3 center, Vector3 normal, float radius, float width, Color32 color, int steps = 32,
            float start = 0, float arc = Mathf.PI * 2)
        {
            var q = Quaternion.FromToRotation(Vector3.up, normal);
            var a = q * Radial(start);
            for (int i = 1; i <= steps; i++)
            {
                Vector3 b = q * Radial(start + i * arc / steps);
                Quad(center + a * (radius - width), center + a * radius, center + b * radius,
                    center + b * (radius - width), color, normal);
                a = b;
            }
        }

        public Mesh Bake(string name, bool mutable = false)
        {
            var mesh = new Mesh { name = name };
            if (mutable) mesh.MarkDynamic();
            Write(mesh);
            return mesh;
        }

        public void Clear()
        {
            positions.Clear();
            normals.Clear();
            colors.Clear();
            effects.Clear();
            indices.Clear();
            Glow = Wind = 0;
        }

        public void Write(Mesh mesh)
        {
            mesh.Clear();
            IndexFormat format = Count > 65534 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            if (mesh.indexFormat != format) mesh.indexFormat = format;
            if (Count == 0) return;
            mesh.SetVertices(positions);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetUVs(0, effects);
            mesh.SetTriangles(indices, 0);
        }

        public Transform Spawn(Transform parent, string name, Material material, bool collision = false,
            bool shadow = true, bool mutable = false)
        {
            return Spawn(parent,Bake(name,mutable),material,collision,shadow,mutable);
        }

        public static Transform Spawn(Transform parent, Mesh mesh, Material material, bool collision = false,
            bool shadow = true, bool mutable = false)
        {
            // Initialize the owner while active. An unseen model under an inactive parent would
            // otherwise miss OnDestroy and leak its native mesh when the player changes tools.
            var root = Node(null, mesh.name);
            var go = root.gameObject;
            go.AddComponent<RuntimeMesh>().Value = mesh;
            if (parent) root.SetParent(parent,false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            if (!shadow) renderer.shadowCastingMode = ShadowCastingMode.Off;
            if (collision) go.AddComponent<MeshCollider>().sharedMesh = mesh;
            // Static geometry stays on the GPU. Collider cooking and animated vertices need a CPU copy.
            else if (!mutable && mesh.vertexCount > 0) mesh.UploadMeshData(true);
            return root;
        }
    }
}
