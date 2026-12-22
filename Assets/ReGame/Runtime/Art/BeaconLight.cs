using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static partial class BeaconArt
    {
        public static Transform Light(Transform parent, Palette paint)
        {
            var m = new MeshDraft(6100);
            var hot = C(0xfffcf7);
            m.Glow = 2.56f;
            m.Gem(Y(.032f),V(.81f,1.33f,.81f),hot,8,4,0);
            for (int k = -1; k <= 1; k++)
                m.Ring(Y(k*.59f),Vector3.up,1.17f-k*k*.16f,.046f,hot,24);
            m.Spawn(parent,"Star heart",paint.Surface,false,false);

            m.Clear();
            Color32 bright = C(0xffffff), empty = C(0xffffff,0);
            for (int i = 0; i < 2; i++)
            {
                m.Push(default,Turn(180*i));
                for (int j = 0; j < 32; j++)
                {
                    Vector3 a = Rot(0,0,11.25f*j)*Vector3.up, b = Rot(0,0,11.25f*(j+1))*Vector3.up;
                    m.Quad(a,b,b*6.2f+Vector3.forward*40,a*6.2f+Vector3.forward*40,bright,empty);
                }
                m.Pop();
            }
            // A dark vertex marks the radial glow for the same shader. One surface avoids nested color bands.
            m.Gem(Vector3.zero,Vector3.one*3.61f,C(0x000000),24,12,0);
            return m.Spawn(parent,"Lens and twin beams",paint.Beam,false,false);
        }

        public static Transform[] Festival(Transform parent, Palette paint)
        {
            var m = new MeshDraft(1800);
            m.Glow = 1.45f;
            var hot = C(0xffffff);
            m.Cone(Y(-.32f),Y(.24f),.24f,.36f,hot,6);
            m.Cone(Y(.24f),Y(.38f),.36f,.27f,hot,6);
            m.Glow = 0;
            m.Pipe(Y(-.38f),Y(-.31f),.25f,Blue,6);
            m.Pipe(Y(.35f),Y(.42f),.28f,Blue,6);
            m.Pipe(Y(-.38f),Y(-.61f),.026f,Ink,5);
            m.Gem(Y(-.58f),V(.073f,.132f,.073f),Cream,6,3);
            var lights = new Transform[14];
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i] = m.Spawn(parent,"Wishing lamp",paint.Surface,false,false);
                lights[i].localScale = Vector3.one*(.64f+.147f*(i%4));
            }
            return lights;
        }
    }
}
