using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Small models designed for inspection from every side. Local +Z faces the viewer.</summary>
    internal static class Keepsakes
    {
        private static readonly Color32 Marine = C(0x0a4663);
        private static readonly Color32 Cherry = C(0xab3039);

        public static Transform Make(Transform pedestal, Palette palette, Stamp stamp, bool unlocked, out Transform rotor)
        {
            rotor = null;
            var piece = Node(pedestal,"Keepsake");
            var m = new MeshDraft(8200);
            if (!unlocked) Orrery.Missing(m);
            else switch (stamp)
            {
                case Stamp.Hearth: Cottage(m); break;
                case Stamp.Helpers: Clockwork(m); break;
                case Stamp.Skills: Thicket(m); break;
                case Stamp.Journey: Compass(m); break;
                case Stamp.Chimes:
                    m.Push(V(0,-.116f,.167f),Rot(-19,10,-7),.149f);
                    Glider.Figurine(m);
                    m.Pop();
                    break;
                case Stamp.Festival: Dial(m); break;
                case Stamp.Courier:
                    m.Push(Y(-.046f),Rot(-27,18,12),.226f);
                    SkySail.Wings(m,Finish.Orchard);
                    m.Pop();
                    break;
                case Stamp.Beacon: Tower(m); break;
                case Stamp.Freight:
                    var hull = Node(piece,"Emberport clipper",Y(-.389f),Turn(65));
                    hull.localScale = Vector3.one*.084f;
                    rotor = Airship.Build(hull,palette,Teal);
                    return piece;
                case Stamp.Forge:
                    m.Push(Y(-.39f),Rot(0,0,-25),.84f);
                    Outfit.Blade(m,Tool.Sword,Rules.MaxTier);
                    m.Pop();
                    Halo(m,.52f,Gold);
                    break;
                case Stamp.Treasures: Relics(m); break;
                case Stamp.Eclipse: Crown(m); break;
            }
            m.Spawn(piece,stamp.ToString(),palette.Surface,false,false);
            return piece;
        }

        private static void Cottage(MeshDraft m)
        {
            m.Push(Y(-.155f),Turn(-25));
            m.Block(Y(-.275f),V(1.19f,.12f,.98f),Leaf);
            m.Block(default,V(.941f,.569f,.743f),Cream);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Block(V(j*.276f,.41f,0),V(.746f,.12f,1.02f),Cherry,Rot(0,0,-j*33));
                m.Block(V(j*.394f,0,.372f),V(.071f,.56f,.069f),Walnut);
                m.Block(V(j*.481f,0,0),V(.036f,.276f,.336f),Bark);
                m.Glow = 2.2f;
                m.Block(V(j*.498f,0,0),V(.036f,.204f,.27f),Gold);
                m.Glow = 0;
                m.Block(V(j*.524f,0,0),V(.013f,.221f,.022f),Brass);
                m.Tri(V(-.471f,.281f,j*.37f),V(.471f,.281f,j*.37f),V(0,.54f,j*.37f),Pine,V(0,0,j));
            }
            m.Block(V(.281f,.532f,-.163f),V(.158f,.43f,.18f),Slate);
            m.Block(V(.28f,.748f,-.163f),V(.201f,.046f,.217f),Brass);
            m.Block(V(0,.025f,.374f),V(.305f,.474f,.039f),Teal);
            m.Gem(V(.089f,.018f,.407f),Vector3.one*.028f,Gold);
            m.Pop();
        }

        private static void Clockwork(MeshDraft m)
        {
            m.Block(Y(-.079f),V(.722f,.711f,.601f),Marine);
            m.Block(Y(.243f),V(.8f,.12f,.654f),Gold);
            m.Block(V(0,.016f,.301f),V(.627f,.359f,.069f),Ink);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Glow = 2.92f;
                m.Gem(V(j*.142f,.021f,.362f),V(.056f,.092f,.047f),Aqua,7,4,0);
                m.Glow = 0;
                m.Gem(V(j*.426f,-.112f,0),V(.122f,.243f,.135f),Brass,8,5);
                m.Block(V(j*.228f,-.45f,.029f),V(.236f,.137f,.379f),Bark);
                m.Pipe(V(j*.147f,.261f,0),V(j*.254f,.481f,0),.038f,Gold);
                m.Gem(V(j*.254f,.485f,0),Vector3.one*.081f,Coral);
            }
            m.Block(V(0,-.265f,.303f),V(.151f,.151f,.061f),Gold,Rot(0,0,45));
            m.Ring(V(0,-.05f,-.347f),Vector3.back,.237f,.067f,Brass,10);
        }

        private static void Base(MeshDraft m)
        {
            m.Cone(Y(-.62f),Y(-.334f),.122f,.667f,Slate,9);
            m.Cone(Y(-.334f),Y(-.251f),.676f,.624f,Mint,9);
        }

        private static void Thicket(MeshDraft m)
        {
            Base(m);
            for (int i = 0; i < 3; i++)
            {
                float x = i*.258f-.261f, z = i == 0 ? .248f : -.228f, h = .81f-i*.118f;
                var trunk = V(x,-.275f,z);
                m.Pipe(trunk,trunk+Y(h*.62f),.057f,Bark);
                for (int j = 0; j < 3; j++)
                    m.Cone(trunk+Y(h*(.22f+j*.221f)),trunk+Y(h*(.798f+j*.202f)),.306f-.066f*j,.008f,
                        j == 2 ? Mint : j == 0 ? Teal : LightTeal,8);
                m.Glow = .44f;
                m.Gem(V(.14f+i*.131f,-.182f,.322f),V(.154f,.221f+i*.039f,.164f),
                    i == 0 ? Violet : i == 1 ? Coral : Aqua,5,2,0,Rot(0,0,31-i*24));
                m.Glow = 0;
            }
        }

        private static void Compass(MeshDraft m)
        {
            m.Push(default,Rot(-19,8,-10));
            m.Pipe(V(0,0,-.09f),V(0,0,.04f),.561f,Marine,32);
            m.Ring(V(0,0,.056f),Vector3.forward,.572f,.067f,Gold,48);
            m.Ring(V(0,0,.069f),Vector3.forward,.429f,.02f,Brass,32);
            for (int i = 0; i < 16; i++)
            {
                m.Push(V(0,0,.08f),Rot(0,0,i*22.5f));
                var tip = Y(i%4 == 0 ? .495f : i%2 == 0 ? .372f : .239f);
                m.Tri(default,V(-.101f,.142f,0),tip,i == 0 ? Red : Pine,Vector3.forward);
                m.Tri(default,V(.101f,.142f,0),tip,i == 0 ? Coral : Paper,Vector3.forward);
                m.Pop();
            }
            m.Glow = .635f;
            m.Gem(V(0,0,.129f),Vector3.one*.114f,Aqua,12,6);
            m.Glow = 0;
            m.Pop();
        }

        private static void Dial(MeshDraft m)
        {
            m.Push(default,Turn(-15));
            Rotunda.Lantern(m,.571f);
            m.Pipe(V(0,0,.226f),V(0,0,.314f),.286f,Brass,24);
            m.Pipe(V(0,0,.311f),V(0,0,.335f),.245f,Paper,24);
            for (int i = 0; i < 12; i++)
            {
                m.Push(V(0,0,.34f),Rot(0,0,i*30));
                m.Block(Y(.208f),V(.014f,.041f,.017f),Bark);
                m.Pop();
            }
            m.Pipe(V(0,0,.35f),V(0,.182f,.35f),.017f,Marine);
            m.Pipe(V(0,0,.35f),V(-.072f,-.123f,.35f),.023f,Cherry);
            m.Pop();
        }

        private static void Tower(MeshDraft m)
        {
            Base(m);
            for (int i = 0; i < 4; i++)
                m.Cone(Y(-.255f+i*.157f),Y(-.097f+i*.157f),.244f-i*.023f,.221f-i*.023f,
                    i%2 == 0 ? Cherry : Paper,12);
            m.Pipe(Y(.35f),Y(.408f),.241f,Marine,12);
            m.Glow = 3.6f;
            m.Pipe(Y(.409f),Y(.593f),.125f,Gold,10);
            m.Glow = 0;
            m.Cone(Y(.59f),Y(.716f),.207f,0,Teal,12);
            for (int i = 0; i < 3; i++)
                m.Gem(V(-.37f,.028f+.09f*i,.183f),V(.156f,.065f,.076f),Paper);
        }

        private static void Halo(MeshDraft m, float r, Color32 tint)
        {
            var center = V(0,0,-.181f);
            m.Glow = .49f;
            m.Ring(center,Vector3.forward,r,.03f,tint,48);
            m.Ring(center,Vector3.forward,r+.057f,.012f,tint,48);
            m.Glow = 0;
        }

        private static void Relics(MeshDraft m)
        {
            Halo(m,.487f,Gold);
            for (int i = -1; i <= 1; i++)
            {
                m.Push(V(i*.385f,-.116f+.257f*(1-i*i),0),Rot(-16,i*24,-i*26));
                m.Gem(default,V(.265f,.409f,.267f),Gold,6,2,0);
                m.Glow = .847f;
                m.Gem(V(0,0,.114f),V(.211f,.311f,.246f),i == 0 ? Aqua : i < 0 ? Coral : Violet,6,2,0);
                m.Glow = 0;
                m.Pop();
            }
        }

        private static void Crown(MeshDraft m)
        {
            m.Push(default,Rot(-16,11,6));
            m.Pipe(Y(-.354f),Y(-.181f),.496f,Marine,12);
            m.Pipe(Y(-.354f),Y(-.313f),.513f,Gold,12);
            m.Pipe(Y(-.201f),Y(-.154f),.511f,Gold,12);
            for (int i = 0; i < 12; i++)
            {
                m.Push(default,Turn(i*30));
                m.Cone(V(0,-.199f,.418f),V(0,i%2 == 0 ? .371f : .134f,.584f),.126f,.006f,
                    i%2 == 0 ? Gold : Cherry,5);
                if (i%2 == 0)
                {
                    m.Glow = 1.44f;
                    m.Gem(V(0,.389f,.58f),V(.079f,.115f,.079f),i == 0 ? Aqua : Coral,5,2,0);
                    m.Glow = 0;
                }
                m.Pop();
            }
            m.Glow = 1;
            m.Gem(default,V(.255f,.577f,.255f),Coral,5,2,0);
            m.Glow = 0;
            m.Pop();
        }
    }
}
