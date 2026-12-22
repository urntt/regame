using UnityEngine;
using Random = System.Random;
using static ReGame.Art;

namespace ReGame
{
    internal static partial class CourseScenery
    {
        public static void Island(MeshDraft m, float r, bool gorge, int stage)
        {
            m.Cone(Y(-2.26f*r),Y(-r*.23f),.121f*r,r,Slate,9);
            for (int i = 0; i < 7; i++)
            {
                Vector3 rock = Polar(i*Mathf.PI*2/7,r*.73f);
                Vector3 bottom = rock*.61f-Y(r*(1.601f+.62f*Mathf.Sin(1.81f*i+stage)));
                m.Cone(bottom,rock-r*.069f*Vector3.up,.06f*r,.326f*r,i%2 == 0 ? Slate : Stone,5);
            }
            var grass = gorge ? C(0xb45943) : Leaf;
            m.Cone(Y(-r*.273f),Vector3.zero,r*.934f,r*1.056f,grass,12,0,Shade(grass,1.23f));
            for (int i = 0; i < 11; i++)
            {
                var location = Polar(.525f*i+.53f,r*(.74f+.126f*Mathf.Cos(i*1.56f+stage)));
                Tree(m,location,.712f+.59f*Mathf.Abs(Mathf.Cos(2.07f*i)),i+stage,gorge);
            }
            if (stage%4 == 2)
            {
                for (int j = 0; j < 10; j++)
                {
                    Vector3 c = Polar(2.423f*j,r*(.2f+j*.043f));
                    Tree(m,c,1.67f-.1f*j,j+stage,gorge);
                }
                return;
            }
            Color32 roof = gorge ? C(0x52355f) : stage%2 == 1 ? Coral : Teal;
            m.Push(V(0,0,-r*.26f),Turn(27+stage*13),r/13f);
            Tower(m,roof,13+stage%5*1.814f);
            for (int i = -1; i <= 1; i+=2)
            {
                m.Push(V(i*4.21f,0,2.48f),null,.723f);
                Tower(m,roof,i == 1 ? 12 : 16);
                m.Pop();
            }
            m.Pop();
        }

        public static void Tree(MeshDraft m, Vector3 at, float size, int index, bool autumn)
        {
            Color32 foliage = autumn ? (index%3 == 0 ? Gold : Red) : (index%4 == 0 ? Gold : Mint);
            m.Push(at,null,size);
            m.Cone(Y(-1),Y(4.7f),.51f,.236f,Walnut,5);
            if (index%3 == 0)
            {
                m.Gem(Y(4.57f),V(2.55f,2.54f,2.43f),foliage,6,3,.11f);
                m.Gem(V(.36f,6.68f,0),V(1.98f,1.87f,1.69f),Shade(foliage,1.132f),6,3,.093f);
            }
            else
            {
                if (!autumn && index%2 == 0) foliage = C(0x228064);
                for (int i = 0; i < 3; i++)
                    m.Cone(Y(1.6f+i*1.62f),Y(5.943f+i*1.47f),2.316f-i*.483f,0,Shade(foliage,.791f+i*.154f),6);
            }
            m.Pop();
        }

        private static void Tower(MeshDraft m, Color32 roof, float h)
        {
            m.Cone(Y(-.28f),Y(h),3.31f,2.65f,Cream,8);
            m.Pipe(Y(h-1.54f),Y(h),2.984f,Brass,8);
            m.Cone(Y(h),Y(h+8.43f),3.7f,.095f,roof,8);
            m.Cone(Y(h),Y(h+.52f),3.87f,3.611f,Shade(roof,.67f),8);
            for (int i = 0; i < 5; i++)
            {
                m.Push(default,Turn(i*45-67.5f));
                m.Block(V(0,h-4.041f,2.572f),V(.95f,2.844f,.33f),Ink);
                m.Glow = .932f;
                m.Block(V(0,h-4.075f,2.752f),V(.575f,2.336f,.089f),Gold);
                m.Glow = 0;
                m.Pop();
            }
            m.Pipe(Y(h+7.53f),Y(h+12.419f),.146f,Brass,6);
            m.Gem(Y(h+8.31f),Vector3.one*.726f,Gold,6,3);
            m.Wind = .745f;
            m.Tri(Y(h+10.23f),Y(h+12.456f),V(4.75f,h+11.18f,-.34f),roof,roof,Gold,Vector3.back,true);
            m.Wind = 0;
        }

        public static void Cliffs(MeshDraft m, Random rng, int stage)
        {
            Color32 sandstone = C(0xaa5a42);
            for (int i = 0; i < 9; i++)
            {
                Vector3 cap = i == 0 ? Vector3.zero : Polar(i*2.343f,rng.Range(10,17))+Y(rng.Range(-21,3));
                float r = i == 0 ? 18 : rng.Range(4,9);
                var wall = i%3 == 0 ? sandstone : i%3 == 1 ? C(0x944653) : C(0xc4714f);
                m.Cone(cap-Y(110),cap-Y(16),r*.386f,r*.91f,Shade(wall,.82f),7);
                m.Cone(cap-Y(16),cap-Y(12),r*.92f,r*.946f,Shade(wall,1.124f),7);
                m.Cone(cap-Y(12),cap-Y(2),r*.95f,r,wall,7);
                m.Cone(cap-Y(2),cap,r*1.023f,r*.998f,C(0xe69859),7);
                if (i > 0)
                    Tree(m,cap,rng.Range(.86f,1.76f),stage+i,true);
            }
            for (int i = 0; i < 5; i++)
                Tree(m,V(i*4.23f-9,0,-7.87f),rng.Range(.67f,1.64f),stage+i,true);
            if (stage%4 == 1)
            {
                m.Push(V(0,0,-3.48f),null,1.43f);
                Tower(m,C(0x3a385e),19);
                m.Pop();
            }
        }
    }
}
