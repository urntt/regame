using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    // All rigging uses the pilot's point of suspension as its local origin.
    internal static class SkySail
    {
        public const float Span = 3.74f;
        public static readonly Vector3 Tip = V(Span,.65f,-1.21f);

        public static Color32 Cloth(Finish style) => style switch
        {
            Finish.Lagoon => C(0x139ea6),
            Finish.Orchard => C(0xd84076),
            Finish.Twilight => C(0x7550ce),
            _ => C(0xe14721)
        };

        public static Color32 Silk(Finish style) => style switch
        {
            Finish.Lagoon => C(0x72f8de),
            Finish.Orchard => C(0xffb6a3),
            Finish.Twilight => C(0xc29bff),
            _ => C(0xffb03c)
        };

        public static void Scarf(MeshDraft m, Finish style)
        {
            Color32 color = Cloth(style), tip = Silk(style);
            for (int i = -1; i <= 1; i += 2)
            {
                float length = i < 0 ? 1.07f : .79f;
                Vector3 a = V(i*.09f,1.435f,-.21f), b = V(i*.24f,1.4f,-.18f);
                Vector3 c = V(i*.47f,1.16f,-length*.86f), d = V(i*.29f,1.215f,-length);
                m.Wind = .223f;
                m.Quad(a,b,c,d,color,tip,Vector3.up,true);
                m.Quad(c,d,d+V(0,-.01f,-.054f),c+V(0,-.01f,-.054f),Gold,Vector3.back);
                m.Tri(c+V(0,-.01f,-.05f),d+V(0,-.01f,-.05f),V(i*.43f,1.134f,-length-.215f),tip,Vector3.up);
                m.Wind = 0;
            }
            m.Glow = .81f;
            m.Gem(V(0,1.385f,.327f),V(.066f,.082f,.04f),tip,5,2,0);
            m.Glow = 0;
        }

        public static void Wings(MeshDraft m, Finish style)
        {
            Color32 color = Cloth(style), tip = Silk(style);
            var prow = V(0,.787f,1.75f);
            for (int sign = -1; sign <= 1; sign+=2)
            {
                Vector3 Mirror(Vector3 v) => V(sign*v.x,v.y,v.z);
                Vector3 Fore(float t) => Mirror(Vector3.Lerp(prow,Tip,t)+
                    V(.28f,.187f,.607f)*Mathf.Sin(t*Mathf.PI));
                Vector3 Aft(float t) => Mirror(Vector3.Lerp(V(0,.243f,-.624f),Tip,t)+
                    V(-.057f,-.29f,-.846f)*Mathf.Sin(t*Mathf.PI));
                Vector3 ClothPoint(float t, float u) => Vector3.Lerp(Fore(t),Aft(t),u)+Y(
                    (1-t)*.275f*Mathf.Sin(u*Mathf.PI)+.038f*Mathf.Sin(t*6*Mathf.PI)*(1-u));
                const int panels = 6;
                for (int i = 0; i < panels; i++)
                {
                    float a = (float)i/panels, b = (i+1f)/panels;
                    Vector3 A(float u) => ClothPoint(a,u);
                    Vector3 B(float u) => ClothPoint(b,u);
                    Color32 fill = i == 0 ? Paper : i == 4 ? tip : Shade(color,1.08f-.053f*i);
                    void Panel(float from, float to, Color32 low, Color32 high)
                    {
                        Vector3 n = Vector3.Cross(A(to)-A(from),B(from)-A(from)).normalized;
                        m.Quad(A(from),B(from),B(to),A(to),low,high,n.y < 0 ? -n : n);
                    }
                    Panel(0,.31f,tip,fill);
                    Panel(.31f,.735f,fill,fill);
                    Panel(.735f,.817f,Paper,Cream);
                    Panel(.817f,1,color,tip);
                    m.Pipe(A(0),B(0),.053f,Bark,6);
                    m.Pipe(A(1),B(1),.04f,Brass,5);
                    m.Pipe(A(0),A(.31f),.031f,Gold,5);
                    m.Pipe(A(.31f),A(.735f),.027f,Brass,5);
                    m.Pipe(A(.735f),A(1),.019f,Gold,5);
                    // A four-pointed star in each of the two main panels.
                    if (i == 1 || i == 2)
                    {
                        Vector3 S(float u, float v) => Vector3.Lerp(A(v),B(v),u)+Y(.032f);
                        m.Glow = .46f;
                        m.Quad(S(.08f,.55f),S(.5f,.45f),S(.92f,.55f),S(.5f,.64f),Cream,Y(1));
                        m.Quad(S(.385f,.54f),S(.5f,.315f),S(.615f,.54f),S(.5f,.729f),Paper,Y(1));
                        m.Glow = 0;
                    }
                }
                m.Cone(Fore(.802f),Mirror(Tip),.073f,.084f,Gold,6);
                m.Pipe(V(0,.245f,.13f),Aft(.5f)-Y(.039f),.033f,Walnut,6);
                m.Pipe(Fore(.59f),V(sign*.421f,-.34f,.616f),.016f,Cream,5);
                m.Pipe(Fore(.18f),V(sign*.421f,-.34f,.616f),.037f,Bark,6);
                m.Glow = 1.64f;
                m.Gem(Mirror(Tip),V(.113f,.126f,.189f),tip,6,3,0);
                m.Glow = 0;
            }
            m.Pipe(V(-.57f,-.34f,.616f),V(.57f,-.34f,.616f),.049f,Gold);
            m.Cone(V(0,.24f,-.86f),prow,.09f,.143f,Bark);
            m.Gem(V(0,.348f,-.641f),V(.2f,.245f,.125f),Gold,7,2,0);
            m.Glow = 1.25f;
            m.Gem(V(0,.38f,-.713f),V(.127f,.166f,.105f),Aqua,6,2,0);
            m.Glow = 0;
        }

        public static Transform Pilot(Transform parent, Palette paint, Finish style, int armor)
        {
            var m = new MeshDraft(15800);
            Wings(m,style);
            m.Push(V(0,-1.59f,0),Rot(9,0,0));
            Outfit.Explorer(m,Teal,armor,sail:style);
            for (int sign = -1; sign <= 1; sign+=2)
            {
                m.Push(V(.125f*sign,.865f,0),Rot(35,sign*-12,sign*7));
                Outfit.Leg(m);
                m.Pop();
                m.Push(V(.272f*sign,1.262f,0),Rot(-74,sign*8,0),.73f);
                Outfit.Sleeve(m,Teal,armor);
                m.Pop();
            }
            m.Pop();
            return m.Spawn(parent,"Sky courier",paint.Surface);
        }

        public static Transform Cockpit(Transform parent, Palette paint, Finish style)
        {
            var m = new MeshDraft();
            for (int sign = -1; sign <= 1; sign+=2)
            {
                Vector3 a = V(sign*.416f,-.324f,.55f);
                m.Pipe(a,V(sign*1.26f,.50f,.644f),.023f,Bark);
                m.Pipe(a,V(sign*.464f,-.283f,.562f),.032f,Gold);
                m.Pipe(a,V(sign*.043f,-.324f,.55f),.029f,Walnut);
                m.Pipe(V(sign*.074f,-.324f,.55f),V(sign*.234f,-.324f,.55f),.033f,Cloth(style));
                m.Gem(V(sign*.308f,-.32f,.548f),V(.067f,.061f,.061f),Bark);
                m.Cone(V(sign*.295f,-.351f,.525f),V(sign*.317f,-.495f,.244f),.066f,.096f,Teal);
                m.Pipe(V(sign*.30f,-.366f,.505f),V(sign*.304f,-.374f,.485f),.071f,Gold);
            }
            m.Gem(V(0,-.324f,.55f),V(.072f,.086f,.039f),Gold,7,2,0);
            m.Glow = 1.5f;
            m.Gem(V(0,-.321f,.519f),V(.048f,.059f,.018f),Silk(style),6,2,0);
            return m.Spawn(parent,"Wing grips",paint.Surface,false,false);
        }
    }
}
