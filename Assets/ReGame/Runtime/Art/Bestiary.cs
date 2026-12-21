using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Models face local +Z. Each moving limb is drawn about its joint.</summary>
    internal static class Bestiary
    {
        private static readonly Color32
            Night = C(0x28203e), Amethyst = C(0x7f57be), Lilac = C(0xdb9fff),
            Rune = C(0x50fbea), Basalt = C(0x495369), Obsidian = C(0x31364f);

        public static void Body(MeshDraft m, Beast kind, bool eclipse)
        {
            switch (kind)
            {
                case Beast.Moss: Mossling(m); break;
                case Beast.Wisp: Glimmer(m); break;
                case Beast.Guard: Stonewatch(m); break;
                case Beast.Warden: Warden(m,eclipse); break;
            }
        }

        private static void Mossling(MeshDraft m)
        {
            m.Gem(Y(.531f),V(.739f,.596f,.648f),C(0x36936a),9,5);
            m.Gem(V(0,.54f,.312f),V(.605f,.454f,.412f),C(0xd1e289),9,5);
            m.Gem(V(0,.571f,.415f),V(.529f,.343f,.331f),C(0x174157),10,6);
            m.Gem(V(0,.852f,-.105f),V(.716f,.417f,.675f),C(0x76bf45),11,5);
            for (int i = 0; i < 8; i++)
            {
                float a = i*.7854f;
                m.Gem(Polar(a,.528f)+Y(.838f),V(.264f,.226f,.30f),i%2 == 0 ? Mint : C(0xa6db3e),6,4);
            }
            for (int j = -1; j <= 1; j+=2)
            {
                m.Glow = 1.4f;
                m.Gem(V(j*.194f,.53f,.723f),V(.059f,.112f,.035f),C(0xffeb7a),6,4);
                m.Glow = 0;
                m.Gem(V(.36f*j,.401f,.635f),V(.073f,.043f,.032f),Coral,6,3);
                m.Cone(V(.538f*j,.896f,.026f),V(.842f*j,1.337f,.13f),.178f,.015f,Bark,6);
                m.Cone(V(.667f*j,1.091f,.072f),V(.842f*j,1.337f,.13f),.11f,.005f,Pine,6);
                m.Gem(V(.235f*j,1.393f,-.032f),V(.13f,.34f,.11f),C(0xb8ef68),6,3,.06f,Rot(0,0,-j*46));
            }
            m.Pipe(Y(1.06f),Y(1.384f),.037f,Leaf);
            m.Gem(V(-.43f,1.098f,.288f),V(.145f,.131f,.13f),Red);
            m.Gem(V(-.28f,1.127f,.384f),V(.103f,.098f,.104f),Coral);
            m.Gem(V(.33f,1.058f,.37f),V(.124f,.128f,.134f),Cream,5,3);
            m.Gem(V(0,.524f,-.683f),V(.232f,.233f,.241f),Mint);
        }

        private static void Glimmer(MeshDraft m)
        {
            m.Gem(Vector3.zero,V(.485f,.586f,.443f),Night,8,4);
            m.Gem(V(0,.011f,.139f),V(.389f,.406f,.392f),Amethyst,8,5);
            m.Gem(V(0,.015f,.255f),V(.345f,.306f,.311f),Obsidian,9,5);
            m.Cone(Y(.17f),Y(.47f),.54f,.34f,Amethyst,7);
            m.Cone(Y(.453f),Y(.735f),.344f,.019f,Lilac,7);
            m.Pipe(Y(.148f),Y(.208f),.548f,Brass,7);
            m.Cone(Y(-.325f),Y(-.522f),.38f,.289f,Gold,7);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Glow = 1.99f;
                m.Gem(V(j*.146f,-.033f,.524f),V(.044f,.103f,.042f),C(0xffbdff),5,3,.03f,Rot(0,0,-19*j));
                m.Glow = .35f;
                Landscape.Spire(m,V(j*.298f,.374f,-.05f),.627f,.124f,Amethyst,Rot(-14,0,-43*j));
            }
            m.Glow = 1;
            m.Cone(Y(-.548f),Y(-1.07f),.239f,0,Lilac,6);
            m.Gem(V(0,.301f,.488f),V(.128f,.164f,.061f),Aqua,4,2);
            m.Glow = 0;
        }

        private static void Stonewatch(MeshDraft m)
        {
            m.Gem(Y(1.34f),V(.883f,.72f,.647f),Obsidian,9,4,.09f);
            m.Cone(Y(1.38f),Y(2.48f),.757f,1.083f,Basalt,8,.39f);
            m.Cone(Y(2.263f),Y(2.618f),1.011f,.80f,Slate,8,.39f);
            m.Cone(Y(1.224f),Y(1.385f),.881f,.817f,Brass,8);
            m.Cone(Y(2.503f),Y(3.215f),.546f,.63f,Obsidian,7);
            m.Block(V(0,2.90f,.222f),V(1.04f,.72f,.892f),Basalt);
            m.Block(V(0,2.968f,.669f),V(.94f,.267f,.13f),Ink);
            m.Block(V(0,3.168f,.517f),V(1.22f,.176f,.624f),Metal);
            m.Gem(V(0,3.238f,.042f),V(.714f,.239f,.731f),Leaf,8,3);
            m.Gem(V(-.188f,3.352f,.231f),V(.492f,.166f,.429f),Mint);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Block(V(j*.578f,2.20f,.849f),V(.635f,.514f,.209f),Metal,Rot(0,0,j*27));
                m.Block(V(j*.521f,1.96f,.896f),V(.739f,.135f,.168f),Brass,Rot(0,0,j*28));
                m.Block(V(j*.423f,1.57f,.748f),V(.394f,.113f,.185f),Slate,Rot(0,0,j*20));
                m.Block(V(j*.573f,2.889f,.227f),V(.204f,.383f,.769f),Brass);
                m.Glow = 2.65f;
                m.Block(V(j*.239f,2.971f,.763f),V(.247f,.079f,.092f),Rune,Rot(0,0,14*j));
                m.Glow = .59f;
                Landscape.Spire(m,V(.429f*j,3.211f,-.13f),.69f,.156f,Teal,Rot(0,0,-20*j));
                m.Glow = 0;
            }
            m.Block(V(0,2.074f,1.00f),V(.737f,.737f,.197f),Brass,Rot(0,0,45));
            m.Block(V(0,2.074f,1.112f),V(.604f,.604f,.114f),Ink,Rot(0,0,45));
            m.Glow = 1.66f;
            m.Gem(V(0,2.075f,1.207f),V(.336f,.437f,.225f),Rune,4,2,0);
            m.Glow = 0;
        }

        private static readonly Color32 Garnet = C(0xad2347), Fire = C(0xff7531);

        private static void Warden(MeshDraft m, bool eclipse)
        {
            Color32 jewels = eclipse ? Fire : Lilac;
            // Robe assembled from individually trimmed folds, with a split mantle and an open crown.
            m.Cone(Y(.476f),Y(2.037f),1.114f,.497f,Night,12);
            for (int i = 0; i < 12; i++)
            {
                Color32 cloth = i%2 == 0 ? C(0x514095) : C(0x393476);
                if (eclipse) cloth = i%2 == 0 ? Garnet : C(0x530e35);
                m.Push(Vector3.zero,Turn(i*30));
                var low = .308f+.184f*Mathf.Cos(i*3.1416f);
                m.Tri(V(-.295f,.57f,1.103f),V(0,low,1.196f),V(.295f,.57f,1.103f),Gold);
                m.Quad(V(-.298f,.566f,1.107f),V(.298f,.566f,1.107f),V(.16f,1.95f,.584f),V(-.16f,1.95f,.584f),cloth);
                m.Beam(V(.29f,.559f,1.114f),V(.159f,1.94f,.589f),.037f,.038f,Brass);
                m.Block(V(0,.735f,1.056f),V(.177f,.177f,.064f),i%2 == 0 ? jewels : Gold,Rot(-21,0,45));
                m.Pop();
            }
            m.Cone(Y(1.72f),Y(2.831f),.563f,.93f,eclipse ? Garnet : Amethyst,9);
            m.Pipe(Y(1.703f),Y(1.866f),.673f,Brass,9);
            m.Cone(Y(2.331f),Y(2.922f),.837f,1.04f,Obsidian,8);
            m.Gem(Y(3.156f),V(.665f,.848f,.681f),Night,8,5);
            m.Gem(V(0,3.209f,.384f),V(.548f,.627f,.419f),C(0x142541),9,5);
            for (int j = -1; j <= 1; j+=2)
            {
                Vector3 side = V(j*.656f,2.578f,.74f);
                m.Block(side,V(.849f,.368f,.187f),Cream,Rot(-1,0,j*32));
                m.Block(side-Y(.185f),V(.865f,.118f,.224f),Gold,Rot(0,0,j*32));
                m.Cone(V(j*.929f,2.683f,0),V(j*1.73f,3.414f,-.383f),.346f,.024f,Gold,6);
                m.Gem(V(j*.929f,2.617f,0),V(.514f,.437f,.556f),Metal,7,4);
                m.Glow = 2.46f;
                m.Block(V(j*.227f,3.204f,.773f),V(.236f,.076f,.096f),eclipse ? Fire : Aqua,Rot(0,0,j*16));
                m.Glow = 0;
                m.Beam(V(j*.523f,3.486f,.542f),V(j*.38f,2.776f,.655f),.178f,.169f,Brass);
            }
            m.Cone(Y(3.53f),Y(3.689f),.741f,.809f,Gold,10);
            for (int i = 0; i < 9; i++)
            {
                m.Push(Vector3.zero,Turn(i*40));
                float h = i == 0 ? .839f : .495f + Mathf.Cos(i*2.81f)*.213f;
                m.Cone(V(0,3.687f,.672f),V(0,3.75f+h,.833f),.183f,0,Gold,5);
                m.Glow = .98f;
                m.Gem(V(0,3.686f,.796f),V(.104f,.182f,.088f),jewels,5,2);
                m.Glow = 0;
                m.Pop();
            }
            m.Block(V(0,2.35f,.965f),V(.836f,.836f,.206f),Gold,Rot(0,0,45));
            m.Block(V(0,2.35f,1.09f),V(.65f,.65f,.134f),Night,Rot(0,0,45));
            m.Glow = 1.9f;
            m.Gem(V(0,2.35f,1.21f),V(.378f,.528f,.213f),jewels,5,2);
            m.Glow = 0;
        }

        public static void Arm(MeshDraft m, Beast kind, int side, bool eclipse)
        {
            if (kind == Beast.Moss)
            {
                m.Gem(V(0,0,.287f),V(.185f,.166f,.241f),Bark,6,4);
                m.Gem(V(0,0,-.292f),V(.185f,.166f,.241f),Bark,6,4);
            }
            else if (kind == Beast.Wisp)
            {
                m.Glow = .52f;
                for (int i = 0; i < 3; i++)
                {
                    Vector3 start = V(.042f*side,-i*.123f,0);
                    Vector3 end = V((.794f-i*.148f)*side,.446f-i*.355f,-.34f);
                    m.Cone(start,end,.174f-i*.026f,.016f,i == 0 ? Lilac : C(0x875edd),5);
                }
                m.Glow = 0;
            }
            else if (kind == Beast.Guard)
            {
                m.Gem(Vector3.zero,V(.62f,.587f,.67f),Slate,8,4);
                m.Gem(Y(.335f),V(.585f,.376f,.542f),Metal,6,3);
                m.Gem(V(0,.52f,0),V(.532f,.207f,.521f),Leaf,6,3);
                m.Cone(V(0,-.19f,0),V(side*.14f,-.78f,.094f),.26f,.327f,Obsidian,7);
                m.Push(V(.134f*side,-.717f,.106f),Rot(-20,0,0));
                m.Cone(Vector3.zero,Y(-.601f),.513f,.586f,Basalt,7);
                m.Pipe(Y(-.477f),Y(-.606f),.635f,Gold,8);
                m.Gem(Y(-.886f),V(.636f,.572f,.64f),Obsidian,8,4);
                for (int k = -1; k <= 1; k++)
                    m.Block(V(k*.32f,-.944f,.395f),V(.29f,.513f,.298f),Slate);
                m.Glow = 1.16f;
                m.Pipe(Y(-.327f),Y(-.382f),.597f,Rune,8);
                m.Glow = 0;
                m.Pop();
            }
            else
            {
                m.Pipe(Vector3.zero,V(.198f*side,-.584f,.143f),.153f,Brass);
                m.Cone(V(.171f*side,-.438f,.068f),V(.234f*side,-.986f,.596f),.317f,.428f,eclipse ? Garnet : Amethyst,7);
                m.Pipe(V(.226f*side,-.915f,.534f),V(.234f*side,-.995f,.612f),.434f,Gold,7);
                m.Gem(V(.234f*side,-1.066f,.74f),V(.293f,.283f,.267f),Steel);
                if (side == 1)
                {
                    var h = V(side*.268f,-1.071f,.786f);
                    m.Pipe(h-Y(1.445f),h+Y(2.07f),.079f,Brass);
                    m.Glow = .65f;
                    m.Ring(h+Y(2.528f),Vector3.back,.611f,.092f,Gold,9);
                    m.Gem(h+Y(2.528f),V(.29f,.441f,.278f),eclipse ? Fire : Aqua,5,2);
                    m.Glow = 0;
                }
            }
        }

        public static void Boot(MeshDraft m)
        {
            m.Pipe(Vector3.zero,Y(-.66f),.317f,Basalt,7);
            m.Pipe(Y(-.41f),Y(-.55f),.371f,Brass,7);
            m.Block(V(0,-.784f,.136f),V(.863f,.575f,1.064f),Obsidian);
            m.Block(V(0,-.66f,.331f),V(.888f,.314f,.701f),Slate);
            m.Block(V(0,-.56f,.669f),V(.199f,.199f,.063f),Gold,Rot(0,0,45));
        }

        public static void Wing(MeshDraft m, int side, bool eclipse)
        {
            for (int i = 0; i < 5; i++)
            {
                var from = V((.15f+i*.072f)*side,-i*.224f,-.104f);
                var tip = V((2.68f-i*.277f)*side,2.411f-i*1.012f,-.942f);
                var axis = tip-from;
                var mid = from+axis*.55f;
                m.Cone(from,mid,.092f,.345f,eclipse ? Garnet : Amethyst,5);
                m.Glow = .44f;
                Color32 color = eclipse ? (i%2 == 0 ? Fire : C(0xe03c56)) :
                    (i%2 == 0 ? Lilac : C(0x8774ff));
                m.Cone(mid,tip,.347f,.016f,color,5);
                m.Glow = 0;
                m.Beam(mid+V(0,.156f,.247f),tip,.082f,.131f,Gold);
            }
        }

        public static void Halo(MeshDraft m, bool eclipse)
        {
            m.Glow = .60f;
            m.Ring(Vector3.zero,Vector3.forward,1.869f,.058f,Gold,64);
            m.Ring(Vector3.zero,Vector3.forward,1.721f,.029f,Gold,64);
            for (int i = 0; i < 12; i++)
            {
                m.Push(Vector3.zero,Rot(0,0,i*30));
                m.Gem(Y(1.858f),V(.134f,i%3 == 0 ? .454f : .223f,.073f),i%3 == 0 && !eclipse ? Aqua : Gold,4,2);
                if (eclipse)
                {
                    m.Cone(Y(2.05f),Y(i%2 == 0 ? 2.75f : 2.35f),.141f,.005f,Fire,5);
                    m.Ring(Y(2.24f),Vector3.forward,.167f,.037f,Gold,12);
                }
                m.Pop();
            }
            m.Glow = 0;
        }
    }
}
