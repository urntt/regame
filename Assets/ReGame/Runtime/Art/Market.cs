using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class Market
    {
        private static readonly Color32 Canvas = C(0xffefc8);
        private static readonly Color32 Rose = C(0xd12b49);

        public static void Crate(MeshDraft m, Vector3 point, float size = 1, float yaw = 0)
        {
            m.Push(point,Turn(yaw),size);
            m.Block(Y(.45f),V(.97f,.87f,.97f),Walnut);
            for (int i = -1; i <= 1; i += 2)
            {
                m.Push(Vector3.zero,Turn(i*90));
                for (int k = -1; k <= 1; k += 2)
                {
                    m.Block(V(k*.444f,.456f,.48f),V(.109f,.912f,.095f),Oak);
                    m.Block(V(0,.45f+k*.399f,.48f),V(.89f,.113f,.108f),Pine);
                    m.Block(V(.49f,.45f+k*.4f,0),V(.087f,.116f,.94f),Pine);
                }
                m.Beam(V(-.385f,.11f,.506f),V(.385f,.79f,.506f),.073f,.13f,Oak);
                m.Beam(V(.504f,.11f,-.378f),V(.504f,.79f,.378f),.068f,.127f,Oak);
                m.Pop();
            }
            m.Block(Y(.897f),V(.968f,.04f,.968f),Oak);
            m.Pop();
        }

        public static void Barrel(MeshDraft m, Vector3 point, float size = 1)
        {
            m.Push(point,default,size);
            m.Cone(Y(.03f),Y(.52f),.37f,.45f,Oak,12);
            m.Cone(Y(.52f),Y(1.04f),.45f,.37f,Oak,12);
            for (int i = 0; i < 4; i++)
            {
                float y = .086f+i*.29f;
                m.Pipe(Y(y-.052f),Y(y+.052f),i == 0 || i == 3 ? .41f : .46f,Iron,12);
            }
            m.Pipe(Y(1.04f),Y(1.066f),.328f,Pine,12);
            m.Pop();
        }

        public static void Flowers(MeshDraft m, Vector3 point, float scale = 1)
        {
            m.Push(point,default,scale);
            m.Cone(Y(.01f),Y(.55f),.263f,.391f,C(0xb94933),9);
            m.Pipe(Y(.47f),Y(.58f),.422f,Coral,9);
            m.Pipe(Y(.58f),Y(.59f),.333f,Bark,9);
            for (int j = 0; j < 8; j++)
            {
                var p = Polar(j*2.4f,.329f);
                m.Cone(p*.37f+Y(.57f),p*1.6f+Y(.81f+j%3*.12f),.128f,0,j%2 == 0 ? Mint : Leaf,5);
                var head = p*.83f+Y(.87f+(j%4)*.08f);
                m.Pipe(p*.43f+Y(.54f),head,.023f,Leaf,4);
                m.Gem(head,V(.166f,.139f,.164f),j%3 == 1 ? C(0xff668d) : j%2 == 0 ? Gold : Cream,6,3);
                m.Gem(head+Y(.088f),Vector3.one*.063f,Gold,5,3);
            }
            m.Pop();
        }

        public static void Stall(Transform root, Palette palette, Color32 cloth, bool produce)
        {
            var m = new MeshDraft(21000);
            m.Block(Y(.42f),V(4.5f,.8f,1.92f),Bark);
            m.Block(Y(.83f),V(4.66f,.14f,2.09f),Pine);
            Box(root,Y(.55f),V(4.53f,1.1f,2.04f));
            for (int k = -5; k <= 5; k++)
            {
                m.Block(V(k*.394f,.42f,.977f),V(.377f,.73f,.08f),Oak);
                m.Block(V(k*.399f,.42f,-.96f),V(.38f,.72f,.08f),Walnut);
            }
            m.Block(V(0,.14f,1.02f),V(4.49f,.13f,.1f),Walnut);
            m.Block(V(0,.73f,1.03f),V(4.49f,.171f,.092f),Brass);
            for (int side = -1; side <= 1; side+=2)
            {
                for (int j = -1; j <= 1; j+=2)
                {
                    Vector3 pole = V(side*2.11f,0,j*.87f);
                    m.Pipe(pole,pole+Y(2.96f),.089f,Walnut,7);
                    m.Pipe(pole+Y(2.45f),pole+Y(2.62f),.118f,Gold,7);
                    m.Beam(pole+Y(1.87f),V(side*2.11f,2.89f,j*.02f),.09f,.135f,Oak);
                    Box(root,pole+Y(1.5f),V(.18f,3,.18f));
                }
                m.Pipe(V(side*2.11f,0,-.25f),V(side*2.11f,3.84f,-.25f),.105f,Oak);
                m.Gem(V(side*2.11f,3.88f,-.25f),V(.143f,.33f,.143f),Gold,6,2);
                m.Pipe(V(side*2.11f,2.64f,1.19f),V(side*2.11f,2.04f,1.19f),.03f,Bark);
                m.Glow = 1.27f;
                m.Gem(V(side*2.11f,1.96f,1.19f),V(.175f,.28f,.175f),Gold,8,4,0);
                m.Glow = 0;
                m.Pipe(V(side*2.11f,1.709f,1.19f),V(side*2.11f,1.799f,1.19f),.114f,Iron);
                m.Cone(V(side*2.11f,2.11f,1.19f),V(side*2.11f,2.274f,1.19f),.221f,.08f,Teal);
            }
            m.Pipe(V(-2.62f,3.60f,-.25f),V(2.62f,3.60f,-.25f),.111f,Bark);
            m.Pipe(V(-2.61f,2.7f,1.49f),V(2.61f,2.7f,1.49f),.092f,Brass);
            const int stripes = 11;
            const float width = 5.13f/stripes;
            for (int i = 0; i < stripes; i++)
            {
                float a = (i-stripes*.5f)*width, b = a+width;
                var color = i%2 == 0 ? cloth : Canvas;
                for (int j = -1; j <= 1; j += 2)
                {
                    Vector3 normal = V(0,1,.62f*j);
                    float end = j > 0 ? 1.56f : -1.52f;
                    m.Quad(V(a,3.68f,-.25f),V(b,3.68f,-.25f),V(b,2.75f,end),V(a,2.75f,end),
                        color,Shade(color,.94f),normal);
                    m.Wind = .055f;
                    m.Quad(V(a,2.75f,end),V(b,2.75f,end),V(b-.019f,2.51f,end+.065f*j),
                        V(a+.019f,2.51f,end+.065f*j),color,color,V(0,.27f,j),true);
                    m.Tri(V(a+.019f,2.51f,end+.065f*j),V(b-.019f,2.51f,end+.065f*j),
                        V((a+b)*.5f,2.367f,end+.065f*j),color,V(0,.27f,j));
                    m.Wind = 0;
                }
            }
            for (int i = -1; i <= 1; i++)
            {
                m.Push(V(i*1.29f,.9f,.391f),Rot(11,0,0));
                m.Block(Y(.112f),V(1.216f,.24f,.904f),Oak);
                m.Block(Y(.244f),V(1.126f,.013f,.807f),Walnut);
                for (int k = 0; k < 9; k++)
                {
                    var p = V((k%3-1)*.35f,.36f+.008f*k,(k/3-1)*.263f);
                    if (produce)
                    {
                        m.Gem(p,V(.16f,.147f,.141f),i < 0 ? Rose : i == 0 ? Gold : Mint,7,4);
                        m.Cone(p+Y(.12f),p+V(.097f,.194f,.06f),.042f,0,Leaf,5);
                    }
                    else
                    {
                        m.Gem(p,V(.132f,.15f+.115f*(k%3),.122f),i < 0 ? LightTeal : i == 0 ? Violet : Gold,5,2);
                    }
                }
                m.Pop();
            }
            for (int i = -2; i <= 2; i++) Crate(m,V(i*.796f,.91f,-.576f),.73f);
            Crate(m,V(1.48f,1.57f,-.588f),.686f,-10);
            Barrel(m,V(-1.537f,1.57f,-.56f),.62f);
            var clothSign = V(0,3.3f,1.02f);
            m.Pipe(clothSign,clothSign+Vector3.forward*.083f,.52f,Brass,12);
            m.Pipe(clothSign+Vector3.forward*.082f,clothSign+Vector3.forward*.11f,.456f,Teal,12);
            m.Glow = .41f;
            var ring = clothSign+Vector3.forward*.129f;
            m.Ring(ring,Vector3.forward,.35f,.027f,Gold,24);
            m.Block(ring,V(.30f,.30f,.068f),Gold,Rot(0,0,45));
            m.Block(ring+Vector3.forward*.048f,V(.11f,.11f,.031f),Cream,Rot(0,0,45));
            m.Spawn(root,"Market awning",palette.Surface);
        }

        public static Transform Navigator(Transform root, Palette palette)
        {
            var m = new MeshDraft(7200);
            var coat = C(0x2d5485);
            Outfit.Explorer(m,coat,0);
            m.Gem(Y(1.824f),V(.339f,.206f,.334f),coat,11,6,.01f);
            m.Cone(Y(1.712f),Y(1.762f),.334f,.324f,Oak,12);
            for (int side = -1; side <= 1; side+=2)
            {
                var lens = V(side*.141f,1.79f,.291f);
                m.Pipe(lens,lens+Vector3.forward*.079f,.117f,Gold,10);
                m.Pipe(lens+Vector3.forward*.078f,lens+Vector3.forward*.092f,.093f,C(0x2786a2),10);
                m.Gem(lens+V(.029f,.036f,.095f),V(.038f,.024f,.019f),Aqua,6,3);
                m.Push(V(side*.131f,.861f,0),Turn(side*11));
                Outfit.Leg(m);
                m.Pop();
                m.Push(V(side*.269f,1.272f,0),Rot(side > 0 ? -54 : -13,0,side > 0 ? 0 : -6));
                Outfit.Sleeve(m,coat,0);
                m.Pop();
            }
            m.Beam(V(.258f,1.802f,0),V(.491f,2.207f,0),.015f,.022f,Gold);
            m.Gem(V(.421f,2.091f,0),V(.072f,.232f,.061f),Coral,6,3,0,Rot(0,0,-33));
            m.Gem(V(.325f,2.079f,.014f),V(.05f,.206f,.038f),Cream,6,3,0,Rot(0,0,-12));
            var scope = V(-.328f,.68f,.331f);
            m.Pipe(scope-Y(.289f),scope+Y(.34f),.072f,Gold,8);
            m.Pipe(scope-Y(.306f),scope-Y(.093f),.106f,Ink,8);
            m.Pipe(scope-Y(.316f),scope-Y(.278f),.119f,Brass,8);
            m.Pipe(scope+Y(.284f),scope+Y(.369f),.083f,Teal,8);
            m.Spawn(root,"Navigator",palette.Surface);
            Capsule(root,.367f,2);
            m = new MeshDraft();
            m.Block(Vector3.zero,V(.646f,.36f,.019f),Cream);
            for (int side = -1; side <= 1; side+=2)
                m.Pipe(V(0,side*.182f,-.009f),V(.344f,side*.182f,-.009f),.039f,Paper);
            m.Beam(V(-.2f,-.105f,.014f),V(.155f,.09f,.014f),.013f,.014f,Teal);
            m.Gem(V(.155f,.09f,.02f),V(.038f,.039f,.016f),Coral,6,3,0);
            return m.Spawn(root,"Sea chart",palette.Surface);
        }

        public static Transform Rosie(Transform root, Palette palette)
        {
            var m = new MeshDraft(5300);
            Outfit.Explorer(m,Rose,0,true);
            m.Cone(Y(.61f),Y(.961f),.378f,.23f,C(0xb21e44),12);
            m.Pipe(Y(.614f),Y(.672f),.379f,Gold,12);
            m.Gem(V(.279f,1.87f,.215f),V(.115f,.121f,.095f),Rose);
            m.Gem(V(.293f,1.883f,.282f),V(.066f,.061f,.055f),Gold);
            m.Cone(V(.32f,1.90f,.184f),V(.443f,2.09f,.196f),.068f,0,Leaf,5);
            for (int side = -1; side <= 1; side+=2)
            {
                m.Push(V(side*.135f,.861f,0),Turn(side*8));
                Outfit.Leg(m);
                m.Pop();
            }
            m.Push(V(-.262f,1.276f,0),Rot(-19,0,-13));
            Outfit.Sleeve(m,Rose,0);
            m.Pop();
            m.Spawn(root,"Rosie",palette.Surface);
            Capsule(root,.365f,1.98f);
            var arm = new MeshDraft();
            Outfit.Sleeve(arm,Rose,0);
            var wave = arm.Spawn(root,"Greeting",palette.Surface);
            wave.localPosition = V(.27f,1.27f,0);
            return wave;
        }
    }
}
