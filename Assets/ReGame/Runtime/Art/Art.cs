using System;
using UnityEngine;
using UnityEngine.Rendering;
using Random = System.Random;

namespace ReGame
{
    internal static class Art
    {
        public static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        public static Vector3 Y(float y) => new Vector3(0, y, 0);
        public static Quaternion Turn(float degrees) => Quaternion.Euler(0, degrees, 0);
        public static Quaternion Rot(float x, float y, float z) => Quaternion.Euler(x, y, z);
        public static Vector3 Radial(float angle) => V(Mathf.Sin(angle), 0, Mathf.Cos(angle));
        public static Vector3 Polar(float angle, float radius) => Radial(angle) * radius;
        public static Vector3 Flat(this Vector3 v) => V(v.x, 0, v.z);
        public static Color32 C(int rgb, byte a = 255) =>
            new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, a);

        public static Color32 Shade(Color32 c, float factor)
        {
            return new Color32((byte)Mathf.Clamp(c.r * factor, 0, 255), (byte)Mathf.Clamp(c.g * factor, 0, 255),
                (byte)Mathf.Clamp(c.b * factor, 0, 255), c.a);
        }

        public static float Range(this Random r, float min, float max) => min + (float)r.NextDouble() * (max - min);
        public static T OneOf<T>(this Random r, params T[] options) => options[r.Next(options.Length)];

        public static readonly Color32
            Ink = C(0x283046), Iron = C(0x425375), Metal = C(0x91aebd), Steel = C(0xd1e5ed),
            Bark = C(0x714335), Walnut = C(0x914932), Oak = C(0xc07844), Pine = C(0xe8a865),
            Cream = C(0xffe7b6), Paper = C(0xfff2d9), Gold = C(0xf6b445), Brass = C(0xc48034),
            Red = C(0xcd4434), Coral = C(0xf16b3b), Teal = C(0x168784), LightTeal = C(0x45ccad),
            Aqua = C(0x7ffff1), Slate = C(0x53647a), Stone = C(0x969698), Sandstone = C(0xe0c59a),
            Leaf = C(0x57903d), Mint = C(0x83d550), Violet = C(0x8151c4);

        public static Transform Node(Transform parent, string name, Vector3 p = default, Quaternion? q = null)
        {
            var child = new GameObject(name).transform;
            if (parent) child.SetParent(parent, false);
            child.localPosition = p;
            if (q.HasValue) child.localRotation = q.Value;
            return child;
        }

        public static BoxCollider Box(Transform parent, Vector3 center, Vector3 size)
        {
            var collider = parent.gameObject.AddComponent<BoxCollider>();
            collider.center = center;
            collider.size = size;
            return collider;
        }

        public static CapsuleCollider Capsule(Transform parent, float radius, float height, float bottom = 0)
        {
            var collider = parent.gameObject.AddComponent<CapsuleCollider>();
            collider.center = Y(bottom + height * 0.5f);
            collider.radius = radius;
            collider.height = height;
            return collider;
        }
    }

    /// <summary>Materials are shared for the life of the player. All source colors are sRGB.</summary>
    internal sealed class Palette : IDisposable
    {
        public readonly Material Surface = Create("WindrestSurface");
        public readonly Material Sky = Create("WindrestSky");
        public readonly Material Mist = Create("WindrestMist");
        public readonly Material Sparks = Create("WindrestMist");
        public readonly Material Preview = Create("WindrestMist");
        public readonly Material FoliagePreview = Create("WindrestMist");
        public readonly Material Beam = Create("WindrestBeacon");
        public readonly Material Tide = Create("WindrestTide");
        public readonly Material Falls = Create("WindrestFalls");
        public readonly Material Atelier = Create("WindrestAtelier");
        public readonly Material Pyrotechnics = Create("WindrestFireworks");
        public readonly Material Paper = Create("WindrestPaper");

        public Palette()
        {
            Sparks.SetFloat("_Glow",2.45f);
            Preview.SetFloat("_Outline",.56f);
            Preview.SetFloat("_Glow",1.34f);
            // Each leaf cluster has several front and back faces. A light tint keeps the plan visible.
            FoliagePreview.SetColor("_Tint",new Color(1,1,1,.052f));
        }

        private static Material Create(string name)
        {
            var shader = Resources.Load<Shader>(name);
            if (shader == null) throw new InvalidOperationException($"Missing shader: {name}");
            return new Material(shader) { name = name };
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(Surface);
            UnityEngine.Object.Destroy(Sky);
            UnityEngine.Object.Destroy(Mist);
            UnityEngine.Object.Destroy(Sparks);
            UnityEngine.Object.Destroy(Preview);
            UnityEngine.Object.Destroy(FoliagePreview);
            UnityEngine.Object.Destroy(Beam);
            UnityEngine.Object.Destroy(Falls);
            UnityEngine.Object.Destroy(Tide);
            UnityEngine.Object.Destroy(Atelier);
            UnityEngine.Object.Destroy(Pyrotechnics);
            UnityEngine.Object.Destroy(Paper);
        }
    }
}
