namespace ReGame
{
    internal sealed partial class Glyphs
    {
        private void Materials(Icon icon)
        {
            switch (icon)
            {
                case Icon.Wood:
                    void Log(int x, int y)
                    {
                        Poly(0x884134, x-8,y-7, x+17,y-22, x+29,y-17, x+29,y-5, x+4,y+10);
                        Oval(Timber,x+23,y-13,10,10);
                        Poly(0xc97334,x-5,y-10, x+19,y-22, x+30,y-21, x+6,y-5);
                        Line(0xef9149,x+6,y-6,x+27,y-17,2);
                        Oval(0x783a2c,x,y,11,12);
                        Oval(0xffcb7a,x,y,9,10);
                        Oval(0xb96b37,x,y,6,7);
                        Oval(0xffb863,x,y,4,5);
                        Line(Timber,x,y-1,x+1,y+1,2);
                    }
                    Log(12,42);
                    Log(30,49);
                    Log(23,27);
                    break;
                case Icon.Stone:
                    Poly(0x5f708e, 5,27, 18,10, 43,8, 58,27, 54,45, 33,52, 7,45);
                    Poly(0xc6d7df,5,27,18,10,43,8,47,15,27,30);
                    Poly(0x98acbe,27,30,47,15,58,27,54,35,31,46);
                    Poly(0x8292a4,5,27,27,30,31,46,7,45);
                    Poly(0x555f80,29,47,42,34,57,36,62,51,53,57,32,57);
                    Poly(0xd2e4de,29,47,42,34,57,36,45,47);
                    Poly(0x8fa5bc,45,47,57,36,62,51,53,57);
                    break;
                case Icon.Iron:
                    void Ingot(int x, int y)
                    {
                        Poly(0x923f2b,x,y+9,x+5,y-3,x+29,y-15,x+42,y-8,x+45,y+4,x+17,y+17);
                        Poly(0xff9e56,x+17,y+3,x+42,y-8,x+45,y+4,x+17,y+17);
                        Poly(0xffdaa1,x+5,y-3,x+29,y-15,x+42,y-8,x+17,y+4);
                        Poly(0xe2763c,x+2,y+8,x+5,y-3,x+17,y+4,x+17,y+15);
                        Line(Milk,x+13,y+1,x+33,y-10,2);
                    }
                    Ingot(4,31);
                    Ingot(16,42);
                    Ingot(9,20);
                    break;
                case Icon.Crystal:
                case Icon.Amber:
                    bool violet = icon == Icon.Crystal;
                    int baseColor = violet ? 0x7255cd : 0xc34f22;
                    int light = violet ? 0xbc8bff : 0xff932c;
                    int face = violet ? 0x8d73fc : 0xee6325;
                    Poly(baseColor,5,24,11,14,29,24,42,20,57,15,61,32,42,55,24,58,10,45);
                    Poly(light,5,24,11,14,27,32,21,49);
                    Poly(face,44,31,57,15,61,32,47,44);
                    Poly(baseColor,17,23,34,3,49,26,39,57,26,61);
                    Poly(violet ? 0x80eaff : 0xffdd72,17,23,34,3,31,27);
                    Poly(violet ? 0xd6b7ff : 0xffbe45,31,27,34,3,49,26);
                    Poly(light,17,23,31,27,26,61);
                    Poly(face,31,27,49,26,26,61);
                    Spark(White,40,19,10);
                    break;
                case Icon.Heart:
                    Jewel(0xb17af9,32,32,24,31);
                    Jewel(0x453877,32,32,20,25);
                    Jewel(0x78e6e5,32,32,14,19);
                    Jewel(White,32,32,7,12);
                    Poly(Yellow, 2,11, 21,24, 19,35, 9,27);
                    Poly(Yellow, 62,11, 43,24, 45,35, 55,27);
                    Spark(Milk,51,10,7);
                    break;
                case Icon.Berry:
                    Line(0x745838,38,10,21,42,4);
                    Line(0x745838,34,16,47,37,4);
                    Poly(0x41b461,31,17, 42,5,60,4,56,16,45,20);
                    Poly(0x99df63,30,14,18,5,4,5,11,18,21,22);
                    Poly(0x3b9652,4,5,27,20,13,18);
                    void Fruit(int x, int y)
                    {
                        Oval(0x8f3042,x,y,14,15);
                        Oval(0xe23c43,x,y-3,13,12);
                        Oval(0xff6b50,x-3,y-6,9,8);
                        Oval(Milk,x-6,y-8,3);
                    }
                    Fruit(18,35);
                    Fruit(46,35);
                    Fruit(32,46);
                    break;
                case Icon.Tonic:
                    Oval(0xb5e8ea,32,39,21);
                    Poly(0xcbfcff,22,10,42,10,42,28,22,28);
                    Oval(0xffefb7,32,39,18);
                    Oval(0xc22c53,32,40,17,16);
                    Oval(0xff594c,32,38,16,12);
                    Oval(0xff9d72,32,32,14,6);
                    Poly(0xc77930,24,4,40,4,40,14,24,14);
                    Line(0xffcc6d,20,15,44,15,6);
                    Line(Milk,27,41,37,41,4);
                    Line(Milk,32,36,32,46,4);
                    Spark(White,16,29,9);
                    break;
            }
        }

