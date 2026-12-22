using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>The mill's reading room. A sector holds one window, one lamp and one cabinet bay.</summary>
    internal static class Rotunda
    {
        public const int Sectors = 15;
        public const float Step = 360f/Sectors;
        public const float Radius = 12;
        private static readonly Color32 Mahogany = C(0x482639), Cedar = C(0x914936), Plaster = C(0xffdeab),
            Glaze = C(0x0c4056), SkyBlue = C(0x3578ae), Azure = C(0x101e56), Dew = C(0x93f6ff);
        private static readonly Color32[] Volumes =
        {
            C(0x1c857c), C(0x9b2d34), C(0x365984), C(0xe0a043), C(0x823255), C(0x70433a), C(0x237682)
        };

        public static void Build(Transform root, Palette palette)
        {
            var floor = new MeshDraft(26000);
            Floor(floor);
            floor.Spawn(root,"Marquetry",palette.Surface,false,false);
            Box(root,Y(-.22f),V(26,.44f,26));
            var hall = new MeshDraft(82000);
            var books = new MeshDraft(100000);
            var random = new System.Random(1703);
            for (int i = 0; i < Sectors; i++)
            {
                var yaw = Turn(180+i*Step);
                var wall = Node(root,"Bay",default,yaw);
                Box(wall,V(0,5,Radius+.03f),V(5.32f,12,1.24f));
                var center = yaw*V(0,0,Radius);
                hall.Push(center,yaw);
                Bay(hall,i,random);
                hall.Pop();
                if (i == 0) continue;
                books.Push(center,yaw);
                Case(books,random);
                books.Pop();
            }
            hall.Spawn(root,"Arches and vaults",palette.Surface,false,false);
            books.Spawn(root,"Archive",palette.Surface,false,false);
            Ceiling(root,palette);
        }

        private static void Floor(MeshDraft m)
        {
            m.Pipe(Y(-.13f),Y(-.012f),13,Mahogany,64);
            for (int i = -21; i <= 21; i++)
            {
                float z = i*.582f;
                float edge = Mathf.Sqrt(13*13-z*z);
                int n = Mathf.CeilToInt(edge/3.48f)+1;
                float offset = i%3*1.16f;
                for (int j = -n; j < n; j++)
                {
                    float a = Mathf.Max(-edge,j*3.48f+offset), b = Mathf.Min(edge,(j+1)*3.48f+offset);
                    if (b-a < .1f) continue;
                    float factor = .86f+.16f*Mathf.Sin(32*i+379*j);
                    m.Block(V((a+b)/2,-.052f,z),V(b-a-.014f,.104f,.57f),Shade(Cedar,factor));
                    m.Block(V(a+.092f,.002f,z),V(.046f,.004f,.046f),Brass,Turn(45));
                }
            }

            // Twelve-point woven compass. Shorter points indicate the subdivisions on its rose.
            m.Pipe(Y(.005f),Y(.018f),4.91f,Glaze,96);
            m.Ring(Y(.021f),Y(1),4.91f,.135f,Brass,96);
            m.Ring(Y(.025f),Y(1),4.69f,.031f,Gold,96);
            m.Ring(Y(.022f),Y(1),4.16f,.047f,Pine,96);
            m.Ring(Y(.024f),Y(1),3.66f,.07f,LightTeal,96);
            m.Ring(Y(.022f),Y(1),2.5f,.084f,Brass,64);
            m.Ring(Y(.025f),Y(1),2.27f,.032f,Gold,64);
            for (int i = 0; i < 72; i++)
            {
                m.Push(default,Turn(i*5));
                m.Block(V(0,.028f,4.42f),V(.097f,.015f,i%3 == 0 ? .32f : .102f),i%3 == 0 ? Gold : Pine,Turn(45));
                if (i%3 == 0)
                {
                    bool main = i%6 == 0;
                    float y = main ? .042f : .036f;
                    Vector3 tip = V(0,y,main ? 4.08f : 3.34f), basePoint = V(0,y,main ? 1.71f : 2.07f);
                    Vector3 side = V(.306f,0,0);
                    m.Tri(Y(y),basePoint-side,tip,main ? Pine : Teal,Y(1));
                    m.Tri(Y(y),basePoint+side,tip,main ? Gold : LightTeal,Y(1));
                }
                m.Pop();
            }
            m.Pipe(Y(.045f),Y(.049f),.77f,Gold,12);
            m.Pipe(Y(.05f),Y(.054f),.59f,Teal,12);
            m.Block(Y(.057f),V(.58f,.01f,.58f),Cream,Turn(45));
            for (int i = -1; i <= 1; i+=2)
                m.Block(V(i*1.12f,.013f,-8.1f),V(.09f,.022f,6.82f),Gold);
            m.Block(V(0,.012f,-8.1f),V(2.15f,.02f,6.82f),Glaze);
            for (int i = 0; i < 6; i++)
                m.Block(V(0,.029f,-5.53f-i*1.024f),V(.31f,.008f,.31f),Pine,Turn(45));
        }

        private static void Bay(MeshDraft m, int index, System.Random random)
        {
            m.Block(V(0,4.16f,.135f),V(5.19f,8.66f,.37f),Plaster);
            m.Block(V(0,.34f,-.101f),V(5.18f,.68f,.356f),Mahogany);
            m.Block(V(0,4.18f,-.16f),V(5.21f,.38f,.64f),Cedar);
            m.Block(V(0,4.4f,-.22f),V(5.26f,.094f,.672f),Gold);
            if (index == 0) Door(m);
            for (int j = -1; j <= 1; j+=2)
            {
                float x = 2.41f*j;
                m.Block(V(x,4,-.193f),V(.26f,8.39f,.52f),Mahogany);
                m.Block(V(x,4,-.462f),V(.114f,8.39f,.044f),Pine);
                for (int i = 0; i < 3; i++)
                {
                    float y = .46f+i*3.6f;
                    m.Block(V(x,y,-.204f),V(.465f,.293f,.61f),Brass);
                    m.Block(V(x,y+.123f,-.204f),V(.52f,.066f,.694f),Gold);
                }
                m.Beam(V(x,5.91f,-.33f),V(j*.874f,8.06f,-.33f),.21f,.2f,Cedar);
                m.Beam(V(x,6.45f,-.33f),V(j*1.41f,6.45f,-.33f),.15f,.106f,Brass);
            }

            float height = 6.16f;
            var center = V(0,height,-.156f);
            m.Block(center,V(2.65f,3.51f,.166f),Mahogany);
            m.Glow = 1.36f;
            for (int j = 0; j < 4; j++)
            {
                float z = -.251f, x = j*.58f-1.16f;
                m.Quad(V(x,4.61f,z),V(x,7.71f,z),V(x+.58f,7.71f,z),V(x+.58f,4.61f,z),
                    j%2 == 0 ? SkyBlue : Teal,Azure,Vector3.back);
            }
            for (int i = 0; i < 12; i++)
            {
                float px = random.Range(-1.04f,1.04f), py = random.Range(4.83f,7.58f);
                m.Block(V(px,py,-.259f),V(.041f,.084f,.009f),Dew,Rot(0,0,45));
            }
            m.Glow = .4f;
            m.Ring(V(0,height,-.273f),Vector3.back,.923f,.046f,Gold,24);
            m.Glow = 0;
            m.Block(V(0,height,-.306f),V(.066f,3.28f,.108f),Cedar);
            m.Block(V(0,height,-.306f),V(2.47f,.068f,.108f),Cedar);
            m.Block(V(0,height,-.373f),V(.446f,.446f,.113f),Gold,Rot(0,0,45));
            m.Glow = 1;
            m.Gem(V(0,height,-.458f),V(.218f,.398f,.133f),Dew,4,2,0);
            m.Glow = 0;
            m.Block(V(0,8.12f,-.04f),V(5.35f,.39f,.694f),Mahogany);
            m.Block(V(0,7.91f,-.22f),V(5.27f,.07f,.439f),Gold);
            m.Beam(V(0,8.18f,0),V(0,11.52f,-7.06f),.324f,.312f,Cedar);
            m.Quad(V(-2.63f,8.32f,.16f),V(2.63f,8.32f,.16f),V(1.102f,11.63f,-7.04f),
                V(-1.102f,11.63f,-7.04f),Mahogany,Glaze,Vector3.down);
            m.Push(V(0,3.72f,-1.13f));
            m.Pipe(Y(.37f),Y(4.94f),.026f,Brass);
            Lantern(m,.56f);
            m.Pop();
        }

        private static void Door(MeshDraft m)
        {
            m.Block(V(0,1.98f,-.21f),V(3.88f,4.22f,.37f),Mahogany);
            m.Block(V(0,1.895f,-.419f),V(3.42f,3.83f,.121f),Teal);
            for (int i = -5; i <= 5; i++)
            {
                m.Block(V(.31f*i,1.84f,-.492f),V(.019f,3.73f,.019f),Glaze);
                m.Block(V(.31f*i,3.67f,-.501f),V(.067f,.067f,.07f),Gold,Rot(0,0,45));
            }
            m.Block(V(0,2.08f,-.539f),V(1.09f,1.09f,.164f),Brass,Rot(0,0,45));
            m.Glow = 1.35f;
            m.Block(V(0,2.08f,-.624f),V(.79f,.79f,.023f),Gold,Rot(0,0,45));
            m.Glow = 0;
            m.Gem(V(-1.35f,1.17f,-.554f),Vector3.one*.157f,Gold);
        }

        private static void Case(MeshDraft m, System.Random random)
        {
            m.Block(V(0,2,-.163f),V(4.31f,3.98f,.206f),Mahogany);
            for (int j = -1; j <= 1; j++) m.Block(V(j*2.127f,2,-.323f),V(.113f,3.99f,.519f),Cedar);
            for (int i = 0; i <= 5; i++)
            {
                float y = .614f+i*.666f;
                m.Block(V(0,y,-.36f),V(4.4f,.1f,.543f),Cedar);
                m.Block(V(0,y+.042f,-.633f),V(4.42f,.032f,.026f),Brass);
                if (i == 5) break;
                for (int j = -1; j <= 1; j+=2)
                {
                    float x = .08f;
                    while (x < 1.94f)
                    {
                        float w = random.Range(.12f,.275f), h = random.Range(.27f,.563f);
                        if (x+w > 2.065f) break;
                        float center = j*(x+w*.5f);
                        var tint = Volumes[random.Next(Volumes.Length)];
                        m.Block(V(center,y+.056f+h*.5f,-.425f),V(w-.01f,h,.289f),tint);
                        if (random.Next(3) != 0)
                            m.Block(V(center,y+.055f+h*.774f,-.576f),V(w*.93f,.023f,.025f),Gold);
                        x += w;
                    }
                }
            }
        }

        public static void Lantern(MeshDraft m, float size)
        {
            m.Push(default,null,size);
            m.Cone(Y(-.812f),Y(-.662f),.33f,.487f,Brass,8);
            m.Glow = 3.06f;
            m.Cone(Y(-.689f),Y(.653f),.446f,.485f,C(0xffc560),8);
            m.Glow = 0;
            for (int j = 0; j < 8; j++)
            {
                var p = Polar(j*Mathf.PI/4,.471f);
                m.Pipe(p*.955f-Y(.671f),p*1.06f+Y(.68f),.039f,Cedar,5);
            }
            m.Cone(Y(.651f),Y(.769f),.592f,.513f,Gold,8);
            m.Cone(Y(.765f),Y(1.039f),.521f,.06f,Glaze,8);
            m.Gem(Y(-.972f),V(.153f,.292f,.153f),Gold,6,2,0);
            m.Pop();
        }

        private static void Ceiling(Transform root, Palette palette)
        {
            var m = new MeshDraft(12500);
            m.Glow = 1.1f;
            m.Cone(Y(11.5f),Y(13.73f),5.27f,.16f,Azure,30);
            m.Glow = 0;
            for (int i = 0; i < 15; i++)
            {
                m.Push(default,Turn(180+i*Step));
                m.Beam(V(0,13.6f,0),V(0,11.44f,5.03f),.128f,.14f,Gold);
                for (int j = 0; j < 5; j++)
                {
                    float z = .785f+j*.836f;
                    m.Glow = 2.45f;
                    m.Gem(V(Mathf.Sin(i*5+j*8)*z*.15f,11.446f,z),Vector3.one*(j%2 == 0 ? .048f : .03f),Dew,4,2,0);
                }
                m.Glow = 0;
                m.Pop();
            }
            m.Ring(Y(11.41f),Y(-1),5.33f,.527f,Brass,60);
            m.Ring(Y(11.36f),Y(-1),5.14f,.139f,Gold,60);
            m.Pipe(Y(8.35f),Y(12.69f),.134f,Brass);
            m.Spawn(root,"Star glass",palette.Surface,false,false);
        }
    }
}
