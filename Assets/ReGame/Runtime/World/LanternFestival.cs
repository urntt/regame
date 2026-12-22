using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Level
    {
        private Transform[] minuteHands;
        public LanternFestival Festival { get; private set; }
        public bool FestivalActive => Festival != null && Festival.Root.gameObject.activeSelf;
        private void SetMinute(bool seven)
        {
            for (int i = 0; i < minuteHands.Length; i++)
                minuteHands[i].localRotation = Rot(0,i*90,seven ? 0 : -6);
        }

        public void ApplyHarbor(Adventure game, bool replay)
        {
            bool show = game.Harbor == HarborLight.Lanterns;
            SetMinute(show && !replay);
            if (show)
            {
                Festival ??= new LanternFestival(Root,paint,lamps);
                if (replay) Festival.Restart();
                lampDirty = true;
            }
            else Shader.SetGlobalInteger("_WindLanternCount",0);
            Festival?.Root.gameObject.SetActive(show);
        }

        private void FestivalStep(float time)
        {
            if (!FestivalActive) return;
            Festival.Animate(time);
            if (Festival.Elapsed > 1.03f) return;
            float angle = Mathf.SmoothStep(-6,0,Festival.Elapsed/.71f);
            for (int i = 0; i < minuteHands.Length; i++) minuteHands[i].localRotation = Rot(0,i*90,angle);
        }
    }

    /// <summary>The festival belongs to this port. No lantern or light escapes its island's lifetime.</summary>
    internal sealed class LanternFestival
    {
        public const int Views = 4;
        public readonly Transform Root;
        public float Elapsed => elapsed;
        private float origin = -1, elapsed;
        public bool Burst { get; private set; }
        public float Pan { get; private set; }
        private static readonly Color32[] Tints =
        {
            C(0xff593a), C(0xffb640), C(0xff7538), C(0x31b9b3), C(0xffcc58), C(0xfc5170)
        };

        public LanternFestival(Transform harbor, Palette palette, List<Vector4> lamps)
        {
            Root = Node(harbor,"Seven o'clock");
            var m = new MeshDraft(84000);
            for (int side = -1; side <= 1; side += 2)
            {
                Line(m,V(side*3.51f,5.1f,-15.47f),V(side*2.86f,6.22f,-5.63f),1.07f,8,side,.83f);
                Line(m,V(side*3.13f,6.28f,-5.81f),V(side*4.42f,5.69f,7.97f),1.11f,10,-side,.97f);
                Line(m,V(side*4.43f,5.67f,8.09f),V(side*2.67f,6.97f,15.04f),.75f,5,side,1.02f);
                Line(m,V(side*3.03f,7.64f,16.14f),V(side*12.47f,7.13f,8.81f),1.81f,8,-side,.91f);
                Line(m,V(side*13.52f,6.11f,7.16f),V(side*15.06f,6.78f,-9.19f),1.74f,10,side,.98f);
                Line(m,V(side*3.79f,5.28f,-15.67f),V(side*10.61f,6.97f,-10.12f),1.13f,6,side,.87f);
                void Light(float x, float y, float z, float range) =>
                    lamps.Add(new Vector4(side*x,y,z,1/(range*range)));
                Light(2.92f,2.48f,-13.21f,6);
                Light(4.24f,2.83f,-9.02f,6.3f);
                Light(4.87f,2.47f,5.63f,6.5f);
                Light(2.66f,2.43f,11.56f,6.66f);
                Light(2.83f,5.83f,14.28f,7.75f);
                Light(1.95f,3.8f,-1.76f,6.88f);
                Light(3.48f,4.62f,-5.31f,5.7f);
            }
            for (int j = 0; j < 24; j++)
            {
                float angle = Mathf.PI*j/12;
                var origin = V(0,10.82f,16.9f)+Polar(angle,3.49f);
                Lantern(m,origin,.811f,j%2 == 0 ? 0 : 1);
            }
            m.Spawn(Root,"Strings of paper lanterns",palette.Surface,false,false);
            var rng = new System.Random(67347);
            var centers = new List<Vector4>();
            m = new MeshDraft(46000);
            for (int j = 0; j < 13; j++)
            {
                for (int i = 0; i < 14; i++)
                {
                    float angle = rng.Range(0,Mathf.PI*2);
                    Vector3 offset = Polar(angle,rng.Range(12,59));
                    if (offset.z > 0 && Mathf.Abs(offset.x) < 6) offset.x += Mathf.Sign(offset.x)*6;
                    offset += Y(rng.Range(0,6));
                    Lantern(m,offset,rng.Range(.57f,1.41f),rng.Next(3),true);
                    float start = rng.Range(0,1);
                    while (centers.Count < m.Count) centers.Add(new Vector4(offset.x,offset.y,offset.z,start));
                }
            }
            Mesh sky = m.Bake("Sky lanterns");
            sky.SetUVs(1,centers);
            sky.bounds = new Bounds(Y(29),V(136,66,136));
            MeshDraft.Spawn(Root,sky,palette.Paper,shadow:false);
            Fireworks.Spawn(Root,palette.Pyrotechnics);
        }

        private static void Line(MeshDraft m, Vector3 a, Vector3 b, float sag, int count, int offset, float size)
        {
            Vector3 prev = a;
            for (int i = 1; i <= count; i++)
            {
                float t = i/(float)count;
                Vector3 point = Vector3.Lerp(a,b,t)-Y(4*sag*t*(1-t));
                m.Pipe(prev,point,.021f,Brass,4);
                Lantern(m,point,size,(i*5+offset+6)%6);
                prev = point;
            }
        }

        private static void Lantern(MeshDraft m, Vector3 p, float scale, int index, bool flying = false)
        {
            var paper = Tints[index];
            m.Push(p,default,scale);
            if (!flying)
            {
                m.Pipe(Vector3.zero,Y(-.195f),.019f,Gold,5);
                m.Pipe(Y(-.163f),Y(-.222f),.147f,Brass,8);
            }
            m.Glow = 3.46f;
            if (flying)
            {
                m.Cone(Y(-.894f),Y(-.436f),.176f,.314f,paper,6);
                m.Cone(Y(-.436f),Y(-.026f),.314f,.234f,Shade(paper,.77f),6);
                m.Gem(Y(-.843f),V(.147f,.146f,.147f),Cream,6,3,0);
                m.Glow = .21f;
                m.Pipe(Y(-.924f),Y(-.884f),.184f,Brass,6);
            }
            else
            {
                m.Gem(Y(-.501f),V(.298f,.357f,.294f),paper,8,5,0);
                m.Glow = 1.18f;
                m.Pipe(Y(-.512f),Y(-.484f),.295f,Cream,8);
                m.Glow = .48f;
                m.Pipe(Y(-.782f),Y(-.862f),.141f,Gold,8);
                m.Cone(Y(-1.085f),Y(-.813f),.064f,.029f,Red,6);
                m.Gem(Y(-.907f),V(.055f,.068f,.056f),Gold,5,3,0);
            }
            m.Glow = 0;
            m.Pop();
        }

        public void Restart() => origin = -1;

        public void Animate(float time)
        {
            if (origin < 0) { origin = time; elapsed = 0; }
            float before = elapsed;
            elapsed = time-origin;
            Burst = Fireworks.Sound(before,elapsed,out float pan);
            Pan = pan;
            Shader.SetGlobalVector(Fireworks.Clock,new Vector4(Mathf.Repeat(elapsed,Fireworks.Period),Fireworks.Period,0,0));
        }

        public void View(Camera eyes, int angle, float motion)
        {
            float drift = motion*Mathf.Sin(elapsed*.118f);
            var (from,look,fov) = angle switch
            {
                1 => (V(10.04f+1.4f*drift,12.62f,-11.7f),V(-1.83f,11.74f,9.88f),61f),
                2 => (V(-1.65f+drift*.56f,1.45f,-13.28f),V(1.75f,6.01f,8.87f),67f),
                3 => (V(-21.04f,19.27f,-24.51f+drift*2),V(.37f,11.6f,3.61f),55f),
                _ => (V(2.79f*drift,7.26f,-16.18f),V(0,11.14f,14.4f),53f)
            };
            eyes.transform.position = from;
            eyes.transform.LookAt(look);
            eyes.fieldOfView = fov;
        }
    }
}
