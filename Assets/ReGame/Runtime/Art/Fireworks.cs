using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>One static batch of 3D bursts. The shader integrates drag, gravity and trailing sparks.</summary>
    internal static class Fireworks
    {
        private readonly struct Shell
        {
            public readonly Vector3 Center;
            public readonly float Time, Speed;
            public readonly Color32 Color;
            public readonly bool Ring;
            public Shell(float at, Vector3 center, float speed, int color, bool ring = false)
            {
                Time = at;
                Center = center;
                Speed = speed;
                Color = C(color);
                Ring = ring;
            }
        }

        private static readonly Shell[] Shells =
        {
            new Shell(0,V(-18.6f,23.1f,34.2f),14.1f,0xff9459),
            new Shell(.43f,V(19.9f,26.7f,40.3f),16.4f,0x6fffe4,true),
            new Shell(1.74f,V(33.9f,18.8f,19.1f),9.41f,0xf769a2),
            new Shell(2.13f,V(-31.2f,18.1f,20.4f),11.1f,0x68cdff,true),
            new Shell(3.21f,V(-8.6f,34.7f,43.2f),16.9f,0xd99bff),
            new Shell(4.08f,V(14.2f,20.9f,25.4f),9.32f,0xffbf5f),
            new Shell(4.82f,V(-18.5f,25.4f,27.3f),12.9f,0xfe7589,true),
            new Shell(6.34f,V(22.9f,23.6f,35.2f),13.7f,0x7eceff),
            new Shell(6.62f,V(-40.5f,19.8f,4.7f),13.6f,0xfc757e),
            new Shell(7.93f,V(-24.7f,30.4f,42.7f),19,0x68ffce),
            new Shell(8.64f,V(11.9f,27.7f,43.7f),13.7f,0xff7d9c),
            new Shell(9.72f,V(43.5f,28.9f,-.9f),14.9f,0xffbd52,true),
            new Shell(10.8f,V(-16.9f,20.6f,37.3f),12.9f,0xffdb68,true),
            new Shell(11.31f,V(24.3f,28.1f,29.1f),16.2f,0xc098ff),
            new Shell(12.57f,V(-2.1f,35.1f,37.9f),14.6f,0xffb056)
        };
        public const float Period = 14.8f;
        public static readonly int Clock = Shader.PropertyToID("_WindFireworkTime");

        public static bool Sound(float previous, float now, out float pan)
        {
            pan = 0;
            if (now-previous > .18f) return false;
            foreach (var shell in Shells)
            {
                float delayed = shell.Time+.14f;
                if (Mathf.Repeat(now-delayed,Period) >= now-previous) continue;
                pan = Mathf.Clamp(shell.Center.x/47,-.79f,.79f);
                return true;
            }
            return false;
        }

        public static void Spawn(Transform root, Material paint)
        {
            var random = new System.Random(124);
            var centers = new List<Vector3>();
            var velocities = new List<Vector3>();
            var colors = new List<Color32>();
            var times = new List<Vector4>();
            var corners = new List<Vector2>();
            var indices = new List<int>();
            void Quad(Shell shell, Vector3 velocity, Color32 tint, float delay, float lifetime, float size)
            {
                int start = centers.Count;
                for (int i = 0; i < 4; i++)
                {
                    centers.Add(shell.Center);
                    velocities.Add(velocity);
                    colors.Add(tint);
                    times.Add(new Vector4(shell.Time,delay,lifetime,size));
                    corners.Add(new Vector2(i%2 == 0 ? -1 : 1,i < 2 ? -1 : 1));
                }
                indices.Add(start);
                indices.Add(start+1);
                indices.Add(start+2);
                indices.Add(start+2);
                indices.Add(start+1);
                indices.Add(start+3);
            }
            foreach (var shell in Shells)
            {
                int count = shell.Ring ? 69 : 94;
                for (int i = 0; i < count; i++)
                {
                    float h = 1-2*(i+.5f)/count;
                    Vector3 direction = Y(h)+Polar(i*2.399963f,Mathf.Sqrt(1-h*h));
                    float speed = shell.Speed*random.Range(.71f,1.08f);
                    bool rim = shell.Ring && i >= 15;
                    if (rim)
                    {
                        float angle = (i-15)*2*Mathf.PI/(count-15);
                        direction = Rot(12,-24,9)*V(Mathf.Cos(angle),Mathf.Sin(angle),0);
                        speed = shell.Speed;
                    }
                    else if (shell.Ring) speed *= .44f;
                    float size = random.Range(.156f,.278f);
                    float life = random.Range(1.19f,2.21f);
                    Color32 tint = i%6 == 1 || shell.Ring && !rim ? Cream : shell.Color;
                    for (int k = 0; k < 11; k++)
                        Quad(shell,direction*speed,tint,k*.029f,life,size*(k == 0 ? 1.32f : 1));
                }
                for (int k = 0; k < 27; k++)
                    Quad(shell,Vector3.zero,Gold,k*.011f,-1,.267f);
            }
            var batch = new Mesh { name = "Constellations",indexFormat = IndexFormat.UInt32 };
            batch.SetVertices(centers);
            batch.SetNormals(velocities);
            batch.SetColors(colors);
            batch.SetUVs(0,times);
            batch.SetUVs(1,corners);
            batch.SetTriangles(indices,0);
            batch.bounds = new Bounds(V(0,24,18),V(145,86,92));
            MeshDraft.Spawn(root,batch,paint,shadow:false);
        }
    }
}
