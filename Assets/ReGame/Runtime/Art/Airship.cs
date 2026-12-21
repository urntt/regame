using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>The envelope and hull share a longitudinal axis. Place the origin at deck level.</summary>
    internal static class Airship
    {
        private const int Sections = 14;
        private const int Panels = 16;

        private static Vector3 Cloth(int section, int panel, float radius = 1)
        {
            float u = section * Mathf.PI / Sections;
            float a = panel * 2 * Mathf.PI / Panels;
            float r = Mathf.Pow(Mathf.Max(0,Mathf.Sin(u)),.77f)*radius;
            return V(Mathf.Sin(a)*3.89f*r,8.73f+Mathf.Cos(a)*3.59f*r,Mathf.Cos(u)*8.24f);
        }

        private static void Envelope(MeshDraft m, Color32 color)
        {
            for (int i = 0; i < Sections; i++)
            for (int j = 0; j < Panels; j++)
            {
                bool band = i is 1 or 12 or 4 or 9;
                Color32 cloth = j%4 == 0 || j%4 == 3 ? Paper : color;
                if (i == 0 || i == Sections-1) cloth = Brass;
                if (band) cloth = Shade(color,.67f);
                Vector3 a = Cloth(i,j), b = Cloth(i,j+1), c = Cloth(i+1,j+1), d = Cloth(i+1,j);
                var normal = (a+b+c+d)*.25f-Y(8.73f);
                normal.z *= .36f;
                if (i == 0) m.Tri(a,c,d,cloth,normal);
                else if (i == Sections-1) m.Tri(a,b,c,cloth,normal);
                else m.Quad(a,b,c,d,cloth,normal);
                if (j%2 == 0) m.Pipe(a,d,.029f,Brass,5);
                if (band)
                {
                    m.Pipe(a,b,.057f,Gold,6);
                    m.Pipe(c,d,.057f,Gold,6);
                    var p = (a+b+c+d)*.25f+normal.normalized*.069f;
                    m.Gem(p,V(.107f,.187f,.126f),Gold,5,2,0);
                }
            }
            for (int i = -1; i <= 1; i += 2)
            {
                m.Push(V(i*3.89f,8.74f,0),Turn(i*90));
                m.Pipe(V(0,0,-.37f),V(0,0,.016f),1.39f,Gold,16);
                m.Pipe(V(0,0,.012f),V(0,0,.065f),1.266f,Teal,16);
                m.Ring(V(0,0,.071f),Vector3.forward,1.127f,.044f,Cream,24);
                for (int j = 0; j < 8; j++)
                {
                    m.Push(V(0,0,.086f),Rot(0,0,45*j));
                    m.Tri(V(-.207f,.061f,0),V(.204f,.061f,0),Y(j%2 == 0 ? 1.18f : .673f),Cream,Vector3.forward);
                    m.Pop();
                }
                m.Block(V(0,0,.149f),V(.44f,.44f,.17f),Gold,Rot(0,0,45));
                m.Pop();
            }
            for (int i = 0; i < 4; i++)
            {
                m.Push(Y(8.73f),Rot(0,0,90*i));
                m.Quad(V(0,2.33f,-4.92f),V(0,4.57f,-7.34f),V(0,4.05f,-9.52f),V(0,0,-7.8f),color,Vector3.right);
                m.Beam(V(0,2.33f,-4.92f),V(0,4.57f,-7.34f),.106f,.149f,Gold);
                m.Beam(V(0,4.57f,-7.34f),V(0,4.05f,-9.52f),.123f,.139f,Brass);
                m.Pop();
            }
        }

        public static Transform Build(Transform root, Palette palette, Color32 color)
        {
            var m = new MeshDraft(40000);
            Envelope(m,color);
            Vector3 Deck(int i, int side)
            {
                float t = i/12f;
                float w = Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.55f);
                return V(side*(.08f+w*1.726f),.845f*(1-w),-5.71f+11.26f*t);
            }
            for (int i = 0; i < 12; i++)
            {
                Vector3 a = Deck(i,-1), b = Deck(i,1), c = Deck(i+1,1), d = Deck(i+1,-1);
                m.Quad(a,b,c,d,i%2 == 0 ? Oak : Pine,Vector3.up);
                for (int side = -1; side <= 1; side+=2)
                {
                    var left = Deck(i,side);
                    var right = Deck(i+1,side);
                    for (int j = 0; j < 4; j++)
                    {
                        Vector3 Point(Vector3 p, int k)
                        {
                            float factor = k*.25f;
                            return V(p.x*(1-factor*factor),p.y-factor*1.79f,p.z*(1-.25f*factor));
                        }
                        m.Quad(Point(left,j),Point(right,j),Point(right,j+1),Point(left,j+1),
                            j == 0 ? Teal : j == 2 ? Walnut : Bark,V(side,-j*.43f,(i-5.5f)*.088f));
                        m.Beam(Point(left,j),Point(right,j),.146f,.084f,j < 2 ? Gold : Oak);
                    }
                    if (i > 1 && i < 11 && i%2 == 0)
                        m.Gem(left-Y(.258f),Vector3.one*.164f,Gold);
                    m.Pipe(left,left+Y(.791f),.053f,Bark);
                    m.Beam(left+Y(.778f),right+Y(.778f),.143f,.112f,Pine);
                    m.Beam(left+Y(.405f),right+Y(.405f),.076f,.069f,Walnut);
                }
            }
            for (int i = -1; i <= 1; i+=2)
            {
                for (int j = 0; j < 4; j++)
                {
                    int section = j switch { 0 => 3, 1 => 5, 2 => 9, _ => 11 };
                    Vector3 rope = Cloth(section,i*5);
                    m.Pipe(Deck(11-j*3,i),rope,.051f,Bark,6);
                    m.Pipe(Deck(9-j*2,i),rope,.039f,Oak,6);
                    m.Gem(rope,Vector3.one*.211f,Gold);
                }
                m.Push(V(i*1.51f,.05f,-.12f),Rot(0,0,-i*12));
                m.Quad(V(0,0,1.81f),V(i*4.81f,0,-.12f),V(i*5.88f,0,-2.51f),V(0,0,-1.31f),color,Vector3.up);
                m.Beam(V(0,0,1.81f),V(i*4.81f,0,-.12f),.143f,.153f,Gold);
                m.Beam(V(0,0,-1.31f),V(i*5.88f,0,-2.51f),.149f,.123f,Bark);
                m.Pop();
            }
            m.Block(V(0,.876f,-2.56f),V(2.27f,1.834f,2.83f),Walnut);
            m.Block(V(0,1.32f,-2.56f),V(2.319f,.615f,2.871f),Gold);
            m.Block(V(0,1.88f,-2.56f),V(2.79f,.297f,3.19f),Teal);
            for (int k = -2; k <= 2; k++) m.Block(V(0,1.321f,-2.56f+k*.592f),V(2.37f,.691f,.151f),Bark);
            Market.Crate(m,V(-.754f,0,1.12f),1,-11);
            Market.Barrel(m,V(.719f,.023f,1.52f),1.1f);
            m.Beam(V(0,.18f,4.6f),V(0,2.17f,7.01f),.245f,.216f,Oak);
            m.Gem(V(0,2.17f,7.01f),V(.284f,.63f,.284f),Gold,7,2);
            m.Pipe(V(0,.8f,-5.59f),V(0,.8f,-6.62f),.361f,Brass,9);
            m.Spawn(root,"Sunbird",palette.Surface);
            var propeller = new MeshDraft();
            for (int k = 0; k < 3; k++)
            {
                propeller.Push(default,Rot(0,0,k*120));
                propeller.Gem(Y(.988f),V(.324f,1.23f,.134f),C(0x34485f),8,5,0,Turn(21));
                propeller.Block(Y(1.809f),V(.44f,.196f,.126f),Gold,Turn(21));
                propeller.Pop();
            }
            propeller.Gem(Vector3.zero,Vector3.one*.43f,Gold);
            var rotor = propeller.Spawn(root,"Propeller",palette.Surface);
            rotor.localPosition = V(0,.8f,-6.69f);
            return rotor;
        }
    }
}