        private void Equipment(Icon icon)
        {
            if (icon is Icon.TrainingBlade or Icon.WindBlade or Icon.SunBlade)
            {
                RareBlade(icon);
                return;
            }
            if (icon is Icon.Mail or Icon.Mantle or Icon.Dawnplate)
            {
                ForgedPlate(icon);
                return;
            }
            if (icon == Icon.Armor)
            {
                Poly(0x507a9c, 5,32,9,12,24,6,32,12,40,6,55,12,59,32,47,29,49,54,32,61,15,54,17,29);
                Poly(0x86c7d0, 6,26,10,12,24,6,32,18,40,6,54,12,58,26,48,23,32,34,16,23);
                Poly(0x2aa29f, 17,14,32,21,47,14,44,47,32,56,20,47);
                Poly(0x22748b,32,21,47,14,44,47,32,56);
                Line(Yellow,16,23,32,35,4);
                Line(Yellow,48,23,32,35,4);
                Jewel(Yellow,32,31,7,11);
                Jewel(0xfff6b8,32,31,4,7);
                return;
            }
            if (icon == Icon.Eclipse)
            {
                Spark(0xd94327,32,32,31);
                Oval(0xff8635,32,32,23);
                Circle(Yellow,32,32,22,4);
                Oval(0x3c193a,29,29,17);
                Circle(0x952447,29,29,15,2);
                Spark(Milk,46,18,10);
                Jewel(Yellow,32,51,6,12);
                Jewel(0xea3825,32,51,3,7);
                return;
            }
            if (icon > Icon.Armor)
            {
                int color = icon == Icon.Falcon ? 0xf67347 : icon == Icon.Turtle ? Cyan : 0xdea7fc;
                Circle(Yellow,32,32,24,3);
                Jewel(color,32,32,19,30);
                Jewel(Dark,32,32,15,21);
                if (icon == Icon.Turtle)
                    Poly(color, 21,24,32,20,43,24,41,38,32,46,23,38);
                else if (icon == Icon.Falcon)
                    Poly(color, 16,25,32,32,48,25,44,34,32,40,20,34);
                else Spark(color,32,32,15);
                Spark(Milk,51,16,7);
                return;
            }
            Line(0x71392f,9,55,46,18,9);
            Line(0xe79451,9,53,45,17,5);
            Line(0xffd478,9,52,43,18,2);
            if (icon == Icon.Sword)
            {
                Poly(0xb2d7e7, 17,36, 46,7, 61,3, 57,18, 28,47);
                Poly(0x6898bc, 22,41, 61,3, 57,18, 28,47);
                Poly(White, 17,36,46,7,61,3,23,39);
                Line(Ochre,7,32,33,57,7);
                Line(Yellow,7,30,34,56,5);
                Jewel(0x078b93,20,43,7,8);
                Oval(Yellow,9,55,6);
                Oval(Cyan,9,54,3);
                return;
            }
            if (icon == Icon.Axe)
            {
                Poly(0x678fa6, 18,5,41,10,50,23,60,28,51,41,38,46,34,33, 17,17);
                Poly(0xe0f8ff, 45,21,60,28,52,40,38,46,34,33);
                Poly(0x91c9d2, 26,10,40,11,53,30,38,40,32,30,19,17);
            }
            else
            {
                Poly(0x84aec5, 5,10, 24,7,40,12,52,23,58,41,55,59,47,37,36,24,23,16);
                Poly(Milk, 5,10, 24,7,40,12,52,23,58,41,55,59,50,31,35,17);
            }
            Line(Timber,35,22,49,8,8);
            Line(Yellow,30,17,42,29,5);
            Oval(Yellow,40,17,6);
            Oval(AquaBlue,40,17,3);
        }

