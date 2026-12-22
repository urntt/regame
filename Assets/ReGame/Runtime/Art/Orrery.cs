using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class Orrery
    {
        private static readonly Color32 Velvet = C(0x124653);
        public static Transform Hang(Transform parent, Palette palette, Adventure game)
        {
            var m = new MeshDraft(25000);
            m.Glow = 2.3f;
            m.Gem(default,Vector3.one*1.061f,C(0xffb433),16,9,.017f);
            m.Glow = 0;
            m.Pipe(Y(-1.35f),Y(1.37f),.143f,Brass,12);
            m.Gem(Y(-1.477f),V(.269f,.47f,.269f),Gold,6,2,0);
            m.Cone(Y(1.21f),Y(1.62f),.686f,.26f,Brass,12);
            m.Pipe(Y(1.58f),Y(2.65f),.216f,Gold,12);
            Band(m,Rot(26,0,31),2.59f,.102f,Brass);
            Band(m,Rot(-36,0,0),2.1f,.068f,Gold);
            Band(m,Rot(68,0,13),1.78f,.061f,Gold);
            int total = Passport.All.Count;
            for (int i = 0; i < total; i++)
            {
                m.Push(default,Turn(i*360f/total));
                var pos = V(0,0,3.48f);
                m.Beam(pos,V(0,0,1.25f),.056f,.065f,Brass);
                m.Beam(pos,V(0,1.558f,0),.047f,.047f,Gold);
                m.Beam(pos,Turn(360f/total)*pos,.128f,.1f,Gold);
                m.Beam(pos+Y(.227f),Turn(360f/total)*pos+Y(.227f),.075f,.061f,Brass);
                m.Cone(pos-Y(.13f),pos+Y(.224f),.22f,.264f,Velvet,8);
                m.Cone(pos-Y(.17f),pos-Y(.128f),.214f,.255f,Gold,8);
                m.Pipe(pos-Y(.62f),pos-Y(.15f),.02f,Brass);
                bool lit = game.Progress((Stamp)i).Earned;
                m.Glow = lit ? 2.92f : .05f;
                m.Gem(pos-Y(.87f),V(.24f,.496f,.24f),lit ? Aqua : Metal,6,2,0);
                m.Glow = 0;
                m.Pop();
            }
            var wheel = m.Spawn(parent,"Celestial clock",palette.Surface,false,false);
            wheel.localPosition = Y(5.96f);
            return wheel;
        }

        private static void Band(MeshDraft m, Quaternion rot, float radius, float width, Color32 color)
        {
            m.Push(default,rot);
            const int n = 48;
            for (int i = 0; i < n; i++)
            {
                var a = Polar(i*2*Mathf.PI/n,radius);
                var b = Polar((i+1)*2*Mathf.PI/n,radius);
                m.Beam(a,b,width,width,color);
                if (i == 0)
                {
                    m.Glow = .64f;
                    m.Gem(a,Vector3.one*radius*.105f,radius > 2.4f ? LightTeal : Coral,11,6,0);
                    m.Glow = 0;
                }
            }
            m.Pop();
        }

        public static void Plinth(MeshDraft m, StampProgress p)
        {
            m.Pipe(Y(.003f),Y(.124f),1.06f,C(0x482639),12);
            m.Cone(Y(.123f),Y(.195f),1.031f,.948f,Brass,12);
            m.Cone(Y(.191f),Y(.937f),.917f,.829f,Velvet,12);
            m.Pipe(Y(.92f),Y(.985f),.866f,Gold,12);
            m.Cone(Y(.983f),Y(1.075f),.911f,.971f,Bark,12);
            m.Pipe(Y(1.072f),Y(1.124f),.953f,p.Earned ? Gold : Brass,12);
            m.Pipe(Y(1.122f),Y(1.159f),.908f,Velvet,24);
            m.Glow = p.Earned ? 1.24f : .31f;
            m.Ring(Y(1.165f),Y(1),.814f,.031f,p.Earned ? Aqua : Gold,48);
            m.Ring(Y(1.164f),Y(1),.77f,.013f,Gold,48);
            m.Glow = 0;
            for (int j = 0; j < 12; j++)
            {
                m.Push(default,Turn(j*30));
                m.Beam(V(0,.194f,.912f),V(0,.931f,.833f),.039f,.039f,Brass);
                m.Pop();
            }
            m.Block(V(0,.592f,.914f),V(.92f,.401f,.099f),Brass,Rot(-6,0,0));
            m.Block(V(0,.597f,.966f),V(.847f,.331f,.019f),Bark,Rot(-6,0,0));
            for (int i = 0; i < p.Required; i++)
            {
                float w = .744f/p.Required;
                m.Glow = i < p.Current ? .81f : 0;
                m.Block(V((i+.5f)*w-.372f,.594f,.982f),V(w*.72f,.107f,.03f),i < p.Current ? Gold : Slate);
            }
            m.Glow = 0;
        }

        public static void Missing(MeshDraft m)
        {
            m.Ring(default,Vector3.forward,.411f,.044f,Brass,8);
            m.Ring(default,Vector3.forward,.472f,.014f,Gold,8);
            m.Glow = .53f;
            m.Gem(default,V(.173f,.311f,.112f),C(0x7bd6c7),4,2,0);
            m.Glow = 0;
        }

        // A velvet disc cuts the visual noise of the shelves while viewing a single model.
        public static Transform Display(Transform root, Palette palette)
        {
            var m = new MeshDraft(4000);
            const int n = 72;
            var normal = Vector3.forward;
            for (int i = 0; i < n; i++)
            {
                var a = Rot(0,0,i*360f/n)*Vector3.up*1.81f;
                var b = Rot(0,0,(i+1)*360f/n)*Vector3.up*1.81f;
                m.Tri(default,a,b,C(0x17566c),C(0x091932),C(0x091932),normal);
                m.Push(normal*.019f,Rot(0,0,i*360f/n));
                m.Block(Y(1.589f),V(.019f,i%6 == 0 ? .171f : .068f,.02f),i%6 == 0 ? Gold : Brass);
                if (i%6 == 0)
                {
                    m.Glow = .81f;
                    m.Gem(Y(1.406f),V(.046f,.077f,.028f),Aqua,4,2,0);
                    m.Glow = 0;
                }
                m.Pop();
            }
            m.Ring(normal*.01f,normal,1.81f,.058f,Brass,n);
            m.Ring(normal*.01f,normal,1.703f,.013f,Gold,n);
            m.Ring(normal*.01f,normal,1.504f,.018f,Brass,n);
            m.Ring(normal*.01f,normal,1.253f,.008f,Teal,n);
            var display = m.Spawn(root,"Velvet",palette.Surface,false,false);
            display.gameObject.SetActive(false);
            return display;
        }

        public static void Shadow(MeshDraft m, Vector3 center, float inner, float outer)
        {
            for (int i = 0; i < 24; i++)
            {
                var a = Radial(i*Mathf.PI/12);
                var b = Radial((i+1)*Mathf.PI/12);
                m.Quad(center+a*inner,center+b*inner,center+b*outer,center+a*outer,C(0x0e091e,185),C(0x0e091e,0),Y(1));
            }
        }
    }
}
