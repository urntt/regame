using System.Collections.Generic;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Short lived feedback batches. Only the two shared meshes are updated during play.</summary>
    internal sealed partial class Effects
    {
        private struct Particle
        {
            public Vector3 Point, Velocity;
            public float Remaining, Span, Width, Gravity;
            public Color32 Color;
        }

        private struct Wave
        {
            public Vector3 Point, Normal;
            public float Age, Span, Start, Arc, Size;
            public Color32 Color;
        }

        private struct Label
        {
            public Vector3 Point, Velocity;
            public float Time, Size;
            public string Text;
            public Color Color;
        }

        private readonly List<Particle> particles = new List<Particle>(256);
        private readonly List<Wave> waves = new List<Wave>(24);
        private readonly List<Label> labels = new List<Label>(24);
        private readonly MeshDraft drawing = new MeshDraft(8000);
        private readonly Mesh sparks;
        public readonly MeshDraft Hints = new MeshDraft(6000);
        private readonly Mesh hints;
        private readonly System.Random random = new System.Random(123);
        private readonly Camera camera;
        private bool empty = true, noHints = true;
        private Vector3 streamOrigin, streamDirection;
        private float streamAge, streamLength;

        public Effects(Transform parent, Camera camera, Palette paint)
        {
            this.camera = camera;
            sparks = drawing.Spawn(parent,"Sparks",paint.Sparks,false,false,mutable:true).GetComponent<RuntimeMesh>().Value;
            hints = Hints.Spawn(parent,"Interaction",paint.Mist,false,false,mutable:true).GetComponent<RuntimeMesh>().Value;
        }

        public void Reset()
        {
            particles.Clear();
            waves.Clear();
            labels.Clear();
            streamLength = plumeLength = 0;
            drawing.Clear();
            sparks.Clear();
            Hints.Clear();
            hints.Clear();
            empty = noHints = true;
        }

        public void SubmitHints()
        {
            if (!noHints || Hints.Count != 0) Hints.Write(hints);
            noHints = Hints.Count == 0;
            Hints.Clear();
        }

        public void Scatter(Vector3 point, Color32 c, int count = 10, float strength = 1, float gravity = 10)
        {
            for (int i = 0; i < count && particles.Count < 400; i++)
            {
                float t = random.Range(.32f,.69f);
                particles.Add(new Particle
                {
                    Point = point + Polar(i * 2.4f,.18f),
                    Velocity = (Polar(random.Range(0,6.28f),random.Range(.68f,3.5f)) +
                        Y(random.Range(1.2f,4.1f))) * strength,
                    Remaining = t, Span = t, Width = random.Range(.029f,.084f) * Mathf.Sqrt(strength),
                    Color = i%5 == 0 ? Cream : c, Gravity = gravity
                });
            }
        }

        public void Pulse(Vector3 point, Color32 color, float radius = 2, float duration = .44f)
        {
            waves.Add(new Wave
            {
                Point = point, Normal = Vector3.up, Size = radius, Color = color,
                Arc = Mathf.PI*2, Span = duration
            });
        }

        public void Slash(Vector3 point, Vector3 facing, Color32 color, int stage, float size)
        {
            float angle = Mathf.Atan2(facing.x,facing.z);
            float bank = stage == 2 ? -.48f : stage == 3 ? .12f : .36f;
            float arc = stage == 2 ? -2.46f : stage == 3 ? 3.01f : 2.26f;
            waves.Add(new Wave
            {
                Point = point, Normal = (Vector3.up+Polar(angle+Mathf.PI/2,bank)).normalized,
                Start = angle-arc*.5f, Arc = arc, Size = size, Color = color, Span = stage == 3 ? .341f : .26f
            });
        }

        public void Number(Vector3 point, string text, Color color, float size = 24)
        {
            labels.Add(new Label
            {
                Point = point, Text = text, Color = color, Size = size,
                Velocity = Y(1.26f) + camera.transform.right * random.Range(-.80f,.80f)
            });
        }

        public void DrawNumbers(Interface ui, float clearAbove)
        {
            foreach (var label in labels)
            {
                Vector3 point = camera.WorldToScreenPoint(label.Point);
                if (point.z < .1f) continue;
                float x = point.x / ui.Scale, y = ui.H - point.y / ui.Scale;
                float size = label.Size * (1 + .32f * Mathf.Sin(Mathf.Clamp01(label.Time * 6)*Mathf.PI));
                // Compress the last part of the rise before a hit would cover the compass or a boss bar.
                float visibility = Mathf.Clamp01((y+52)/98);
                float room = y-clearAbove;
                if (room < 120)
                    y = clearAbove + 120*Mathf.Exp((room-120)/120);
                ui.Alpha = visibility*Mathf.Clamp01((.9f-label.Time)*4);
                ui.Mid(x-100,y-24,200,48,label.Text,size,label.Color,true,true);
            }
            ui.Alpha = 1;
        }

        public void Breath(Vector3 origin, Vector3 direction, float length)
        {
            streamOrigin = origin;
            streamDirection = direction;
            streamAge = 0;
            streamLength = length;
        }

        private void Trail(float dt)
        {
            const float lifetime = .47f;
            streamAge += dt;
            if (streamAge >= lifetime) { streamLength = 0; return; }
            float t = streamAge/lifetime;
            var right = Vector3.Cross(Y(1),streamDirection);
            float length = streamLength*Mathf.Clamp01(t*8);
            var core = C(0xffc253,(byte)(220*(1-t)));
            var blue = C(0x51eeff,(byte)(245*(1-t)));
            float radius = .147f*(1-t);
            var from = streamOrigin+streamDirection*Mathf.Min(.82f,length);
            var end = streamOrigin+streamDirection*length;
            drawing.Pipe(from,end,radius,core,9);
            for (int strand = 0; strand < 3; strand++)
            {
                var previous = from;
                var color = strand == 1 ? core : blue;
                for (int i = 1; i <= 48; i++)
                {
                    float u = i/48f;
                    float r = Mathf.Sin(Mathf.PI*u)*(.36f+t*.62f);
                    float angle = strand*Mathf.PI*2/3+u*15-t*7;
                    var v = Vector3.Lerp(from,end,u)+(Y(Mathf.Cos(angle))+right*Mathf.Sin(angle))*r;
                    drawing.Beam(previous,v,radius*.58f,radius*.49f,color);
                    if (i%14 == 0 && strand == 0)
                        drawing.Ring(Vector3.Lerp(from,end,u),streamDirection,r+.19f,radius*.58f,core,24);
                    previous = v;
                }
            }
        }

        public void Update(float dt)
        {
            for (int i = labels.Count-1; i >= 0; i--)
            {
                var label = labels[i];
                label.Time += dt;
                label.Point += label.Velocity * dt;
                if (label.Time > .9f) labels.RemoveAt(i);
                else labels[i] = label;
            }
            if (empty && particles.Count == 0 && waves.Count == 0 && streamLength == 0 && plumeLength == 0) return;
            drawing.Clear();
            if (streamLength > 0) Trail(dt);
            if (plumeLength > 0) Steam(dt);
            Vector3 eye = camera.transform.position;
            for (int i = particles.Count-1; i >= 0; i--)
            {
                Particle p = particles[i];
                p.Remaining -= dt;
                if (p.Remaining <= 0) { particles.RemoveAt(i); continue; }
                p.Point += p.Velocity * dt;
                p.Velocity -= Y(p.Gravity * dt);
                particles[i] = p;
                float w = p.Width * Mathf.Min(1, p.Remaining*4);
                Vector3 side = Vector3.Cross(eye-p.Point,p.Velocity).normalized*w;
                Vector3 up = p.Velocity.normalized * w * 2.27f;
                drawing.Quad(p.Point-up,p.Point-side,p.Point+up,p.Point+side,p.Color);
            }
            for (int i = waves.Count-1; i >= 0; i--)
            {
                var s = waves[i];
                s.Age += dt;
                if (s.Age >= s.Span) { waves.RemoveAt(i); continue; }
                waves[i] = s;
                float t = s.Age / s.Span;
                bool slash = s.Arc < 4;
                float radius = s.Size * (slash ? .89f+.15f*t : 1-(1-t)*(1-t));
                float width = Mathf.Min(radius*.5f,(slash ? .31f : .24f)*(1-t));
                var color = s.Color;
                color.a = (byte)(color.a * (1-t));
                float a = s.Start + (slash ? t*s.Arc*.72f : 0);
                drawing.Ring(s.Point,s.Normal,radius,width,color,48,a,s.Arc*(slash ? (1-t*.74f) : 1));
                drawing.Ring(s.Point,s.Normal,radius*.86f,width*.27f,color,48,a-.15f*Mathf.Sign(s.Arc),s.Arc*(slash ? .55f : 1));
            }
            drawing.Write(sparks);
            empty = drawing.Count == 0;
        }
    }
}