        private void Housing(Icon item)
        {
            switch (item)
            {
                case Icon.Bed:
                    Line(Timber,9,13,9,53,7);
                    Line(Timber,56,29,56,53,7);
                    Line(Ochre,8,44,57,44,7);
                    Oval(Yellow,9,12,5);
                    Oval(Yellow,56,29,4);
                    Oval(Milk,21,29,10,6);
                    Poly(Milk,12,32,53,32,53,40,12,40);
                    Poly(AquaBlue,28,26,48,26,53,30,53,42,28,42);
                    Line(Cyan,27,28,49,28,5);
                    Jewel(Yellow,40,36,4,5);
                    return;
                case Icon.Lantern:
                    Line(Ochre,32,9,32,56,6);
                    Oval(Yellow,32,9,5);
                    Poly(0xf5ab42,13,22,51,22,47,43,32,49,17,43);
                    Poly(Rose,6,23,24,10,40,10,58,23);
                    Line(Yellow,10,24,54,24,4);
                    Line(Timber,18,25,22,44,3);
                    Line(Timber,46,25,42,44,3);
                    Jewel(Milk,32,34,7,10);
                    Line(Ochre,19,45,45,45,4);
                    Line(Timber,20,58,44,58,7);
                    return;
                case Icon.Gardener:
                    Oval(Cyan,12,16,10,7);
                    Oval(Cyan,52,16,10,7);
                    Oval(Yellow,32,22,17,15);
                    Line(Dark,23,21,41,21,14);
                    Oval(Milk,25,21,3);
                    Oval(Milk,39,21,3);
                    Poly(Timber,9,42,55,42,48,59,16,59);
                    Line(Yellow,9,43,55,43,5);
                    Poly(0x85c44b,8,28,28,34,32,43,16,40);
                    Poly(0xa8df5d,54,28,38,34,32,43,48,40);
                    Oval(Rose,28,41,7);
                    Oval(0xff7959,38,39,6);
                    Oval(Milk,26,39,2);
                    Oval(Milk,37,36,2);
                    return;
                case Icon.Relay:
                    Poly(AquaBlue,16,39,48,39,41,52,48,57,16,57,23,52);
                    Line(Yellow,13,39,51,39,4);
                    Line(Ochre,14,57,50,57,5);
                    Jewel(Cyan,32,49,4,6);
                    Jewel(Yellow,32,20,14,17);
                    Jewel(Rose,32,20,8,12);
                    Line(Yellow,12,29,52,11,3);
                    Oval(Cyan,12,29,4);
                    Oval(Milk,52,11,4);
                    return;
                case Icon.Railing:
                    Line(Timber,8,43,56,43,5);
                    Line(Ochre,8,20,56,20,6);
                    for (int i = 0; i <= 4; i++)
                    {
                        int x = 8+i*12;
                        bool end = i == 0 || i == 4;
                        Line(end ? Timber : Ochre,x,end ? 13 : 20,x,end ? 54 : 43,end ? 7 : 4);
                        Jewel(end ? Yellow : Cyan,x,end ? 12 : 32,5,6);
                    }
                    return;
            }
            if (item == Icon.Forester || item == Icon.Driller)
            {
                int color = item == Icon.Forester ? Cyan : 0xffb75c;
                Line(Timber,32,12,32,25,4);
                Line(color,10,9,54,9,7);
                Oval(Yellow,32,9,5);
                Poly(0xc67732, 8,28,20,18,44,18,56,28,56,47,42,56,22,56,8,47);
                Poly(Yellow, 8,28,20,18,44,18,56,28,56,43,8,43);
                Line(Dark,21,36,43,36,17);
                Oval(color,22,36,4);
                Oval(color,42,36,4);
                Line(Dark,21,54,17,59,6);
                Line(Dark,43,54,47,59,6);
                return;
            }
            if (item == Icon.Floor || item == Icon.Stairs || item == Icon.Bench)
            {
                if (item == Icon.Bench)
                {
                    Line(Timber,10,29,10,51,8);
                    Line(Timber,31,37,31,58,8);
                    Line(Timber,54,28,54,47,8);
                }
                for (int j = item == Icon.Stairs ? 2 : 0; j >= 0; j--)
                {
                    int h = (item == Icon.Bench ? -8 : 0) + (item == Icon.Stairs ? j * 13 - 12 : 0);
                    int d = (item == Icon.Stairs ? j * 6 + 3 : 12);
                    Poly(0x8f4930,4,30+h,60,30+h,60,39+h,31,39+d+h,4,39+h);
                    Poly(0xf0b564,4,30+h,33,16+h,60,30+h,31,30+d+h);
                    if (item != Icon.Stairs)
                    {
                        Line(0xc7793f,14,34+h,43,21+h,2);
                        Line(0xc7793f,23,38+h,51,26+h,2);
                    }
                }
                if (item == Icon.Bench)
                {
                    Line(0x6b4a42,22,30,40,12,5);
                    Line(0x8fb3cb,31,5,48,21,9);
                }
                return;
            }
            if (item == Icon.Chest)
            {
                Poly(0xa45132, 5,21,14,10,50,10,59,21,59,53,5,53);
                Poly(0xe08643, 5,20,14,10,50,10,59,20,59,30,5,30);
                Line(Timber,5,32,59,32,5);
                Line(Yellow,5,30,59,30,3);
                Line(Yellow,14,14,14,52,5);
                Line(Yellow,50,14,50,52,5);
                Jewel(Yellow,32,32,9,11);
                Oval(Dark,32,31,3);
                return;
            }
            if (item == Icon.Roof)
            {
                Poly(0xad432d,3,49,21,16,44,9,61,41,39,54);
                Poly(0xff8c4e,3,49,21,16,44,9,25,43);
                Line(Yellow,21,15,40,52,6);
                Line(Yellow,21,15,4,48,6);
                return;
            }
            Poly(0xe8b06e,8,9,56,9,56,56,8,56);
            for (int x = 13; x <= 53; x += 10) Line(0xbd6738,x,9,x,56,3);
            Line(Timber,8,10,56,10,7);
            Line(Timber,8,55,56,55,7);
            if (item == Icon.Wall)
            {
                Line(Timber,9,54,54,10,6);
                Line(Timber,9,10,9,55,5);
                Line(Timber,55,10,55,55,5);
            }
            else
            {
                Poly(AquaBlue,16,56,16,19,24,14,40,14,48,19,48,56);
                Jewel(Yellow,32,28,8,10);
                Oval(Yellow,41,40,4);
            }
        }

