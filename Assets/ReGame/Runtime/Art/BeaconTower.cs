using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static partial class BeaconArt
    {
        public static Color32 SignalColor(Finish finish) => finish switch
        {
            Finish.Lagoon => C(0x48f8fc), Finish.Orchard => C(0xff85ae),
            Finish.Twilight => C(0xafa1ff), _ => C(0xffc553)
        };

        public static void BrassDesk(Transform parent, Palette paint)
        {
            var m = new MeshDraft(6500);
            m.Block(Y(.18f),V(2.3f,.36f,1.09f),Basalt);
            m.Block(Y(.75f),V(2.08f,1.12f,.82f),Blue);
            m.Block(Y(1.17f),V(2.28f,.19f,1),Brass);
            m.Block(Y(1.27f),V(2.39f,.12f,1.09f),Walnut);
            m.Block(V(0,.52f,-.42f),V(2.09f,.079f,.11f),Teal);
            for (int i = -1; i <= 1; i += 2)
            {
                m.Block(V(i*.94f,.76f,-.41f),V(.18f,.88f,.14f),Brass);
                m.Block(V(i*.59f,1.61f,.29f),V(.106f,1.62f,.13f),Bark);
            }
            m.Block(V(0,1.83f,.25f),V(1.26f,1.06f,.14f),Brass);
            m.Block(V(0,1.83f,.14f),V(1.16f,.968f,.12f),Teal);
            m.Ring(V(0,1.83f,.06f),Vector3.back,.411f,.034f,Cream,20);
            for (int i = 0; i < 4; i++)
            {
                m.Push(V(0,1.83f,.053f),Rot(0,0,i*90));
                m.Tri(V(-.102f,0,0),V(.112f,0,0),V(0,.49f,0),i%2 == 0 ? Gold : Cream,Vector3.back);
                m.Pop();
            }
            m.Block(V(0,2.39f,.23f),V(1.54f,.121f,.48f),Blue);
            m.Block(V(0,2.32f,-.012f),V(1.47f,.05f,.07f),Gold);
            m.Block(V(-.16f,1.36f,-.25f),V(.81f,.059f,.42f),Cream,Turn(6));
            m.Pipe(V(.11f,1.4f,-.25f),V(.66f,1.65f,-.25f),.026f,Gold);
            m.Gem(V(.55f,1.61f,-.24f),V(.224f,.066f,.027f),Coral,6,4,0,Rot(0,0,23));
            m.Pipe(V(-.85f,1.33f,0),V(-.85f,1.54f,0),.176f,Blue);
            m.Glow = 1.6f;
            m.Gem(V(-.85f,1.69f,0),V(.146f,.35f,.146f),Gold,6,3);
            m.Spawn(parent,"Lighthouse keeper's log",paint.Surface);
            Box(parent,Y(.72f),V(2.23f,1.44f,1));
            Box(parent,V(0,1.99f,.25f),V(1.4f,.94f,.4f));
        }

        public static void Plinth(Transform root, Palette paint)
        {
            var m = new MeshDraft(9900);
            m.Cone(Y(-.24f),Y(1.25f),3.29f,2.88f,Basalt,12);
            m.Cone(Y(.21f),Y(.46f),3.29f,3.22f,Stone,12);
            m.Cone(Y(1.18f),Y(1.47f),3.03f,2.87f,Blue,12);
            m.Cone(Y(1.36f),Y(3.59f),2.77f,2.55f,Limestone,12);
            m.Cone(Y(3.19f),Y(3.47f),2.71f,2.68f,Brick,12);
            m.Cone(Y(3.46f),Y(3.73f),2.66f,2.67f,Brass,12);
            for (int k = 0; k < 12; k++)
            {
                m.Push(default,Turn(k*30+15));
                m.Block(V(0,1.45f,2.66f),V(.335f,2.93f,.47f),Sandstone,Rot(-7.82f,0,0));
                m.Block(V(0,2.35f,2.58f),V(.51f,1.12f,.16f),Blue,Rot(-6,0,0));
                m.Glow = -1.96f;
                m.Block(V(0,2.36f,2.64f),V(.32f,.93f,.084f),Gold,Rot(-6,0,0));
                m.Glow = 0;
                m.Block(V(0,2.42f,2.74f),V(.46f,.084f,.079f),Brass);
                m.Pop();
            }
            m.Spawn(root,"Stone base",paint.Surface);
            for (int k = 0; k < 12; k++)
            {
                Transform face = Node(root,"Foundation",default,Turn(k*30+15));
                Box(face,V(0,1.79f,2.66f),V(1.83f,3.73f,.49f));
            }
        }

        public static void Ruin(Transform root, Palette paint)
        {
            var m = new MeshDraft(9100);
            for (int i = 0; i < 12; i++)
            {
                int courses = i < 4 ? 5-i : i > 9 ? i-8 : 0;
                m.Push(default,Turn(i*30+15));
                for (int j = 0; j < courses; j++)
                {
                    m.Block(V(.13f*(j%2),3.98f+j*.53f,2.21f),V(1.142f,.501f,.488f),
                        j == 1 ? Brick : Limestone,Turn(3*j-6));
                }
                float top = 3.76f+courses*.53f;
                m.Gem(V(0,top,2.21f),V(.78f,.36f,.559f),Leaf,6,3,.185f);
                for (int k = 0; k < 5; k++)
                {
                    var p = V(-.44f+k*.19f,top,2.58f);
                    float h = .5f+.86f*Mathf.Abs(Mathf.Sin(7*k+i*2));
                    m.Cone(p-Y(h),p,.011f,.126f,k%2 == 0 ? Leaf : Moss,5);
                }
                m.Pop();
            }
            m.Pipe(V(-1.1f,3.57f,0),V(-1.5f,7.25f,0),.12f,Bark);
            m.Wind = .35f;
            m.Tri(V(-1.5f,7.15f,0),V(-3.3f,6.56f,.24f),V(-1.41f,6.18f,0),Coral,Vector3.back);
            m.Spawn(root,"Ivy and old bricks",paint.Surface);
        }

        public static Transform Tower(Transform root, Palette paint)
        {
            var m = new MeshDraft(25000);
            for (int k = 0; k < 4; k++)
            {
                float h = 3.71f+1.76f*k, r = 2.55f-.19f*k;
                m.Cone(Y(h),Y(h+1.772f),r,r-.19f,k%2 == 0 ? Brick : Paper,12);
                m.Cone(Y(h-.06f),Y(h+.077f),r+.05f,r+.05f,k%2 == 0 ? Brass : Limestone,12);
                for (int j = 0; j < 4; j++)
                {
                    m.Push(Y(h),Turn(15+j*90+30*(k%2)));
                    m.Block(V(0,.91f,r-.13f),V(.637f,1.21f,.159f),Blue,Rot(-6,0,0));
                    m.Glow = -.86f;
                    m.Block(V(0,.94f,r-.044f),V(.437f,.96f,.058f),Aqua,Rot(-6,0,0));
                    m.Glow = 0;
                    m.Block(V(0,.397f,r+.017f),V(.89f,.11f,.38f),Blue);
                    m.Block(V(0,1.51f,r-.064f),V(.751f,.112f,.265f),Brass);
                    m.Pop();
                }
            }
            Capsule(root,1.91f,8,3.32f);
            m.Cone(Y(10.27f),Y(10.96f),1.82f,3.01f,Blue,16);
            m.Pipe(Y(10.91f),Y(11.18f),3.17f,Brass,16);
            m.Pipe(Y(11.13f),Y(11.61f),1.78f,Teal,12);
            m.Pipe(Y(11.56f),Y(11.77f),1.93f,Blue,12);
            for (int k = 0; k < 16; k++)
            {
                var p = Polar(k*Mathf.PI/8,2.93f);
                var q = Polar((k+1)*Mathf.PI/8,2.93f);
                m.Pipe(p+Y(11.12f),p+Y(11.94f),.06f,Blue,5);
                m.Pipe(p+Y(11.94f),q+Y(11.94f),.074f,Teal,5);
                m.Pipe(p+Y(11.62f),q+Y(11.62f),.031f,Blue,5);
                if (k%2 == 0)
                {
                    Vector3 bar = p*.58f;
                    m.Pipe(bar+Y(11.72f),bar+Y(14.45f),.103f,Brass,7);
                    m.Pipe(bar+Y(11.72f),bar+Y(12.14f),.161f,Blue,7);
                    m.Pipe(bar+Y(14.1f),bar+Y(14.44f),.167f,Blue,7);
                }
            }
            m.Pipe(Y(14.33f),Y(14.55f),2.42f,Blue,16);
            m.Pipe(Y(14.51f),Y(14.63f),2.58f,Gold,16);
            m.Cone(Y(14.58f),Y(15.49f),2.63f,1.31f,Teal,16);
            m.Cone(Y(15.37f),Y(16.69f),1.63f,.34f,Azure,16);
            m.Gem(Y(16.69f),V(.397f,.437f,.397f),Gold,8,4);
            m.Pipe(Y(16.82f),Y(18.39f),.057f,Blue,6);
            m.Spawn(root,"Red bands and copper",paint.Surface);
            m.Clear();
            m.Pipe(V(-1.28f,0,0),V(1.28f,0,0),.079f,Brass,6);
            m.Block(V(1.22f,0,0),V(.49f,.49f,.13f),Gold,Rot(0,0,45));
            for (int i = 0; i < 3; i++)
                m.Block(V(-.86f-i*.27f,0,0),V(.19f,.85f,.13f),Coral,Rot(0,0,-26));
            var vane = m.Spawn(root,"Wind arrow",paint.Surface);
            vane.localPosition = Y(17.8f);
            return vane;
        }
    }
}
