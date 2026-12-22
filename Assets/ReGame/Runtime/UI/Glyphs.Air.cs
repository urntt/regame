using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Glyphs
    {
        private void FlightView(bool gorge)
        {
            var zenith = C(gorge ? 0x583986 : 0x287bd8);
            var peach = C(gorge ? 0xff8661 : 0x6cdffa);
            for (int i = 0; i < rows; i++)
            {
                float t = (i+.5f)/rows;
                Fill(i,0,64,t < .51f ? Color32.Lerp(zenith,peach,t/.51f) :
                    Color32.Lerp(peach,C(gorge ? 0xffe783 : 0xf9ffff),(t-.51f)/.49f));
            }
            float sun = gorge ? 23 : 42;
            Oval(Milk,sun,12.4f,gorge ? 6.61f : 4.14f);
            int glow = gorge ? 0xffc17d : 0xdef6fd;
            for (int i = 0; i < 20; i++)
                Oval(glow,(i*19.27f)%66,24.6f+Mathf.Sin(i*1.64f)*5.67f,6+i%3,1.48f+i%4);
            if (gorge)
            {
                Poly(0xc15357,0,16,7,13,12,19,13,31,4,36,0,36);
                Poly(0x994652,32,24,34,16,38,14,44,17,45,25,42,36,32,36);
                Poly(0x662e55,46,36,43,6,50,3,53,11,54,0,64,0,64,36);
                Poly(0xb74842,41,9,50,6,52,24,63,20,64,36,44,36);
                Poly(0xe27045,40,8,50,6,50,9,41,12);
                Poly(0x2bb1cb,42,8,46,7,50,36,44,36);
                Poly(0x87f8ec,43,8,44,7,46,36,45,36);
                Poly(0x76324d,0,6,6,4,10,3,15,35,13,36,0,36);
                Poly(0xa74346,0,4,11,3,11,7,0,9);
                Poly(0x401d4a,52,36,54,20,64,16,64,36);
                Poly(0xef8c45,53,18,64,15,64,17,53,21);
            }
            else
            {
                void Isle(float x, float y, float s)
                {
                    Poly(0x415485,x-9*s,y,x+8*s,y,x+6*s,y+6*s,x+1*s,y+12*s,x-6*s,y+5*s);
                    Poly(0x6f7daa,x-9*s,y,x-4*s,y+2*s,x-3*s,y+7*s,x-6*s,y+5*s);
                    Oval(0x1f987c,x,y,9.5f*s,2.89f*s);
                    Oval(0xb2dc5a,x,y-.83f*s,9.1f*s,1.96f*s);
                    for (int i = -1; i <= 1; i++)
                    {
                        float cx = x+i*3.48f*s, height = y-(i == 0 ? 10.6f : 7.4f)*s;
                        Line(Milk,cx,y-.5f*s,cx,height,2.9f*s);
                        Line(0xab674b,cx,height+1.17f*s,cx,height+2.69f*s,.693f*s);
                        Poly(0xf46136,cx-2.56f*s,height,cx,height-5.9f*s,cx+2.57f*s,height);
                    }
                }
                Isle(9,20,1.12f);
                Isle(47,26,.57f);
                Isle(63,27,1.32f);
                Poly(0x39ccd6,11,19,14,19,16,36,12,36);
                Poly(White,12,19,13,19,14,36,13,36);
            }
            for (int i = 0; i < 44; i++)
            {
                float a = i*Mathf.PI/22, b = (i+1)*Mathf.PI/22;
                Line(0xfff19c,29+7.21f*Mathf.Cos(a),15+7.21f*Mathf.Sin(a),
                    29+7.21f*Mathf.Cos(b),15+7.21f*Mathf.Sin(b),1.19f);
            }
            Spark(White,35.74f,12.81f,2.241f);
            Spark(White,22.27f,17.42f,1.46f);
            Poly(0x203754,33,22,22,22,18,29,31,27,32,32,35,33,36,29,47,33,44,25);
            Poly(0xff9a33,33,20,23,21,18,28,32,26,46,31,44,24);
            Poly(0xea422b,33,20,24,25,20,26,24,21);
            Poly(0xf45736,33,20,39,24,45,29,42,24);
            Poly(Milk,33,20,30,26,35,27);
            Line(Milk,21,28,15,31,.62f);
            Line(Milk,19,31,11,35,.41f);
            Line(Milk,46,31,43,35,.62f);
        }
    }
}