        private void Destinations(Icon item)
        {
            if (item == Icon.Home)
            {
                Poly(Milk,12,27,32,10,52,27,52,55,12,55);
                Poly(Timber,25,35,38,35,38,55,25,55);
                Poly(Rose,2,31,32,4,62,31,53,34,32,16,11,34);
                Line(0x78c262,6,56,59,56,6);
            }
            else if (item == Icon.Harbor)
            {
                Line(Ochre,30,7,30,45,4);
                Poly(Milk,33,5,56,37,33,40);
                Poly(Yellow,25,17,25,40,6,38);
                Poly(Timber,4,42,60,42,48,54,17,54);
                Line(Cyan,11,57,54,57,4);
            }
            else if (item == Icon.Wilds)
            {
                Poly(0x7497b4, 2,53,24,9,43,53);
                Poly(0xbbeae8, 13,31,24,9,33,29,27,26,24,31,21,27);
                Poly(0x229373,19,56,43,14,63,56);
                Poly(0x6fd785,24,40,43,9,59,40);
                Line(Timber,42,56,42,60,6);
            }
            else
            {
                Poly(0xa290f4,5,57,5,24,12,13,19,24,19,37,26,37,26,13,32,3,38,13,38,37,45,37,45,24,52,13,59,24,59,57);
                Jewel(Cyan,32,30,7,11);
                Oval(Dark,32,51,7,11);
            }
        }
    }
}
