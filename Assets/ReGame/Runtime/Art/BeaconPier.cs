using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static partial class BeaconArt
    {
        public const float DeckWidth = 3.66f;
        public const float HeadlandRadius = 9.19f;
        private static readonly Color32
            Basalt = C(0x455569), Blue = C(0x183f57), Azure = C(0x237c8e),
            Brick = C(0xd04e35), Limestone = C(0xdecfae), Moss = C(0x83b858);

        public static void Bridge(Transform root, Palette paint, float length)
        {
            var m = new MeshDraft(21000);
            int count = Mathf.RoundToInt(length/.391f);
            float step = length/count;
            for (int i = 0; i < count; i++)
            {
                float d = (i+.5f)*step;
                m.Block(V(0,-.102f,d),V(3.69f+Mathf.Sin(i*3)*.11f,.204f,step-.016f),
                    i%6 == 0 ? Walnut : Shade(Oak,.96f+.091f*Mathf.Sin(i*22)));
                for (int j = -1; j <= 1; j += 2)
                    m.Block(V(j*1.34f,.005f,d),V(.073f,.024f,.073f),Blue,Turn(45));
            }
            for (int j = -1; j <= 1; j += 2)
            {
                float x = j*1.64f;
                m.Block(V(x,-.233f,length/2),V(.28f,.38f,length+.2f),Bark);
                m.Block(V(x,.056f,length/2),V(.16f,.16f,length+.22f),Walnut);
                Vector3 last = default;
                for (int i = 0; i <= 48; i++)
                {
                    float k = i/48f;
                    float d = length*k;
                    Vector3 p = V(x+.12f*j,1.21f+3.38f*Mathf.Pow(k*2-1,2),d);
                    if (i > 0) m.Pipe(last,p,.064f,Brass,6);
                    last = p;
                    if (i%4 != 0) continue;
                    var beam = V(x,-.84f,d);
                    bool tall = i == 0 || i == 48;
                    Vector3 end = V(x,tall ? 4.76f : 1.13f,d);
                    float wide = tall ? .38f : .207f;
                    m.Beam(beam,end,wide,wide,Bark);
                    m.Block(end,V(wide+.035f,.12f,wide+.035f),Gold);
                    m.Pipe(beam,p,.024f,Sandstone,5);
                    if (tall)
                    {
                        m.Block(beam+Y(1),V(.46f,.71f,.46f),Blue);
                        m.Cone(end,end+Y(.65f),.33f,0,Teal,4,Mathf.PI*.25f);
                        m.Gem(end+Y(.62f),V(.097f,.162f,.097f),Gold,5,3);
                    }
                }
                m.Block(V(x,.92f,length/2),V(.16f,.14f,length),Walnut);
                m.Block(V(x,.42f,length/2),V(.07f,.067f,length),Sandstone);
                Box(root,V(x,.39f,length/2),V(.25f,1.41f,length));
            }
            for (int i = 0; i < 2; i++)
            {
                m.Block(V(0,4.27f,length*i),V(4.36f,.29f,.33f),Teal);
                Landmarks.Pennants(m,V(-1.64f,4.1f,length*i),V(1.64f,4.1f,length*i),.42f,6);
            }
            Box(root,V(0,-.18f,length/2),V(DeckWidth,.36f,length+.21f));
            m.Spawn(root,"Ironwood and rope",paint.Surface);
        }

        public static void Headland(Transform root, Palette paint)
        {
            var m = new MeshDraft(25000);
            var rng = new System.Random(97);
            m.Cone(Y(-15.19f),Y(-1.4f),.1f,9.08f,Basalt,15);
            for (int i = 0; i < 21; i++)
            {
                var p = Polar(i*2.4f,rng.Range(6.7f,7.6f));
                m.Cone(p*.78f-Y(rng.Range(5,13)),p-Y(.47f),.13f,2.29f,i%2 == 0 ? Slate : Basalt,6);
            }
            m.Cone(Y(-1.52f),Y(-.3f),9.31f,9.26f,Stone,20);
            m.Spawn(root,"Cliffs",paint.Surface);
            var flat = new MeshDraft();
            flat.Cone(Y(-.49f),Y(0),9.44f,HeadlandRadius,Leaf,24,0,Moss);
            flat.Spawn(root,"Turf",paint.Surface,true);
            m.Clear();
            m.Pipe(Y(-.161f),Y(.022f),5.73f,Limestone,24);
            m.Block(V(0,-.081f,-6.52f),V(3.26f,.184f,4.84f),Limestone);
            for (int i = 0; i < 26; i++)
            {
                float a = i*2*Mathf.PI/26;
                m.Push(Polar(a,5.78f),Turn(a*Mathf.Rad2Deg));
                m.Block(Y(-.11f),V(1.371f,.283f,.54f),Sandstone);
                m.Pop();
            }
            m.Ring(Y(.027f),Vector3.up,4.89f,.086f,Brass,32);
            m.Ring(Y(.028f),Vector3.up,4.68f,.035f,Paper,32);
            for (int i = 0; i < 170; i++)
            {
                float a = rng.Range(0,2*Mathf.PI);
                Vector3 p = Polar(a,rng.Range(6.31f,9.13f));
                if (Mathf.Abs(p.x) < 2.46f && p.z < 0 || p.x > 0 && Mathf.Abs(p.z) < 2.38f) continue;
                if (i%5 == 0)
                {
                    m.Gem(p,V(.77f,rng.Range(.35f,.66f),.72f),i%3 == 0 ? Stone : Leaf,7,3,.19f);
                    continue;
                }
                var tip = p+V(.05f,rng.Range(.17f,.42f),.03f);
                m.Pipe(p,tip,.019f,Leaf,3);
                m.Wind = .104f;
                m.Gem(tip,V(.11f,.14f,.089f),i%3 == 0 ? Cream : i%2 == 0 ? Gold : Coral,5,3);
                m.Wind = 0;
            }
            Landmarks.Fence(m,V(-8.71f,0,-1),V(-7.42f,0,-4.61f),3);
            Landmarks.Fence(m,V(-7.42f,0,-4.61f),V(-4.36f,0,-7.41f),3);
            Landmarks.Banner(m,V(4.8f,0,-3.54f),Turn(-17),Teal);
            Landmarks.Banner(m,V(-4.8f,0,-3.54f),Turn(204),Brick);
            m.Spawn(root,"Promenade",paint.Surface);
        }

        public static void Dock(Transform root, Palette paint)
        {
            var m = new MeshDraft(8400);
            for (int i = 0; i < 13; i++)
                m.Block(V(5.48f+.4f*i,-.092f,0),V(.387f,.32f,4.54f),Shade(Oak,1+.1f*Mathf.Cos(i*12)));
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector3 p = V(5.92f+i*2.18f,0,side*2.17f);
                    m.Pipe(p-Y(2.08f),p+Y(.57f),.214f,Bark,8);
                    m.Pipe(p+Y(.32f),p+Y(.49f),.236f,Sandstone,8);
                    m.Pipe(p+Y(.53f),p+Y(.59f),.235f,Gold,8);
                }
                m.Block(V(7.91f,-.3f,side*1.72f),V(5.45f,.43f,.33f),Bark);
            }
            for (int i = 0; i < 3; i++)
            {
                var p = V(6.17f+i*.99f,.52f,1.54f);
                m.Block(p,Vector3.one*.92f,i == 0 ? Brick : Pine);
                for (int j = -1; j <= 1; j += 2) m.Block(p+V(j*.3f,0,0),V(.072f,.95f,.95f),Bark);
            }
            Box(root,V(7.89f,-.092f,0),V(5.16f,.32f,4.54f));
            Box(root,V(7.16f,.53f,1.54f),V(2.96f,.9f,.94f));
            m.Spawn(root,"Courier berth",paint.Surface);
        }
    }
}
