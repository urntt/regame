using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>A single collision surface under the tiled dial keeps damage masks aligned with the floor.</summary>
    internal static partial class Foundry
    {
        private static readonly Color32 Basalt = C(0x293450), Copper = C(0xb16937), Jade = C(0x18a8b2),
            Bronze = C(0xd09552), Deep = C(0x182342), Indigo = C(0x4e5189);
        private const float Circle = Mathf.PI*2;

        public static void Platform(Island land)
        {
            Box(land.Root,Y(-.25f),V(39,.5f,39));
            var deck = new MeshDraft(19000);
            deck.Cone(Y(-4.45f),Y(-.035f),15.1f,19.4f,Deep,64);
            deck.Pipe(Y(-1.25f),Y(-.83f),19.48f,Bronze,64);
            deck.Pipe(Y(-.54f),Y(-.28f),19.57f,Copper,64);
            deck.Pipe(Y(-.2f),Y(-.038f),19.74f,Ink,64);
            for (int n = 0; n < 8; n++)
            {
                int sides = n == 0 ? 16 : n <= 2 ? 32 : 64;
                float inner = n*2.4f;
                for (int i = 0; i < sides; i++)
                {
                    var a = Radial(i*Circle/sides+.00091f);
                    var b = Radial((i+1)*Circle/sides-.00091f);
                    var c = Shade(C(0x566481),.84f+.077f*Mathf.Cos(i*31.7f+n*2.4f));
                    deck.Quad(a*(inner+.013f),a*(inner+2.384f),b*(inner+2.384f),b*(inner+.013f),c,Vector3.up);
                }
            }
            foreach (float radius in new[] { 2.4f, 7.2f, 14.4f, 18.21f })
            {
                deck.Ring(Y(.003f),Vector3.up,radius+.14f,.28f,Deep,128);
                deck.Ring(Y(.006f),Vector3.up,radius+.105f,.059f,Bronze,128);
                deck.Ring(Y(.006f),Vector3.up,radius-.06f,.027f,Bronze,128);
            }
            for (int i = 0; i < 16; i++)
            {
                deck.Push(default,Turn(i*22.5f));
                float r = i%2 == 0 ? 4.75f : 2.08f;
                deck.Tri(V(-.43f,.009f,.88f),V(.43f,.009f,.88f),V(0,.009f,r),Copper,Vector3.up);
                deck.Tri(V(-.27f,.012f,.96f),V(.27f,.012f,.96f),V(0,.012f,r-.34f),Deep,Vector3.up);
                deck.Block(V(0,.007f,14.4f),V(.77f,.015f,.77f),Deep,Turn(45));
                deck.Block(V(0,.014f,14.4f),V(.6f,.013f,.6f),Bronze,Turn(45));
                deck.Glow = .52f;
                deck.Block(V(0,.021f,14.4f),V(.43f,.012f,.43f),Jade,Turn(45));
                deck.Glow = 0;
                deck.Pop();
            }
            deck.Ring(Y(.017f),Vector3.up,1.15f,.29f,Deep);
            deck.Ring(Y(.021f),Vector3.up,1.1f,.08f,Gold);
            deck.Ring(Y(.017f),Vector3.up,.877f,.877f,Teal);

            const int panels = 32;
            for (int i = 0; i < panels; i++)
            {
                var turn = Turn(i*360f/panels);
                var wall = Node(land.Root,"Balustrade",default,turn);
                // Taller than the visible rim to stop a dash or jump escaping into the waterfall.
                Box(wall,V(0,1.72f,18.8f),V(3.89f,4.14f,.52f));
                deck.Push(default,turn);
                deck.Block(V(0,.16f,18.85f),V(3.8f,.36f,.68f),Ink);
                deck.Block(V(0,.37f,18.85f),V(3.8f,.09f,.73f),Copper);
                deck.Block(V(0,.86f,18.85f),V(3.77f,.14f,.3f),Bronze);
                deck.Glow = .81f;
                deck.Block(V(0,.59f,18.85f),V(3.8f,.065f,.074f),Jade);
                deck.Glow = 0;
                var p = V(1.854f,0,18.85f);
                deck.Block(p+Y(.53f),V(.47f,1.25f,.8f),Basalt);
                deck.Block(p+Y(.99f),V(.58f,.12f,.98f),Brass);
                deck.Cone(p+Y(1.12f),p+Y(1.42f),.39f,.1f,Copper,4);
                if (i%2 == 0)
                {
                    deck.Glow = .98f;
                    deck.Gem(p+Y(1.55f),V(.16f,.36f,.16f),Aqua,5,2,0);
                    deck.Glow = 0;
                }
                deck.Pop();
            }
            deck.Spawn(land.Root,"Celestial bronze",land.Paint.Surface);
        }

        public static Transform Chasm(Island land)
        {
            var rock = new MeshDraft(29000);
            var cascades = new MeshDraft(2000);
            var random = land.Rng;
            for (int i = 0; i < 107; i++)
            {
                var p = Polar(i*2.39996f,random.Range(49,89));
                float h = random.Range(16,57);
                float r = random.Range(3.6f,10.4f);
                var tint = random.OneOf(Indigo,Basalt,C(0x253856),Ink,Teal);
                rock.Cone(p-Y(30),p+Y(h),r*1.73f,r*.72f,tint,6);
                rock.Cone(p+Y(h),p+Y(h+random.Range(4,19)),r*.72f,0,tint,6);
            }
            for (int i = 0; i < 16; i++)
            {
                var turn = Turn((i+.5f)*22.5f);
                float radius = 36.2f;
                rock.Push(default,turn);
                var p = V(0,0,radius);
                rock.Cone(p-Y(21),p+Y(27),2.8f,1.78f,Basalt,8);
                rock.Cone(p+Y(26),p+Y(29),1.93f,3.32f,Slate,8);
                rock.Pipe(p+Y(26.18f),p+Y(26.62f),2.2f,Copper,8);
                rock.Pipe(p+Y(3.47f),p+Y(4.16f),2.54f,Bronze,8);
                rock.Pipe(p+Y(14.16f),p+Y(14.84f),2.54f,Copper,8);
                rock.Block(p+Y(29),V(14.64f,1.9f,5.88f),Basalt);
                rock.Block(p+Y(28.3f),V(14.5f,.24f,6.23f),Bronze);
                rock.Cone(p+Y(29),p+Y(random.Range(35,52)),3.06f,0,Deep,6);
                rock.Glow = .84f;
                rock.Block(p+V(0,9.42f,-2.155f),V(.39f,7.8f,.49f),Jade);
                rock.Block(p+V(0,10,-2.294f),V(2.1f,2.1f,.53f),Bronze,Rot(0,0,45));
                rock.Block(p+V(0,10,-2.59f),V(1.28f,1.28f,.54f),Aqua,Rot(0,0,45));
                rock.Glow = 0;
                for (int side = -1; side <= 1; side += 2)
                {
                    rock.Beam(p+V(side*1.4f,17,0),p+V(side*7.5f,27.94f,-.31f),1.4f,1.6f,Ink);
                    rock.Beam(p+V(side*1.4f,21,-1.25f),p+V(side*6.1f,27.9f,-1.2f),.39f,.47f,Copper);
                }
                rock.Pop();
                cascades.Push(default,Turn(i*22.5f));
                Curtain(cascades,V(0,28.12f,35.7f),i%2 == 0 ? 9.63f : 4.34f,Jade);
                cascades.Pop();
            }
            rock.Spawn(land.Root,"The sixteen locks",land.Paint.Surface,false,false);
            cascades.Spawn(land.Root,"Cataracts",land.Paint.Tide,false,false);
            var vortex = new MeshDraft();
            vortex.Ring(Y(-9f),Vector3.up,64,64,C(0x174970),82);
            for (int i = 0; i < 58; i++)
            {
                float r = random.Range(12,42);
                vortex.Ring(Y(-8.95f+i*.003f),Vector3.up,r,random.Range(.21f,.72f),Jade,13,
                    i*1.6f,random.Range(.2f,1.32f));
            }
            return vortex.Spawn(land.Root,"Undertow",land.Paint.Tide,false,false);
        }

        private static void Curtain(MeshDraft m, Vector3 top, float width, Color32 tint)
        {
            var p = top-V(width*.5f,0,0);
            const int bands = 17;
            for (int i = 0; i < bands; i++)
            {
                var q = top+V(width*((i+1f)/bands-.5f),0,.17f*Mathf.Sin(i*17.6f));
                var down = Y(-top.y-12);
                var hue = Shade(tint,.74f+.28f*Mathf.Sin(i*4.25f));
                m.Quad(p+down,q+down,q,p,hue,Shade(hue,1.52f),Vector3.back);
                p = q;
            }
        }

        public static Transform Spray(Island land)
        {
            var fine = new MeshDraft(3600);
            var r = land.Rng;
            for (int i = 0; i < 1073; i++)
            {
                float a = i*2.4f;
                Vector3 p = Polar(a,r.Range(14,37))+Y(r.Range(-8,31));
                float w = r.Range(.012f,.072f);
                fine.Tri(p-Y(w),p+Radial(a+.9f)*w,p+Y(w*2.28f),i%4 == 0 ? Gold : Aqua);
            }
            return fine.Spawn(land.Root,"Spray",land.Paint.Sparks,false,false);
        }
    }
}
