namespace ReGame
{
    internal sealed partial class Glyphs
    {
        private void RareBlade(Icon icon)
        {
            bool training = icon == Icon.TrainingBlade;
            bool sun = icon == Icon.SunBlade;
            int edge = training ? 0xffdfa0 : sun ? 0xffec97 : 0x8afff6;
            int bevel = training ? 0xba6936 : sun ? 0xe45727 : 0x258bb0;
            int trim = sun || training ? Yellow : 0xd7efe7;
            int gem = training ? 0xf5793b : sun ? 0xf42439 : 0x9b51ee;
            Line(0x793e34,9,55,43,21,9);
            Line(sun ? 0xee5240 : training ? 0x18a995 : 0x9a55dc,10,53,42,21,5);
            if (training)
            {
                Poly(edge,16,37,44,9,59,4,55,19,27,47);
                Poly(bevel,21,42,59,4,55,19,27,47);
                Line(trim,8,31,33,56,6);
            }
            else
            {
                if (sun)
                {
                    Poly(0xf79a2a,14,36,20,25,46,8,62,2,55,19,41,42,27,50);
                    Poly(Milk,16,36,20,27,46,9,62,2,31,33);
                    Poly(bevel,21,42,61,3,51,20,39,41,29,47);
                    Poly(edge,21,36,44,16,31,34,59,5,38,32,46,29,26,44);
                    Spark(Milk,52,8,7);
                }
                else
                {
                    Poly(edge,14,37,30,18,46,7,62,4,53,18,46,31,28,47);
                    Poly(bevel,22,41,61,4,53,18,46,31,28,47);
                    Poly(White,14,37,30,18,46,7,62,4,41,15);
                    Line(Cyan,25,39,49,16,3);
                }
                Poly(trim,4,19,19,29,23,38,34,40,45,58,27,52,13,38);
                Poly(trim,2,31,12,32,19,43,30,52,32,63,18,55,6,43);
                Poly(bevel,5,29,18,37,26,45,37,59,23,51,10,41);
                Jewel(edge,31,32,3,5);
                Jewel(White,38,25,2,4);
            }
            Jewel(trim,20,43,10,11);
            Jewel(gem,20,43,6,8);
            Oval(White,18,40,2);
            Oval(trim,8,55,6);
            Oval(gem,8,55,3);
        }

        private void ForgedPlate(Icon icon)
        {
            bool mail = icon == Icon.Mail;
            bool dawn = icon == Icon.Dawnplate;
            int edge = mail ? 0xdbffff : dawn ? 0xffdf75 : 0x96fff6;
            int plate = mail ? 0x97b2d1 : dawn ? 0xe79536 : 0x39c1b6;
            int shade = mail ? 0x405677 : dawn ? 0x772946 : 0x295077;
            int trim = mail ? 0xffcd64 : dawn ? 0xfff5cd : 0x80eeff;
            int gem = mail ? 0x158296 : dawn ? 0xfb3f26 : 0xa868f1;
            Poly(shade,4,33,9,12,25,6,32,12,39,6,55,12,60,33,47,29,49,55,32,62,15,55,17,29);
            Poly(plate,11,15,19,12,32,25,45,12,53,15,45,33,43,46,32,56,21,46,19,33);
            Poly(edge,11,15,19,12,32,25,45,12,53,15,32,37);
            Poly(shade,32,37,47,25,42,45,32,54);
            for (int i = -1; i <= 1; i += 2)
            {
                int x = 32+i*20;
                if (!mail)
                {
                    Poly(plate,x-i*8,27,x-i*3,9,x+i*9,1,x+i*6,21);
                    Poly(edge,x-i*4,20,x+i*9,1,x+i*7,14);
                }
                Poly(plate,x-i*10,26,x-i*9,13,x+i*2,11,x+i*12,27,x+i*3,33);
                Line(trim,x-i*8,27,x+i*10,22,3);
                Line(trim,32,39,32+i*14,27,3);
                Line(edge,32,52,32+i*10,44,3);
                if (dawn) Poly(trim,x-i*11,10,x-i*3,1,x-i*6,18);
            }
            Jewel(trim,32,33,8,12);
            Jewel(gem,32,33,5,8);
            Spark(White,30,29,4);
        }
    }
}
