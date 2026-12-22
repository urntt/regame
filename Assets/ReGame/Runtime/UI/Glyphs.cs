using System;
using System.Collections.Generic;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    // Material and housing icons follow the persisted Item and Piece orders.
    internal enum Icon
    {
        Wood, Stone, Iron, Crystal, Amber, Heart, Berry, Tonic,
        Floor, Wall, Door, Roof, Stairs, Bench, Chest, Forester, Driller, Bed, Lantern, Gardener, Relay, Railing,
        Sword, Axe, Pick, Armor, TrainingBlade, WindBlade, SunBlade, Mail, Mantle, Dawnplate,
        Falcon, Turtle, Sparrow, Eclipse, Coin, Star, Life, Mana, Bolt,
        Home, Harbor, Wilds, Vault, Map, Book, Bag, Burst, Compass, Crest, Waypoint,
        Check, Chevron, Lock, Gear, Close, Play, Wings, Leaf, Cross, Save, Chime, Ray, Daylight, Sunset, Starlight,
        Lighthouse, Sunrise, Gorge, Mill, Clock, North, Leviathan, Breath, None
    }

    /// <summary>Small original illustrations drawn once into mipmapped transparent sprites.</summary>
    internal sealed partial class Glyphs : IDisposable
    {
        private readonly Dictionary<Icon, Texture2D> images = new Dictionary<Icon, Texture2D>();
        private int n, rows, scale;
        private Color32[] pixels;
        private readonly float[] cuts = new float[80];

        public Texture2D Get(Icon icon)
        {
            if (images.TryGetValue(icon, out var image)) return image;
            bool view = icon is Icon.Daylight or Icon.Sunset or Icon.Starlight or Icon.Sunrise or Icon.Gorge;
            scale = icon is Icon.Crest or Icon.Lighthouse or Icon.Leviathan ? 8 : view ? 6 : 3;
            n = scale * 64;
            rows = scale * (view ? 36 : 64);
            pixels = new Color32[n * rows];
            if (icon <= Icon.Tonic) Materials(icon);
            else if (icon <= Icon.Railing) Housing(icon);
            else if (icon <= Icon.Eclipse) Equipment(icon);
            else if (icon >= Icon.Home && icon <= Icon.Vault) Destinations(icon);
            else if (icon is Icon.Sunrise or Icon.Gorge) FlightView(icon == Icon.Gorge);
            else if (view) Landscape(icon);
            else DrawMark(icon);
            image = new Texture2D(n, rows, TextureFormat.RGBA32, true)
            {
                name = "Icon " + icon, filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp
            };
            image.SetPixels32(pixels);
            image.Apply(true, true);
            pixels = null;
            images.Add(icon, image);
            return image;
        }

        private void Fill(int row, float left, float right, Color32 c)
        {
            int a = Mathf.Clamp(Mathf.CeilToInt(left * scale - 0.5f), 0, n);
            int b = Mathf.Clamp(Mathf.CeilToInt(right * scale - 0.5f), 0, n);
            int start = (rows - 1 - row) * n;
            for (int i = a; i < b; i++) pixels[start + i] = c;
        }

        // Scanline fill, including concave silhouettes. Art coordinates use 64 units of width, top left origin.
        private void Poly(int rgb, params float[] xy)
        {
            Color32 c = C(rgb);
            for (int y = 0; y < rows; y++)
            {
                float h = (y + 0.5f) / scale;
                int count = 0;
                for (int i = 0, j = xy.Length - 2; i < xy.Length; j = i, i += 2)
                {
                    float a = xy[j + 1], b = xy[i + 1];
                    if ((a > h) == (b > h)) continue;
                    float x = xy[j] + (xy[i] - xy[j]) * (h - a) / (b - a);
                    int k = count++;
                    while (k > 0 && cuts[k - 1] > x) { cuts[k] = cuts[k - 1]; k--; }
                    cuts[k] = x;
                }
                for (int i = 0; i < count; i += 2) Fill(y, cuts[i], cuts[i + 1], c);
            }
        }

        private void Oval(int rgb, float x, float y, float rx, float ry = -1)
        {
            if (ry < 0) ry = rx;
            Color32 c = C(rgb);
            for (int i = 0; i < rows; i++)
            {
                float t = ((i + 0.5f) / scale - y) / ry;
                if (t * t >= 1) continue;
                float d = Mathf.Sqrt(1 - t * t) * rx;
                Fill(i, x - d, x + d, c);
            }
        }

        private void Circle(int rgb, float x, float y, float r, float width)
        {
            float inner = Mathf.Max(0, r - width);
            Color32 c = C(rgb);
            for (int i = 0; i < rows; i++)
            {
                float t = (i + 0.5f) / scale - y;
                if (t * t >= r * r) continue;
                float d = Mathf.Sqrt(r * r - t * t);
                float hole = Mathf.Sqrt(Mathf.Max(0, inner * inner - t * t));
                Fill(i, x - d, x - hole, c);
                Fill(i, x + hole, x + d, c);
            }
        }

        private void Line(int rgb, float x, float y, float u, float v, float width)
        {
            var normal = new Vector2(v - y, x - u).normalized * (width * 0.5f);
            float a = normal.x, b = normal.y;
            Poly(rgb, x+a,y+b, u+a,v+b, u-a,v-b, x-a,y-b);
            Oval(rgb, x, y, width * 0.5f);
            Oval(rgb, u, v, width * 0.5f);
        }

        private void Jewel(int color, float x, float y, float w, float h) =>
            Poly(color, x,y-h, x+w,y, x,y+h, x-w,y);

        private void Spark(int color, float x, float y, float r) =>
            Poly(color, x,y-r, x+r*.19f,y-r*.23f, x+r*.85f,y, x+r*.19f,y+r*.23f,
                x,y+r, x-r*.19f,y+r*.23f, x-r*.85f,y, x-r*.19f,y-r*.23f);

        private const int White = 0xffffff, Milk = 0xfff4d8, Yellow = 0xffcf69, Ochre = 0xd77c31,
            Timber = 0xb66031, Dark = 0x26324a, Cyan = 0x6cead9, AquaBlue = 0x248a97, Rose = 0xf15e50;

        private void DrawMark(Icon icon)
        {
            switch (icon)
            {
                case Icon.Leviathan:
                    for (int s = -1; s <= 1; s+=2)
                    {
                        float X(float x) => 32+s*x;
                        Poly(Ochre,X(10),25,X(26),4,X(23),22,X(30),17,X(24),37,X(13),47,32,40);
                        Poly(Yellow,X(9),21,X(27),2,X(19),26,X(9),32);
                        Poly(AquaBlue,X(9),31,X(30),23,X(25),38,X(29),44,X(13),46,X(5),40);
                        Poly(Cyan,X(20),35,X(30),30,X(22),40,X(26),49,X(12),43);
                        Poly(0x133751,32,13,X(15),20,X(21),31,X(17),46,32,57);
                        Poly(AquaBlue,32,13,X(13),20,X(9),26,32,36);
                        Poly(Yellow,X(6),31,X(21),21,X(16),29,X(8),34);
                        Poly(White,X(5),32,X(15),30,X(11),36,X(7),35);
                        Poly(Ochre,X(2),35,X(12),39,X(15),51,X(9),56,32,58);
                        Poly(Milk,X(11),50,X(19),47,X(13),58);
                    }
                    Poly(Yellow,32,31,44,45,40,53,32,49,24,53,20,45);
                    Oval(Dark,27,45,2.1f); Oval(Dark,37,45,2.1f);
                    Jewel(Rose,32,22,5,10);
                    Jewel(Yellow,32,21,2,6);
                    break;
                case Icon.Breath:
                    Poly(AquaBlue,5,44,33,19,28,28,51,13,44,27,57,26,23,58,8,55);
                    Poly(Cyan,4,53,30,25,26,36,55,13,36,43,40,41,20,55);
                    Poly(White,9,54,44,28,25,52);
                    Spark(Yellow,50,14,13);
                    Spark(White,17,20,5);
                    Spark(Yellow,49,45,7);
                    break;
                case Icon.North:
                    Poly(White,32,3,57,55,32,43,7,55);
                    Poly(0x98ebdd,32,3,57,55,32,43);
                    break;
                case Icon.Clock:
                    Oval(0x8d5334,32,34,27);
                    Oval(Yellow,32,31,27);
                    Oval(0x244f67,32,31,22);
                    for (int j = 0; j < 12; j++)
                    {
                        float angle = j*Mathf.PI/6;
                        Oval(Milk,32+18*Mathf.Cos(angle),31+18*Mathf.Sin(angle),j%3 == 0 ? 2 : 1);
                    }
                    Line(Milk,32,31,32,17,4);
                    Line(Milk,32,31,26,41,4);
                    Oval(Yellow,32,31,4);
                    break;
                case Icon.Mill:
                    Poly(0xe48c44,21,18,43,18,50,59,14,59);
                    Poly(Milk,25,17,40,17,40,59,17,59);
                    Poly(0x954435,27,44,37,44,37,59,27,59);
                    Poly(0xbf383d,14,22,32,3,50,22);
                    for (int j = 0; j < 4; j++)
                    {
                        float angle = j*Mathf.PI*.5f+.419f;
                        float dx = Mathf.Sin(angle), dy = Mathf.Cos(angle);
                        Line(0x8d4f32,32,29,32+dx*29,29+dy*29,4);
                        Line(Milk,32+dx*9,29+dy*9,32+dx*28,29+dy*28,7);
                        Line(Yellow,32+dx*24,29+dy*24,32+dx*27,29+dy*27,7);
                    }
                    Oval(0xa54425,32,29,6);
                    Oval(Yellow,32,29,4);
                    break;
                case Icon.Lighthouse:
                    Poly(Yellow,26,23,3,27,3,11,26,18);
                    Poly(Yellow,38,23,61,27,61,11,38,18);
                    Poly(Milk,25,26,39,26,44,56,20,56);
                    Poly(0xebb385,35,26,39,26,44,56,35,56);
                    Poly(Rose,24,32,40,32,41,38,23,38);
                    Poly(Rose,22,44,42,44,43,50,21,50);
                    Poly(0xa64339,35,32,40,32,41,38,35,38);
                    Poly(0xa64339,35,44,42,44,43,50,35,50);
                    Poly(AquaBlue,22,14,42,14,42,26,22,26);
                    Poly(Milk,25,15,39,15,39,25,25,25);
                    Jewel(Ochre,32,20,4,5);
                    Poly(Cyan,17,15,32,3,47,15);
                    Poly(AquaBlue,28,15,32,3,47,15);
                    Line(Yellow,19,26,45,26,3);
                    Line(AquaBlue,17,56,48,56,5);
                    Poly(Cyan,4,55,16,57,30,55,49,58,60,53,51,61,35,60,19,62,10,60);
                    break;
                case Icon.Chime:
                    Jewel(Yellow,32,10,5,8);
                    Poly(0x19797e,9,26,32,8,55,26);
                    Poly(Cyan,10,26,32,8,26,26);
                    Poly(0xef9b34,9,25,55,25,55,30,9,30);
                    Poly(Yellow,9,25,38,25,34,30,9,30);
                    for (int i = -1; i <= 1; i++)
                    {
                        float x = 32+i*13;
                        int y = i == 0 ? 50 : 43;
                        Poly(Ochre,x-3,30,x+3,30,x+3,y,x-3,y);
                        Poly(Milk,x-3,30,x,30,x,y,x-3,y);
                        Jewel(i == 0 ? Cyan : Yellow,x,y+4,5,7);
                    }
                    Spark(White,43,14,8);
                    break;
                case Icon.Ray:
                    Poly(Cyan,31,25,47,46,46,56,56,58,46,60,42,55,42,46,26,28);
                    Poly(Yellow,27,25,29,47,24,54,15,56,25,57,32,48,32,25);
                    Poly(0x14587c,2,21,20,23,32,14,44,23,62,21,46,39,32,45,17,38);
                    Poly(0x269ba9,1,16,20,21,34,14,43,22,63,15,53,29,41,34,32,41,20,34,11,28);
                    Poly(Cyan,2,16,25,23,19,30,10,25);
                    Poly(Cyan,63,15,40,23,45,29,53,26);
                    Poly(Yellow,7,18,11,19,19,32,15,31);
                    Poly(Yellow,57,17,53,18,45,31,49,30);
                    Oval(Milk,32,28,14,12);
                    Poly(0x266b9f,17,29,22,19,32,15,42,19,47,29,40,25,32,32,24,25);
                    Poly(Milk,21,25,24,29,22,14,19,10);
                    Poly(Milk,43,25,40,29,42,14,45,10);
                    Jewel(Yellow,32,21,5,7);
                    Oval(Dark,24,30,2.9f,3.4f);
                    Oval(Dark,40,30,2.9f,3.4f);
                    Oval(White,25,29,1);
                    Oval(White,41,29,1);
                    Spark(White,11,39,5);
                    Spark(Yellow,49,7,5);
                    break;
                case Icon.Coin:
                    Oval(0xb96522, 32,34,26);
                    Oval(0xffdc77, 32,30,26);
                    Oval(0xcd7027, 32,30,21);
                    Oval(0xf69f27, 32,32,20,18);
                    Poly(0xffc846, 13,27, 36,12, 50,22, 17,41);
                    Jewel(0xc37523,32,32,11,16);
                    Jewel(0xfff5b0,32,29,10,15);
                    Jewel(0xf0a231,32,29,4,7);
                    Spark(White,14,13,9);
                    break;
                case Icon.Life:
                    Oval(White,20,23,15);
                    Oval(White,44,23,15);
                    Poly(White, 7,30, 57,30, 32,58);
                    break;
                case Icon.Mana:
                    Poly(White, 32,2, 51,29, 54,40, 49,51, 39,59, 25,59, 15,51, 10,40, 13,29);
                    break;
                case Icon.Bolt:
                    Poly(White, 30,4, 51,4, 36,25, 55,25, 15,62, 25,36, 9,36);
                    break;
                case Icon.Star:
                    Spark(White,32,32,31);
                    break;
                case Icon.Crest:
                case Icon.Wings:
                    if (icon == Icon.Crest)
                    {
                        Circle(White,32,30,18.7f,.76f);
                        Circle(White,32,30,20.25f,.37f);
                        for (int i = 0; i < 12; i++)
                        {
                            float a = i * Mathf.PI / 6;
                            Jewel(White,32+Mathf.Sin(a)*19.5f,30+Mathf.Cos(a)*19.5f,.78f,1.35f);
                        }
                        Spark(White,32,6,5);
                        Spark(White,32,55,4);
                    }
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float X(float d) => 32 + d * side;
                        Poly(White, X(31),16, X(27),25, X(11),30, X(22),24);
                        Poly(White, X(26),27.5f, X(21),34, X(10),35, X(16),31);
                        Poly(White, X(19),35.7f, X(13),40.5f, X(7),38);
                        Poly(White, X(9),27, X(0),10.5f, X(4),26, X(0),30, X(7),29);
                        Poly(White, X(12),31, X(6),33, X(0),46.5f, X(0),37);
                    }
                    Jewel(White,32,32,3.6f,5.7f);
                    break;
                case Icon.Waypoint:
                    Poly(White, 32,1, 55,24, 32,61, 9,24);
                    Jewel(Dark,32,24,17,17);
                    Jewel(White,32,24,9,10);
                    break;
                case Icon.Compass:
                    Circle(White,32,32,25,3);
                    Poly(White, 47,11, 39,36, 17,53, 25,28);
                    Oval(Dark,32,32,4);
                    break;
                case Icon.Check:
                    Line(White,8,34,25,50,8);
                    Line(White,25,50,56,14,8);
                    break;
                case Icon.Chevron:
                    Poly(White,17,5, 49,32, 17,59, 29,32);
                    break;
                case Icon.Lock:
                    Circle(White,32,23,18,6);
                    Poly(White,10,24,54,24,54,58,10,58);
                    Oval(Dark,32,39,5);
                    Line(Dark,32,39,32,47,4);
                    break;
                case Icon.Gear:
                    for (int i = 0; i < 8; i++)
                    {
                        var a = Polar(i * Mathf.PI / 4, 25);
                        Line(White,32+a.x*.76f,32+a.z*.76f,32+a.x,32+a.z,10);
                    }
                    Circle(White,32,32,22,11);
                    break;
                case Icon.Close:
                    Line(White,12,12,52,52,6);
                    Line(White,12,52,52,12,6);
                    break;
                case Icon.Play:
                    Poly(White,13,6, 56,32, 13,58);
                    break;
                case Icon.Cross:
                    Line(White,8,32,56,32,8);
                    Line(White,32,8,32,56,8);
                    break;
                case Icon.Save:
                    Poly(White, 8,6, 46,6, 56,16, 56,57, 8,57);
                    Poly(Dark, 17,6, 42,6, 42,24, 17,24);
                    Oval(Dark,32,40,9);
                    break;
                case Icon.Map:
                    Poly(0xc17e3c, 4,16, 23,7, 41,14, 58,8, 61,49, 41,57, 21,51, 4,58);
                    Poly(Milk, 4,14, 22,6, 41,12, 58,6, 61,46, 41,54, 21,48, 4,55);
                    Poly(0xe1b678, 22,6, 41,12, 41,54, 21,48);
                    Poly(0x7fc4a2, 5,14, 22,8, 37,15, 21,21, 8,36);
                    Poly(0x64ae9e, 58,24, 60,45, 42,51, 43,36);
                    for (int i = 0; i < 8; i++)
                        Oval(Timber,12+i*4,40 - i*2 + 4*Mathf.Sin(i),1.6f);
                    Line(Rose,36,17,48,29,4);
                    Line(Rose,36,29,48,17,4);
                    break;
                case Icon.Bag:
                    Circle(Timber,32,15,12,5);
                    Poly(0x753c2d, 10,23, 32,9, 54,23, 58,54, 50,60, 12,60, 6,53);
                    Poly(Ochre, 11,22, 53,22, 54,52, 49,56, 14,56, 9,52);
                    Poly(Timber, 18,39, 46,39, 46,54, 18,54);
                    Poly(0x3fc7ae, 9,17, 17,10, 47,10, 55,17, 52,29, 32,37, 12,29);
                    Jewel(Yellow,32,30,8,11);
                    Jewel(Timber,32,30,4,5);
                    break;
                case Icon.Book:
                    Poly(Timber, 4,12, 60,12, 60,54, 32,60, 4,54);
                    Poly(Milk, 5,8, 23,8, 32,14, 41,8, 59,8, 59,49, 39,49, 32,55, 25,49, 5,49);
                    Poly(0xebcc9f, 32,14, 41,8, 59,8, 59,49, 39,49, 32,55);
                    Poly(Rose,39,8,48,8,48,32,44,28,39,32);
                    Spark(Ochre,18,28,13);
                    break;
                case Icon.Burst:
                    Poly(0x55e5e6, 61,6, 48,36, 29,50, 7,56, 19,47, 29,35, 12,46, 32,21, 28,35, 47,20);
                    Poly(Milk, 52,20, 41,36, 21,48, 32,44);
                    Spark(White,17,18,14);
                    Spark(Yellow,47,50,9);
                    break;
                case Icon.Leaf:
                    Poly(White, 57,5, 52,35, 43,48, 33,53, 20,51, 47,19, 12,45, 10,32, 17,20);
                    Line(White,7,57,30,34,5);
                    break;
            }
        }

        public void Dispose()
        {
            foreach (var item in images.Values) UnityEngine.Object.Destroy(item);
            images.Clear();
        }
    }
}
