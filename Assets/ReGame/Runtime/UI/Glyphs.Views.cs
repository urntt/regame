using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Glyphs
    {
        // Three 16:9 illustrations share the same hillside and mill. Drawing into a bounded texture
        // lets trees and the glow of the setting sun run off the edge without covering the label.
        private void Landscape(Icon icon)
        {
            bool night = icon == Icon.Starlight, dusk = icon == Icon.Sunset;
            int Hue(int day, int evening, int dark) => night ? dark : dusk ? evening : day;
            var zenith = C(Hue(0x318cda,0x85467b,0x141945));
            var sky = C(Hue(0x77d6ee,0xf27b5c,0x344285));
            var glow = C(Hue(0xfff8cd,0xffe188,0x7bc9c8));
            float sunX = dusk ? 28 : 20, sunY = night ? 9 : dusk ? 19 : 10;
            float size = dusk ? 8.7f : 5.46f;
            for (int i = 0; i < rows; i++)
            {
                float y = (i+.5f)/scale;
                var background = y < 13 ? Color32.Lerp(zenith,sky,y/13) : Color32.Lerp(sky,glow,(y-13)/13);
                Fill(i,0,64,background);
                float delta = (y-sunY)/(size*1.48f);
                if (Mathf.Abs(delta) > 1) continue;
                float w = Mathf.Sqrt(1-delta*delta)*size*1.48f;
                Fill(i,sunX-w,sunX+w,Color32.Lerp(background,C(0xfff7d7),night ? .11f : .28f));
            }
            if (night)
            {
                for (int i = 0; i < 34; i++)
                {
                    float x = 1+(i*47.74f)%62, y = 2+(i*35.41f)%18;
                    if (i%6 == 0) Spark(Yellow,x,y,.89f);
                    else Oval(Milk,x,y,.19f);
                }
                Line(Milk,35,3,30,6,.23f);
                Spark(Milk,30,6,.79f);
                Line(Cyan,41,2,38,4,.19f);
                Oval(0xffeca4,sunX,sunY,size);
                Oval(0x374483,sunX+2.3f,sunY-1.5f,size-.68f);
            }
            else
            {
                Oval(Milk,sunX,sunY,size);
                int vapour = dusk ? 0xffcd8e : 0xfffbe7;
                void Cloud(float x, float y, float w)
                {
                    Poly(vapour,x-w,y, x-w*.55f,y-1.6f, x+2,y-1.9f, x+w*.47f,y-1, x+w,y,
                        x+w*.12f,y+.61f, x-w*.39f,y+.38f);
                }
                Cloud(3,9,10.5f);
                Cloud(12,15,13);
                Cloud(50,6,11);
                Cloud(61,16,14);
                Cloud(26,19,6);
                for (int i = 0; i < 3; i++)
                {
                    float x = 28+i*3.6f, y = i == 1 ? 6 : 8.51f;
                    Poly(0x465071,x-1.77f,y-.59f, x-.44f,y-.42f, x,y, x+.53f,y-.37f, x+1.47f,y-.4f, x,y+.63f);
                }
            }
            int far = Hue(0x6fb6c5,0xc76b5d,0x4c6892);
            int near = Hue(0x419797,0x864359,0x303e70);
            int hill = Hue(0x408268,0x512c4a,0x1b2847);
            int wood = Hue(0x235c56,0x331e39,0x101934);
            Poly(far,-1,15, 8,21, 13,15, 17,19, 22,17, 30,23, 39,16, 47,19, 64,10, 67,37, -1,37);
            Poly(near,-1,20, 6,19, 10,23, 20,21, 27,26, 44,19, 52,23, 65,17, 66,37, -1,37);
            Poly(hill,-1,21, 7,24, 19,29, 32,25, 41,23, 56,21, 65,22, 65,37, -1,37);

            int house = Hue(0xffe6b2,0x74334e,0x1d2146);
            int roof = Hue(0xb54739,0x412240,0x111934);
            int beam = Hue(0x894839,0x412240,0x151935);
            int sails = Hue(0xffffff,0xffdc9b,0x8c9cc7);
            Poly(house,41,24,43,12,49,12,51,23);
            Poly(roof,41,13,46,7.4f,51,13);
            Poly(beam,42,17,50,17,50,18,42,18);
            Poly(night || dusk ? Yellow : roof,45,24,45,20,46,19,47,20,47,24);
            for (int i = 0; i < 4; i++)
            {
                float a = .57f+i*Mathf.PI*.5f;
                float dx = Mathf.Cos(a), dy = Mathf.Sin(a);
                Vector2 p = new Vector2(46,13), dir = new Vector2(dx,dy);
                Vector2 q = p+dir*11, r = p+dir*4.1f, n = new Vector2(-dy,dx);
                Poly(sails,r.x,r.y, q.x,q.y, q.x+n.x*1.87f,q.y+n.y*1.87f, r.x+n.x*.83f,r.y+n.y*.83f);
                Line(beam,p.x,p.y,q.x,q.y,.49f);
            }
            Oval(roof,46,13,1.64f);
            Oval(Yellow,46,13,.89f);
            void PineTree(float x, float y, float height, int color)
            {
                Line(color,x,y,x,y-.7f*height,height*.07f);
                for (int j = 0; j < 3; j++)
                {
                    float w = height*(.147f+.041f*j), top = y-height+j*height*.197f;
                    Poly(color,x,top,x+w,top+height*.441f,x-w,top+height*.441f);
                }
            }
            for (int j = 0; j < 8; j++) PineTree(j*5-3,31-Mathf.Abs(j-4),5+(j*7)%4,hill);
            Poly(wood,-1,25, 12,30, 29,33, 49,28, 65,22,65,37,-1,37);
            PineTree(2,29,17,wood);
            PineTree(9,32,11,wood);
            PineTree(58,32,17,wood);
            PineTree(64,29,21,wood);
            for (int j = 0; j < 9; j++)
                Jewel(j%3 == 0 ? Yellow : Milk,7+(j*8.5f)%49,32.9f+(j*3.54f)%2.6f,.33f,.62f);
        }
    }
}
