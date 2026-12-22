using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed class FlightRings
    {
        private readonly Transform target, center;
        private readonly Transform[] upcoming = new Transform[3];
        private int index;

        public FlightRings(Transform root, Palette paint)
        {
            var m = new MeshDraft(3800);
            Vector3 front = Vector3.back;
            var rim = C(0x9e4824);
            m.Ring(default,front,1.115f,.14f,rim,80);
            m.Glow = 1.42f;
            m.Ring(front*.006f,front,1.099f,.092f,C(0xffb936),80);
            m.Glow = 2.68f;
            m.Ring(front*.012f,front,1.038f,.038f,C(0xfffbc9),80);
            for (int i = 0; i < 16; i++)
            {
                m.Push(default,Rot(0,0,22.5f*i));
                m.Glow = .65f;
                var at = V(0,1.061f,-.033f);
                m.Gem(at,V(.044f,i%4 == 0 ? .19f : .082f,.036f),Gold,4,2,0);
                if (i%4 == 0)
                {
                    m.Glow = 2.01f;
                    m.Gem(at+front*.025f,V(.04f,.115f,.045f),Cream,5,2,0);
                    m.Tri(V(-.062f,.983f,0),V(.062f,.983f,0),Y(.908f),Cream,front);
                }
                if (i%8 == 4)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        m.Glow = 1.15f;
                        float a = .082f-j*.115f;
                        m.Quad(V(a,1.038f,.018f),V(a+.103f,1.031f,.018f),
                            V(a+.255f,1.46f-j*.085f,.018f),V(a+.099f,1.352f-j*.085f,.018f),Gold,Paper,front);
                    }
                }
                m.Pop();
            }
            target = m.Spawn(root,"Sun gate",paint.Surface,false,false);
            m = new MeshDraft { Glow = 1.7f };
            for (int i = 0; i < 8; i++)
            {
                m.Push(default,Rot(0,0,i*45));
                m.Ring(default,front,1,.04f,C(0xffef93),7,.074f,.548f);
                m.Gem(Y(1),V(.045f,.098f,.04f),Paper,4,2,0);
                m.Pop();
            }
            center = m.Spawn(root,"Tailwind",paint.Surface,false,false);
            for (int i = 0; i < upcoming.Length; i++)
            {
                m = new MeshDraft { Glow = .75f };
                m.Ring(default,front,1.103f,.154f,C(0x076577),48);
                m.Glow = 1.926f;
                m.Ring(front*.014f,front,1.074f,.096f,Aqua,48);
                upcoming[i] = m.Spawn(root,"Next hoop",paint.Surface,false,false);
            }
        }

        public void Reset() => index = -1;

        public void Step(FlightCourse course, int passed, float time)
        {
            center.localRotation = Rot(0,0,time*22);
            if (passed == index) return;
            index = passed;
            void Place(Transform hoop, int i, bool inner = false)
            {
                bool visible = i < course.Length;
                hoop.gameObject.SetActive(visible);
                if (!visible) return;
                Hoop h = course.Hoops[i];
                hoop.localPosition = V(h.X,h.Y,h.Depth);
                hoop.localScale = Vector3.one*(inner ? h.Inner : h.Radius);
            }
            Place(target,index);
            Place(center,index,true);
            for (int i = 0; i < upcoming.Length; i++) Place(upcoming[i],index+i+1);
        }
    }
}
