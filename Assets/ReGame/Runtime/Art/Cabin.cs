using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Modular timber-frame kit. Each wall attaches to the north edge in local space.</summary>
    internal sealed partial class Cabin
    {
        public const float Deck = .64f;
        public const float WallTop = 2.66f;
        public const float DoorHeight = 2.16f;
        public const float DoorHalf = .73f;
        public const float Edge = Rules.Tile/2;
        public const int StepCount = 4;
        public const float StepRun = .42f;
        public const float StepRise = Deck / StepCount;

        private static readonly Cabin[] Styles =
        {
            new Cabin(Bark,Walnut,Oak,Pine,Paper,Cream,Teal,C(0xd04735)),
            new Cabin(C(0x284659),C(0x426173),C(0x589091),C(0xbdd8b6),C(0xe5f6ef),C(0xc5eddf),C(0x11689a),C(0x168a95)),
            new Cabin(C(0x6c353e),C(0x9b4a48),C(0xcf7362),C(0xf5c495),C(0xffede2),C(0xffd6d0),C(0xad4164),C(0x51863e)),
            new Cabin(C(0x373051),C(0x584775),C(0x786592),C(0xb8aabe),C(0xfff4e4),C(0xe9d9f8),C(0x4d5dae),C(0x563887))
        };
        private readonly Color32 bark, walnut, oak, pine, paper, cream, teal;
        public readonly Color32 Tile;
        public Color32 Trim => teal;
        public Color32 Wall => cream;

        public static Cabin For(Finish style) => Styles[(int)style];

        private Cabin(Color32 beam, Color32 post, Color32 brace, Color32 plank, Color32 fill,
            Color32 plaster, Color32 trim, Color32 roof)
        {
            bark = beam;
            walnut = post;
            oak = brace;
            pine = plank;
            paper = fill;
            cream = plaster;
            teal = trim;
            Tile = roof;
        }

        public void Model(MeshDraft m, Piece kind)
        {
            switch (kind)
            {
                case Piece.Floor: Floor(m); break;
                case Piece.Wall: Panel(m,false); break;
                case Piece.Door: Panel(m,true); break;
                case Piece.Roof: Roof(m); break;
                case Piece.Stairs: Stairs(m); break;
                case Piece.Bench: Workbench(m); break;
                case Piece.Chest: Chest(m); break;
                case Piece.Forester:
                case Piece.Driller: Dock(m,kind); break;
                case Piece.Gardener: Orchard(m); break;
                case Piece.Relay: Plinth(m); break;
                case Piece.Railing: Balustrade(m); break;
                case Piece.Bed: Bed(m); break;
                case Piece.Lantern: Lantern(m); break;
            }
        }

        private void Floor(MeshDraft m)
        {
            m.Block(Y(.21f),V(2.89f,.53f,2.89f),Slate);
            for (int i = 0; i < 4; i++)
            {
                m.Push(Vector3.zero,Turn(i*90));
                m.Block(V(0,.47f,1.41f),V(2.98f,.19f,.17f),bark);
                for (int j = -1; j <= 1; j++)
                {
                    m.Block(V(j*.90f,.18f,1.42f),V(.86f,.42f,.14f),j == 0 ? Metal : Stone);
                    m.Block(V(j*.90f,.46f,1.493f),V(.09f,.09f,.035f),Brass,Rot(0,0,45));
                }
                m.Block(V(1.34f,.28f,1.34f),V(.31f,.57f,.31f),walnut);
                m.Block(V(1.34f,.46f,1.34f),V(.32f,.11f,.32f),Brass);
                m.Pop();
            }
            m.Block(Y(Deck-.094f),V(2.99f,.11f,2.99f),walnut);
            for (int j = -4; j <= 4; j++)
                m.Block(V(j*.333f,Deck-.046f,0),V(.322f,.092f,2.99f),Shade(pine,.79f+.05f*((j+6)%3)));
            for (int i = -1; i <= 1; i+=2)
                for (int j = -4; j <= 4; j++)
                    m.Block(V(j*.333f,Deck+.006f,i*1.26f),V(.047f,.012f,.047f),bark);
        }

        private void Panel(MeshDraft m, bool door)
        {
            m.Push(V(0,0,Edge));
            m.Block(Y(WallTop-.105f),V(3,.21f,.21f),bark);
            m.Block(Y(WallTop-.211f),V(3,.072f,.219f),pine);
            m.Block(Y(2.32f),V(2.89f,.274f,.102f),cream);
            for (int side = -1; side <= 1; side+=2)
            {
                float x = side*1.37f;
                m.Block(V(x,1.31f,0),V(.22f,2.64f,.214f),walnut);
                m.Block(V(x,.15f,0),V(.24f,.30f,.24f),bark);
                m.Block(V(x,.31f,0),V(.25f,.054f,.25f),Brass);
                m.Block(V(x,2.27f,0),V(.24f,.20f,.24f),oak);
                m.Block(V(side*1.02f,1.12f,0),V(.57f,2.25f,.116f),paper);
                m.Block(V(side*1.023f,.14f,0),V(.58f,.28f,.18f),bark);
                m.Block(V(side*1.02f,.31f,0),V(.56f,.09f,.149f),pine);
                m.Block(V(side*.79f,1.12f,0),V(.13f,2.25f,.177f),walnut);
                m.Beam(V(side*.85f,.38f,0),V(side*1.27f,1.15f,0),.157f,.094f,oak);
                m.Beam(V(side*.84f,2.05f,0),V(side*1.27f,1.49f,0),.157f,.094f,oak);
            }
            m.Block(Y(2.177f),V(1.67f,.134f,.194f),bark);
            m.Block(Y(2.314f),V(.26f,.26f,.171f),Brass,Rot(0,0,45));
            m.Glow = -1.42f;
            m.Block(Y(2.314f),V(.14f,.14f,.20f),Aqua,Rot(0,0,45));
            m.Glow = 0;
            if (!door)
            {
                m.Block(Y(.52f),V(1.58f,1.04f,.119f),cream);
                m.Block(Y(.148f),V(1.6f,.296f,.17f),bark);
                m.Block(Y(.307f),V(1.56f,.078f,.149f),pine);
                m.Block(Y(1.027f),V(1.75f,.114f,.31f),walnut);
                m.Block(Y(1.109f),V(1.83f,.069f,.328f),pine);
                m.Block(Y(1.62f),V(.076f,1.02f,.111f),walnut);
                m.Block(Y(1.69f),V(1.54f,.064f,.10f),walnut);
                for (int i = -1; i <= 1; i+=2)
                {
                    m.Block(V(.59f*i,.66f,0),V(.081f,.57f,.137f),oak);
                    m.Block(V(.4f*i,.64f,0),V(.17f,.17f,.144f),teal,Rot(0,0,45));
                }
            }
            m.Pop();
        }

        public void DoorLeaf(MeshDraft m, int side)
        {
            m.Block(Y(1.048f),V(.714f,2.093f,.118f),Ink);
            for (int k = -1; k <= 1; k++)
                m.Block(V(k*.234f,1.048f,0),V(.224f,2.062f,.128f),k == 0 ? Shade(teal,.87f) : teal);
            for (int j = 0; j < 3; j++)
            {
                float y = j == 2 ? 1.89f : .171f+j*.721f;
                m.Block(Y(y),V(.731f,.124f,.154f),bark);
                m.Block(Y(y+.063f),V(.73f,.042f,.161f),pine);
                m.Block(V(side*.244f,y,0),V(.10f,.10f,.165f),Gold,Rot(0,0,45));
            }
            m.Block(Y(1.486f),V(.29f,.29f,.142f),Gold,Rot(0,0,45));
            m.Glow = -1.14f;
            m.Block(Y(1.486f),V(.178f,.178f,.154f),Aqua,Rot(0,0,45));
            m.Glow = 0;
            m.Block(V(-side*.25f,1.09f,0),V(.129f,.234f,.143f),bark);
            m.Pipe(V(-side*.25f,1.09f,-.168f),V(-side*.25f,1.09f,.168f),.078f,Gold);
        }

        private void Roof(MeshDraft m)
        {
            m.Push(Y(WallTop));
            var dark = Shade(Tile,.66f);
            m.Block(Y(.003f),V(2.98f,.10f,2.98f),walnut);
            for (int i = -1; i <= 1; i+=2)
            {
                var a = V(-1.51f,0,1.45f*i);
                var b = V(1.51f,0,1.45f*i);
                var peak = V(0,1.07f,1.45f*i);
                m.Tri(a,b,peak,cream,Vector3.forward*i);
                m.Beam(a,peak,.178f,.164f,bark);
                m.Beam(b,peak,.178f,.164f,bark);
                m.Block(V(0,.477f,1.449f*i),V(.14f,.95f,.129f),walnut);
                m.Block(V(0,.395f,1.451f*i),V(.438f,.438f,.156f),teal,Rot(0,0,45));
                m.Block(V(0,.395f,1.452f*i),V(.26f,.26f,.175f),Gold,Rot(0,0,45));
                m.Block(V(.818f*i,.49f,0),V(2.015f,.146f,3.13f),dark,Rot(0,0,-i*35));
                for (int row = 0; row < 5; row++)
                {
                    float x = (row+.53f)*.328f;
                    for (int k = -3; k <= 3; k++)
                    {
                        var color = (row+5*k+35)%3 == 0 ? Shade(Tile,1.142f) : Tile;
                        m.Block(V(x*i,1.19f-x*.702f,k*.454f),V(.44f,.092f,.447f),color,Rot(0,0,-32*i));
                    }
                }
                m.Block(V(i*1.585f,-.016f,0),V(.151f,.16f,3.24f),dark);
                m.Block(V(i*1.585f,-.114f,0),V(.157f,.047f,3.22f),Gold);
            }
            m.Pipe(V(0,1.175f,-1.66f),V(0,1.175f,1.66f),.126f,walnut,8);
            for (int i = -1; i <= 1; i+=2)
                m.Gem(V(0,1.195f,i*1.62f),V(.157f,.216f,.157f),Gold,6,3);
            m.Pop();
        }

        private void Stairs(MeshDraft m)
        {
            for (int i = 0; i < StepCount; i++)
            {
                float h = Deck-i*StepRise;
                Vector3 c = V(0,0,Edge+(i+.5f)*StepRun);
                m.Block(c+Y((h-.08f)/2),V(1.83f,h-.06f,StepRun),walnut);
                m.Block(c+Y(h-.056f),V(1.94f,.112f,StepRun),i%2 == 0 ? oak : pine);
                for (int j = -1; j <= 1; j+=2)
                    m.Block(c+Y(h-.04f)+V(j*.827f,0,0),V(.069f,.096f,.082f),bark);
            }
            for (int i = -1; i <= 1; i+=2)
            {
                float x = i*1.012f;
                m.Beam(V(x,.63f,1.47f),V(x,.042f,3.24f),.13f,.173f,bark);
                m.Block(V(x,.237f,3.07f),V(.181f,.49f,.181f),walnut);
                m.Block(V(x,.481f,3.07f),V(.21f,.074f,.211f),Brass);
            }
        }

        private void Workbench(MeshDraft m)
        {
            for (int i = -1; i <= 1; i+=2)
            for (int j = -1; j <= 1; j+=2)
            {
                Vector3 pos = V(i*.826f,0,j*.385f);
                m.Block(pos+Y(.514f),V(.183f,1.03f,.173f),walnut);
                m.Block(pos+Y(.149f),V(.198f,.159f,.186f),Brass);
                m.Block(pos+Y(.79f),V(.211f,.124f,.221f),Iron);
            }
            m.Block(Y(.304f),V(1.94f,.135f,.85f),bark);
            m.Block(Y(.895f),V(2.12f,.145f,1.12f),bark);
            for (int i = -1; i <= 1; i++)
                m.Block(V(0,1.021f,i*.396f),V(2.16f,.124f,.385f),i == 0 ? oak : pine);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Block(V(.859f*j,1.381f,-.491f),V(.105f,.83f,.113f),bark);
                m.Block(V(.859f*j,1.78f,-.491f),V(.12f,.09f,.12f),Brass);
            }
            m.Block(V(0,1.528f,-.484f),V(1.79f,.214f,.071f),teal);
            m.Block(V(0,1.525f,-.411f),V(.262f,.262f,.09f),Gold,Rot(0,0,45));
            m.Block(V(0,1.525f,-.355f),V(.132f,.132f,.042f),Aqua,Rot(0,0,45));
            // Anvil, hammer, rolled plans and ore stock.
            m.Block(V(.48f,1.118f,0),V(.705f,.111f,.439f),Iron);
            m.Block(V(.48f,1.257f,0),V(.327f,.28f,.318f),Slate);
            m.Block(V(.48f,1.406f,0),V(.682f,.141f,.435f),Metal);
            m.Cone(V(.179f,1.4f,0),V(-.13f,1.443f,0),.136f,.029f,Metal,7);
            m.Pipe(V(-.73f,1.122f,.382f),V(-.43f,1.122f,-.151f),.043f,bark,6);
            m.Block(V(-.44f,1.15f,-.143f),V(.42f,.162f,.167f),Iron,Turn(-29));
            m.Pipe(V(-.291f,1.109f,.258f),V(-.164f,1.109f,-.095f),.062f,paper);
            for (int i = 0; i < 3; i++)
                m.Block(V(-.541f+i*.357f,.471f,.13f),V(.278f,.194f,.388f),i == 2 ? Metal : Brass);
            m.Block(V(0,.854f,.588f),V(.37f,.32f,.059f),teal);
            m.Block(V(0,.854f,.618f),V(.13f,.13f,.061f),Gold,Rot(0,0,45));
        }

        private void Chest(MeshDraft m)
        {
            m.Block(Y(.348f),V(1.64f,.622f,.93f),bark);
            for (int i = 0; i < 3; i++)
                m.Block(Y(.17f+i*.193f),V(1.663f,.176f,.948f),i == 1 ? oak : walnut);
            m.Block(Y(.079f),V(1.7f,.117f,.992f),Iron);
            m.Block(Y(.652f),V(1.71f,.1f,.996f),Brass);
            m.Pipe(V(-.824f,.621f,0),V(.824f,.621f,0),.464f,teal,12);
            for (int i = -1; i <= 1; i+=2)
            {
                m.Block(V(.651f*i,.42f,0),V(.115f,.75f,1.01f),Iron);
                m.Pipe(V(i*.711f,.626f,0),V(i*.591f,.626f,0),.489f,Brass,12);
                m.Gem(V(i*.655f,.236f,.495f),V(.051f,.054f,.042f),Gold);
            }
            m.Block(V(0,.61f,.498f),V(.315f,.315f,.085f),Gold,Rot(0,0,45));
            m.Block(V(0,.61f,.55f),V(.17f,.17f,.051f),Ink,Rot(0,0,45));
            m.Block(V(0,.61f,.58f),V(.091f,.091f,.026f),Aqua,Rot(0,0,45));
        }

        private void Dock(MeshDraft m, Piece kind)
        {
            var band = kind == Piece.Forester ? teal : walnut;
            m.Cone(Y(-.023f),Y(.178f),.886f,.834f,Iron,8);
            m.Cone(Y(.174f),Y(.294f),.772f,.706f,band,8);
            m.Cone(Y(.289f),Y(.35f),.628f,.628f,Brass,8);
            m.Ring(Y(.361f),Vector3.up,.515f,.052f,Aqua,24);
            for (int i = 0; i < 4; i++)
            {
                m.Push(Polar(i*Mathf.PI/2+.7854f,.774f),Turn(45+i*90));
                m.Block(Y(.206f),V(.198f,.38f,.155f),Metal);
                m.Block(Y(.401f),V(.213f,.064f,.178f),Gold);
                m.Pop();
            }
        }

        public void Automaton(MeshDraft m, Piece kind, int rank)
        {
            if (kind == Piece.Gardener) { Bee(m,rank); return; }
            bool wood = kind == Piece.Forester;
            Color32 enamel = wood ? teal : Coral;
            m.Gem(Vector3.zero,V(.584f,.536f,.485f),enamel,9,5);
            m.Pipe(Y(-.385f),Y(-.322f),.42f,Brass,9);
            m.Cone(Y(.23f),Y(.4f),.545f,.352f,Gold,10);
            m.Pipe(Y(.4f),Y(.59f),.073f,bark);
            m.Gem(V(0,.016f,.308f),V(.51f,.303f,.262f),Brass,10,5);
            m.Gem(V(0,.017f,.354f),V(.483f,.263f,.231f),Ink,10,5);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Glow = 1.65f;
                m.Gem(V(.177f*j,.029f,.562f),V(.063f,.101f,.034f),Aqua,7,4);
                m.Glow = 0;
                m.Gem(V(.571f*j,-.087f,.031f),V(.156f,.173f,.187f),Gold);
                m.Gem(V(.64f*j,-.204f,.177f),V(.131f,.163f,.15f),Iron);
                m.Gem(V(.206f*j,-.443f,.188f),V(.164f,.121f,.19f),bark);
            }
            m.Push(V(-.68f,-.126f,.227f),Rot(-21,0,18),.53f);
            Outfit.Blade(m,wood ? Tool.Axe : Tool.Pick,0);
            m.Pop();
            for (int i = 0; i < rank; i++)
                m.Block(V((i-(rank-1)*.5f)*.127f,.277f,.417f),V(.084f,.084f,.055f),Aqua,Rot(0,0,45));
        }

        public void Rotor(MeshDraft m, Piece kind)
        {
            m.Gem(Vector3.zero,V(.121f,.097f,.121f),Brass);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Gem(V(.345f*j,0,0),V(.34f,.061f,.118f),kind == Piece.Forester ? Mint : Gold,7,3,.05f,Rot(23,0,0));
                m.Block(V(.518f*j,0,0),V(.071f,.094f,.218f),cream,Rot(23,0,0));
            }
        }
    }
}
