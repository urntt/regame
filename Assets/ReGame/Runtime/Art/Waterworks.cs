using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static partial class CourseScenery
    {
        public static void Cascade(MeshDraft m, MeshDraft water, float r)
        {
            const float top = .37f;
            for (int i = -6; i <= 6; i++)
            {
                Vector3 Channel(float t, float y) => V(i*.046f*r,y,r*(t+.025f*Mathf.Cos(2.41f*i)));
                Vector3 w = Vector3.right*.049f*r;
                Vector3 a = Channel(.01f,top);
                Vector3 b = Channel(1.03f,top);
                Vector3 c = Channel(1.145f,-2.17f);
                Vector3 d = Channel(1.267f,-92f-i);
                var color = i%4 == 0 ? Aqua : C(0x30bfd9);
                water.Quad(a,a+w,b+w,b,color,Y(1));
                water.Quad(b,b+w,c+w,c,Paper,color,Vector3.forward);
                water.Quad(c,c+w,d+w,d,color,Steel,Vector3.forward);
                if (i%2 != 0)
                    m.Gem(b,V(1.27f,.751f,1.33f),C(0xd0f2ff),6,3);
                m.Gem(Channel(1.27f,-72+3*Mathf.Cos(3*i)),V(5.1f,8,5.7f),Steel,6,4);
            }
            m.Gem(Y(.14f),V(.594f*r,.27f,.491f*r),C(0x46bed5),11,3);
        }

        public static void Aqueduct(MeshDraft m, bool pennants, bool gorge)
        {
            Color32 stone = gorge ? C(0xc07650) : C(0xdbb287);
            for (int side = -1; side <= 1; side+=2)
            {
                m.Push(V(side*43,0,0));
                m.Cone(Y(-69),Y(31),4.15f,5.94f,Shade(stone,.89f),8);
                for (int j = 0; j < 4; j++)
                    m.Pipe(Y(-15+j*14),Y(-13+j*14),6.094f,stone,8);
                m.Pipe(Y(29),Y(31.69f),6.67f,Cream,8);
                m.Push(Y(31.66f),null,1.28f);
                Tower(m,gorge ? Ink : Coral,13);
                m.Pop();
                m.Pop();
            }
            m.Block(Y(28.634f),V(87,5.38f,6.739f),stone);
            m.Block(Y(31.463f),V(88,1,7.741f),Sandstone);
            m.Block(Y(26.17f),V(88,.91f,7.341f),Brass);
            if (pennants)
            {
                m.Push(Y(25.53f),null,3.52f);
                Landmarks.Pennants(m,V(-11.17f,0,-.64f),V(11.17f,0,-.64f),.44f,25);
                m.Pop();
            }
            for (int j = -6; j <= 6; j++)
            {
                var a = V(j*5.83f,32,0);
                m.Block(a,V(.68f,2.6f,7.13f),stone);
            }
        }
    }
}
