using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Level
    {
        private Transform orrery, crystal, dial, debris;
        private static readonly Color32 Indigo = C(0x444682), Marble = C(0x999bd0), Lapis = C(0x485daa);

        private void Starfall()
        {
            var floor = new MeshDraft(12000);
            // A single level collision surface sits beneath the mosaic, keeping the attack markers unbroken.
            const int segments = 96;
            for (int j = 0; j < 6; j++)
            {
                float inside = j*3f, outside = inside+2.997f;
                for (int i = 0; i < segments; i++)
                {
                    float a = i*Mathf.PI*2/segments, b = (i+1)*Mathf.PI*2/segments;
                    float y = .011f;
                    Vector3 Point(float angle, float r) => Polar(angle,r)+Y(y);
                    var c = Shade(j%2 == 0 ? C(0x565581) : C(0x615c8e),.955f+.06f*Mathf.Sin(i*1.95f+j*150));
                    if (j == 0) floor.Tri(Y(y),Point(a,outside),Point(b,outside),c,Vector3.up);
                    else floor.Quad(Point(a,inside),Point(a,outside),Point(b,outside),Point(b,inside),c,Vector3.up);
                    if (i%3 == 0)
                    {
                        Vector3 p = Point(a,inside)+Y(.007f), q = Point(a,outside)+Y(.007f);
                        floor.Beam(p,q,.029f,.006f,Indigo);
                    }
                }
            }
            for (int i = 0; i < 16; i++)
            {
                floor.Push(Y(.027f),Turn(i*22.5f));
                float length = i%2 == 0 ? 8.41f : 5.52f;
                floor.Tri(V(-.844f,0,1.32f),V(0,0,length),V(0,0,1.24f),Indigo,Vector3.up);
                floor.Tri(V(.844f,0,1.32f),V(0,0,length),V(0,0,1.24f),C(0x7981ae),Vector3.up);
                floor.Beam(V(0,.006f,1.28f),V(0,.006f,length),.048f,.011f,Brass);
                floor.Block(V(0,.009f,11.89f),V(.884f,.014f,.884f),Brass,Turn(45));
                floor.Block(V(0,.021f,11.89f),V(.697f,.014f,.697f),Indigo,Turn(45));
                floor.Block(V(0,.035f,11.89f),V(.265f,.014f,.265f),Aqua,Turn(45));
                floor.Ring(Y(.012f),Vector3.up,15.46f,.365f,Indigo,12,-.144f,.288f);
                for (int k = 0; k < 7; k++)
                    floor.Block(V((k-3)*.386f,.011f,16.63f),V(.084f,.013f,k == 3 ? .689f : .328f),Brass);
                floor.Pop();
            }
            foreach (float r in new[] { 1.43f, 3, 6, 8.77f, 9.1f, 11.9f, 15.1f, 16.03f, 17.27f, 18 })
                floor.Ring(Y(.032f),Vector3.up,r,.063f,Brass,96);
            floor.Glow = .44f;
            floor.Ring(Y(.041f),Vector3.up,17.53f,.071f,Aqua,96);
            floor.Ring(Y(.039f),Vector3.up,8.96f,.028f,Lapis,96);
            for (int i = 0; i < 5; i++)
            {
                float z = -12.25f-i*.712f;
                floor.Beam(V(-.727f,.04f,z),V(0,.04f,z+.338f),.11f,.012f,Aqua);
                floor.Beam(V(.727f,.04f,z),V(0,.04f,z+.338f),.11f,.012f,Aqua);
            }
            floor.Spawn(Root,"Star mosaic",paint.Surface,false,false);

            var m = new MeshDraft(42000);
            for (int i = 0; i < 20; i++)
            {
                if (i == 0 || i == 10) continue;
                Vector3 ground = Polar(Mathf.PI*.1f*i,19.62f);
                m.Push(ground,Turn(i*18));
                float tall = i%4 == 1 ? 7.5f : i%4 == 3 ? 3.91f : 5.81f;
                if (i == 19 || i == 1) tall = 11.38f;
                CrystalPillar(m,tall,i);
                m.Pop();
                var post = Node(Root,"Column",ground);
                Capsule(post,1.014f,tall);
                if (i == 9 || i == 11 || i <= 1 || i >= 19) continue;
                if (i%3 == 2)
                {
                    m.Push(ground+Y(tall-.22f),Turn(i*18));
                    m.Beam(V(-.16f,0,0),V(6.006f,0,-.85f),1.11f,.72f,Indigo);
                    m.Beam(V(-.14f,.333f,0),V(5.956f,.333f,-.85f),1.226f,.126f,Brass);
                    m.Pop();
                }
            }
            for (int j = -1; j <= 1; j+=2)
            {
                m.Push(V(j*3.55f,0,17.81f));
                CrystalPillar(m,4.54f,0);
                m.Pop();
                Capsule(Node(Root,"Choir",V(j*3.55f,0,17.81f)),.963f,5.3f);
                for (int i = 0; i < 5; i++)
                {
                    Vector3 p = V(j*5.26f,.152f+i*.457f,19.19f);
                    m.Beam(p,V(0,p.y,20.96f),1.538f,.564f,i%2 == 0 ? Marble : Indigo);
                }
            }
            // Suspended arches and broken monoliths outside the walkable island.
            for (int i = 0; i < 31; i++)
            {
                var p = Polar(i*2.399963f,Land.Rng.Range(32,72))+Y(Land.Rng.Range(-11,17));
                float scale = Land.Rng.Range(.47f,1.82f);
                m.Push(p,Rot(Land.Rng.Range(-10,10),i*54,Land.Rng.Range(-16,16)),scale);
                m.Cone(Y(-5.3f),Y(-.04f),0,1.25f,Indigo,6);
                CrystalPillar(m,Land.Rng.Range(3,9),i);
                m.Pop();
            }
            m.Spawn(Root,"Temple of the fallen star",paint.Surface);
            StarMachine();
        }

        private static void CrystalPillar(MeshDraft m, float h, int seed)
        {
            m.Block(Y(.21f),V(2.126f,.57f,2.126f),Indigo);
            m.Block(Y(.55f),V(1.994f,.14f,1.994f),Brass);
            m.Cone(Y(.62f),Y(1.07f),1.112f,.846f,Marble,8,.3927f);
            m.Cone(Y(1.054f),Y(h),.836f,.63f,Indigo,8,.3927f);
            for (int i = 0; i < 4; i++)
            {
                m.Push(Vector3.zero,Turn(i*90));
                m.Beam(V(.297f,1,.741f),V(.213f,h,.581f),.104f,.084f,Metal);
                m.Beam(V(-.297f,1,.741f),V(-.213f,h,.581f),.104f,.084f,Metal);
                m.Block(V(0,h-.884f,.655f),V(.287f,.287f,.10f),Gold,Rot(0,0,45));
                m.Glow = .83f;
                m.Block(V(0,h-.884f,.725f),V(.159f,.159f,.057f),Aqua,Rot(0,0,45));
                m.Glow = 0;
                m.Pop();
            }
            m.Pipe(Y(h-.33f),Y(h-.211f),.805f,Brass,8);
            m.Cone(Y(h-.18f),Y(h+.222f),.775f,1.12f,Marble,8);
            m.Block(Y(h+.29f),V(1.868f,.214f,1.868f),Indigo);
            m.Block(Y(h+.434f),V(1.903f,.082f,1.903f),Gold);
            m.Glow = 1.12f;
            m.Gem(Y(h+1.541f),V(.519f,.981f,.519f),seed%3 == 0 ? Aqua : C(0xb283fc),6,2);
            m.Glow = 0;
            if (seed%2 == 0 || h < 5) return;
            var purple = C(0x733fad);
            m.Wind = .21f;
            m.Quad(V(-.61f,h+.058f,-.91f),V(.61f,h+.058f,-.91f),V(.61f,h-2.991f,-1.13f),
                V(-.61f,h-2.991f,-1.13f),purple,AmethystCloth,Vector3.back,true);
            m.Tri(V(-.61f,h-2.99f,-1.131f),V(.61f,h-2.99f,-1.131f),V(0,h-3.681f,-1.14f),AmethystCloth);
            m.Wind = 0;
            m.Block(V(0,h-1.74f,-1.23f),V(.584f,.584f,.046f),Gold,Rot(0,0,45));
            m.Block(V(0,h-1.74f,-1.256f),V(.413f,.413f,.069f),purple,Rot(0,0,45));
        }

        private static readonly Color32 AmethystCloth = C(0x492674);

        private void StarMachine()
        {
            Vector3 focus = V(0,7.87f,20.9f);
            var m = new MeshDraft();
            m.Glow = .74f;
            m.Ring(Vector3.zero,Vector3.back,4.034f,.138f,Gold,80);
            m.Ring(Vector3.zero,Vector3.back,4.638f,.033f,Gold,88);
            m.Ring(Vector3.zero,Vector3.back,3.525f,.059f,Aqua,80);
            for (int i = 0; i < 24; i++)
            {
                m.Push(Vector3.zero,Rot(0,0,i*15));
                float h = i%6 == 0 ? 1.92f : i%3 == 0 ? .948f : .339f;
                m.Gem(Y(4.013f),V(.223f,h,.163f),Gold,4,2,0);
                if (i%3 == 0) m.Gem(V(0,4.013f,-.161f),V(.207f,.436f,.18f),Aqua,4,2,0);
                m.Pop();
            }
            orrery = m.Spawn(Root,"Star dial",paint.Surface,false,false);
            orrery.position = focus;
            m = new MeshDraft { Glow = 1.76f };
            m.Gem(Vector3.zero,V(1.34f,2.796f,1.152f),C(0x6beeff),7,2,0);
            m.Ring(Vector3.zero,Vector3.up,1.624f,.117f,Gold,12);
            for (int i = 0; i < 8; i++)
                m.Gem(Polar(i*.7854f,2.23f)+Y(i%2==0 ? .64f : -.64f),V(.25f,.631f,.212f),C(0xc5acff),5,2);
            crystal = m.Spawn(Root,"First star",paint.Surface,false,false);
            crystal.position = focus;
            m = new MeshDraft { Glow = .73f };
            m.Ring(Vector3.zero,Vector3.up,3.24f,.147f,Gold,48);
            m.Ring(Vector3.zero,Vector3.up,3.52f,.047f,Aqua,48);
            dial = m.Spawn(Root,"Orbit",paint.Surface,false,false);
            dial.position = focus;
            m = new MeshDraft();
            for (int i = 0; i < 120; i++)
            {
                float angle = i*2.4f;
                float size = Land.Rng.Range(.03f,.40f);
                var pos = Polar(angle,Land.Rng.Range(20,32))+Y(Land.Rng.Range(2,13));
                m.Gem(pos,V(size,size*2,size),i%3 == 0 ? Marble : Lapis,5,2,.19f,Rot(29,i*17,i*87));
            }
            debris = m.Spawn(Root,"Fragments",paint.Surface,false,false);
        }

        private void TurnStars(float t)
        {
            orrery.localRotation = Rot(0,0,t*4.6f);
            crystal.localRotation = Turn(t*34);
            crystal.localPosition = orrery.localPosition + Y(Mathf.Sin(t*1.3f)*.281f);
            dial.localRotation = Rot(50+Mathf.Sin(t*.27f)*27,t*33,25);
            debris.localRotation = Turn(t*1.46f);
            debris.localPosition = Y(Mathf.Sin(t*.92f)*.607f);
        }
    }
}
