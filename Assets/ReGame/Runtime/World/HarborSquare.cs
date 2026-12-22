using System.Collections.Generic;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Level
    {
        public Transform Merchant { get; private set; }
        public Transform Navigator { get; private set; }
        public Vector3 NavigatorTarget => Navigator.position+Y(1.31f);
        public Transform Boarding { get; private set; }
        public Vector3 ClockBase { get; private set; }
        public BoxCollider Jetty { get; private set; }
        public BoxCollider Wharf { get; private set; }
        public readonly List<Vector3> TownHouses = new List<Vector3>();
        public Vector3? FountainCenter => spray ? spray.position : null;
        public Vector3 MerchantTarget => Merchant.position+Y(1.27f);
        private Transform hand, ship, rotor, spray, compassStar, chart;
        private static readonly Vector3 Mooring = V(-40.25f,.85f,1.56f);

        private void Harbor()
        {
            Paving();
            Pier();
            FlightSchool();
            Fountain();
            ClockBase = Land.Point(0,16.9f);
            minuteHands = Town.Tower(Node(Root,"Emberport clock",ClockBase,Turn(180)),paint);
            SetMinute(false);
            void Home(float x, float z, float yaw, int style)
            {
                var point = Land.Point(x,z);
                TownHouses.Add(point);
                Town.House(Node(Root,"Town",point,Turn(yaw)),paint,style);
            }
            Home(-14.65f,-6.17f,67,1);
            Home(-10.16f,13.77f,141,2);
            Home(-18.94f,10.49f,137,0);
            Home(-16.23f,-15.32f,41,3);
            Home(14.18f,-3.69f,-81,5);
            Home(14.23f,6.21f,-109,0);
            Home(9.83f,15.18f,-153,3);
            Home(12.34f,-13.36f,-45,4);
            Home(21.79f,4.63f,-88,6);

            void Stand(float x, float z, float yaw, Color32 color, bool fruit)
            {
                var stall = Node(Root,"Trading post",V(x,.04f,z),Turn(yaw));
                Market.Stall(stall,paint,color,fruit);
                if (!fruit)
                {
                    Navigator = Node(Root,"Mira",stall.TransformPoint(V(0,0,2.31f)),Turn(206));
                    chart = Market.Navigator(Navigator,paint);
                    return;
                }
                Merchant = Node(Root,"Merchant",stall.TransformPoint(V(.17f,0,2.09f)),Turn(154));
                hand = Market.Rosie(Merchant,paint);
            }
            Stand(-4.91f,-6.27f,149,C(0xe13739),true);
            Stand(6.56f,-4.98f,222,Teal,false);
            var m = new MeshDraft(42000);
            for (int side = -1; side <= 1; side+=2)
            {
                Landmarks.Lamp(m,V(side*3.28f,0,-13.24f),2.64f);
                Landmarks.Lamp(m,V(side*4.82f,0,5.64f),2.77f);
                Landmarks.Lamp(m,V(side*3.01f,0,11.74f),2.69f);
                Landmarks.Banner(m,V(side*4.53f,0,-15.57f),Turn(side < 0 ? 0 : 180),side > 0 ? Teal : Red,1.32f);
                Landmarks.Banner(m,V(side*5.34f,0,8.17f),Turn(side < 0 ? 0 : 180),side > 0 ? Coral : Teal,1.32f);
                for (int i = 0; i < 4; i++)
                {
                    Vector3 barrel = V(side*(7.06f+.96f*(i%2)),.032f,-9.17f-1.1f*(i/2));
                    if (i == 0 || i == 2)
                        Market.Barrel(m,barrel,1.05f);
                    else Market.Crate(m,barrel,1,13);
                    Capsule(Node(Root,"Cargo",barrel),.52f,1.36f);
                }
                Market.Crate(m,V(side*8.02f,.923f,-9.76f),.887f,-12);
                Market.Flowers(m,V(side*3.87f,.05f,-12.68f),1.27f);
                Market.Flowers(m,V(side*5.36f,.04f,5.19f),1.09f);
                Market.Flowers(m,V(side*2.48f,.03f,12.36f),1.45f);
                Tree(side*5.91f,-15.04f,false,true,1.05f);
                Tree(side*6.17f,9.62f,false,side == 1,1.16f);
                Tree(side*5.79f,21.52f,true,false,1.42f);
                Tree(side*6.83f,-23.83f,false,true,1.76f);
                Tree(side*11,-21.43f,true,false,1.63f);
                Tree(side*9.28f,-10.8f,false,false,1.09f);
                for (int i = 0; i < 4; i++)
                    Tree(side*(16.59f+i*2.04f),20.43f-i*3.89f,i%2==0,i%3==1,1.04f+.119f*i);
            }
            Tree(-10.92f,6.67f,false,true,1.08f);
            Tree(10.83f,1.29f,false,true,.95f);
            Landmarks.Pennants(m,V(-4.53f,5.34f,-15.57f),V(4.53f,5.34f,-15.57f),.93f,13);
            Landmarks.Pennants(m,V(-5.34f,5.34f,8.17f),V(5.34f,5.34f,8.17f),.86f,14);
            Landmarks.Pennants(m,V(-11,5.23f,-4.6f),V(.2f,7.75f,13.84f),1.76f,24);
            Landmarks.Pennants(m,V(11,5.93f,-3.56f),V(.2f,7.75f,13.84f),1.46f,24);
            m.Spawn(Root,"Quayside",paint.Surface);
        }

        private void Paving()
        {
            var m = new MeshDraft(15000);
            var rng = new System.Random(3658);
            var grout = C(0xb29a94);
            var slab = C(0xe4c4a7);
            const float size = .59f;
            const int bands = 24;
            m.Pipe(Y(-.017f),Y(.017f),size*bands+.069f,grout,96);
            for (int row = 1; row <= bands; row++)
            {
                int count = 6*row;
                float step = Mathf.PI*2/count;
                float r = size*row;
                bool border = row is 6 or 7 or 15 or 24;
                for (int i = 0; i < count; i++)
                {
                    float a = step*(i+.5f*(row%2))+.009f/r;
                    float b = a+step-.018f/r;
                    var face = border ? row == 7 ? C(0xb56b54) : C(0xd19471) :
                        rng.Next(17) == 0 ? Cream : slab;
                    face = Shade(face,rng.Range(.905f,1.046f));
                    Vector3 p = Y(rng.Range(.029f,.033f));
                    m.Quad(p+Polar(a,r-size+.013f),p+Polar(a,r-.013f),p+Polar(b,r-.013f),
                        p+Polar(b,r-size+.013f),face,Vector3.up);
                }
            }
            for (int i = 0; i < 10; i++)
            for (int j = -3; j <= 3; j++)
            {
                float x = j*.811f+i%2*.183f,z = -14.38f-i*.59f;
                if (x*x+z*z < 14.23f*14.23f) continue;
                m.Block(V(x,.005f,z),V(.794f,.036f,.569f),Shade(Mathf.Abs(j)==3 ? Walnut : slab,rng.Range(.87f,1)));
            }
            m.Spawn(Root,"Cobbles",paint.Surface,false,false);
        }

        private void Fountain()
        {
            var root = Node(Root,"Windrose fountain");
            var m = new MeshDraft(11000);
            var marble = C(0xffe2ba);
            m.Pipe(Y(.018f),Y(.263f),2.942f,Stone,16);
            m.Pipe(Y(.262f),Y(.37f),2.783f,marble,16);
            m.Pipe(Y(.369f),Y(.618f),2.642f,Slate,16);
            m.Cone(Y(.539f),Y(.796f),2.636f,2.818f,marble,16);
            m.Pipe(Y(.796f),Y(.814f),2.544f,Teal,16);
            m.Glow = .27f;
            m.Pipe(Y(.813f),Y(.834f),2.489f,LightTeal,16);
            m.Glow = 0;
            m.Cone(Y(.825f),Y(2.102f),.718f,.374f,marble,8);
            m.Cone(Y(1.938f),Y(2.391f),.452f,1.38f,Brass,12);
            m.Pipe(Y(2.357f),Y(2.493f),1.411f,Sandstone,12);
            m.Pipe(Y(2.493f),Y(2.516f),1.226f,LightTeal,12);
            m.Cone(Y(2.516f),Y(3.39f),.58f,.168f,Teal,8);
            m.Pipe(Y(3.18f),Y(3.418f),.256f,Gold,8);
            for (int i = 0; i < 12; i++)
            {
                m.Push(default,Turn(i*30));
                m.Glow = .41f;
                Vector3 Jet(float t) => V(0,2.514f+.77f*t-2.444f*t*t,1.21f+1.023f*t);
                for (int j = 0; j < 8; j++)
                {
                    float t = j*.125f;
                    m.Cone(Jet(t),Jet(t+.125f),.092f-t*.029f,.096f-t*.035f,Aqua,5);
                }
                m.Glow = 0;
                m.Gem(Jet(1),V(.217f,.113f,.183f),Steel);
                m.Pop();
            }
            m.Spawn(root,"Pools",paint.Surface);
            Capsule(root,2.74f,1.84f,-.44f);
            var droplets = new MeshDraft { Glow = .576f };
            for (int i = 0; i < 71; i++)
            {
                var p = Polar(i*1.614f,1.3f+.945f*Mathf.Abs(Mathf.Cos(i*1.92f)));
                var h = 2.579f-(p.magnitude-1.28f)*1.73f+Mathf.Cos(i)*.356f;
                droplets.Gem(p+Y(h),V(.028f,.088f,.048f),Aqua,4,2);
            }
            spray = droplets.Spawn(root,"Spindrift",paint.Surface,false,false);
            var star = new MeshDraft { Glow = .49f };
            star.Gem(Vector3.zero,V(.56f,.883f,.56f),Aqua,7,2,0);
            star.Ring(Vector3.zero,Vector3.forward,1.071f,.08f,Gold,32);
            star.Ring(Vector3.zero,Vector3.right,.904f,.055f,Brass,32);
            for (int i = 0; i < 8; i++)
            {
                star.Push(default,Rot(0,0,i*45));
                star.Gem(Y(1.068f),V(.128f,i%2 == 0 ? .462f : .219f,.097f),Gold,4,2,0);
                star.Pop();
            }
            compassStar = star.Spawn(root,"Wind rose",paint.Surface);
        }

        private void Pier()
        {
            var m = new MeshDraft(33000);
            var rng = new System.Random(4382);
            const float center = 1.5f;
            for (int i = 0; i < 42; i++)
            {
                float x = -13.91f-.531f*i;
                m.Block(V(x,-.064f,center),V(.511f,.342f,i < 28 ? 6.37f : 10.143f),Shade(Oak,rng.Range(.84f,1.16f)));
            }
            Jetty = Box(Root,V(-21.31f,-.15f,center),V(15.44f,.51f,6.36f));
            Wharf = Box(Root,V(-32.21f,-.15f,center),V(7.47f,.51f,10.143f));
            Box(Root,V(-35.13f,.44f,center),V(.26f,1.16f,10.13f));
            m.Beam(V(-35.13f,.86f,center-5),V(-35.13f,.86f,center+5),.156f,.163f,Oak);
            m.Beam(V(-35.13f,.437f,center-5),V(-35.13f,.437f,center+5),.149f,.091f,Walnut);
            Boarding = Node(Root,"Navigator",V(-34.48f,.101f,center));
            m.Push(Boarding.localPosition);
            m.Cone(Y(0),Y(1.13f),.54f,.36f,Teal,8);
            m.Pipe(Y(.882f),Y(1.134f),.453f,Gold,8);
            m.Push(Y(1.17f),Rot(0,0,-17));
            m.Pipe(Vector3.zero,Y(.14f),.733f,Bark,12);
            m.Pipe(Y(.132f),Y(.164f),.63f,Gold,12);
            m.Pipe(Y(.163f),Y(.178f),.555f,Ink,12);
            m.Ring(Y(.18f),Vector3.up,.421f,.014f,Cream,24);
            for (int k = 0; k < 8; k++)
            {
                m.Push(Y(.19f),Turn(k*45));
                m.Tri(V(-.1f,0,0),V(0,0,k%2==0 ? .48f : .26f),V(.1f,0,0),k == 0 ? Coral : Gold,Y(1));
                m.Pop();
            }
            m.Pop();
            m.Glow = .89f;
            m.Gem(Y(1.799f),V(.183f,.33f,.184f),Aqua,6,2,0);
            m.Glow = 0;
            m.Pop();
            Capsule(Boarding,.626f,1.43f);
            for (int side = -1; side <= 1; side+=2)
            {
                Box(Root,V(-20.23f,.419f,center+side*3.046f),V(11.93f,.93f,.278f));
                Box(Root,V(-32.14f,.419f,center+side*4.941f),V(6.09f,.93f,.293f));
                for (int j = 0; j < 8; j++)
                {
                    float x = -14.43f-2.91f*j;
                    float z = center + side*(j < 5 ? 3.046f : 4.941f);
                    var p = V(x,0,z);
                    m.Pipe(p-Y(8),p+Y(1.13f),.267f,Walnut,9);
                    m.Pipe(p+Y(.661f),p+Y(.978f),.279f,Brass,9);
                    m.Pipe(p+Y(1.125f),p+Y(1.197f),.276f,Pine,9);
                    if (j%3 == 1) Landmarks.Lamp(m,p+Y(1.11f),1.77f);
                    if (j != 4 && j != 7)
                    {
                        var next = p+Vector3.left*2.91f;
                        m.Pipe(p+Y(.834f),next+Y(.834f),.051f,Bark);
                        m.Pipe(p-Y(.292f),next-Y(.292f),.247f,Bark);
                    }
                }
                Market.Crate(m,V(-30,.121f,center+side*3.379f),1.27f,-7);
                Market.Barrel(m,V(-31.5f,.121f,center+side*3.7f),1.53f);
                Box(Root,V(-30.8f,.751f,center+side*3.48f),V(2.845f,1.45f,1.36f));
                Landmarks.Banner(m,V(-17.21f,.121f,center+side*2.68f),Turn(90*side),Teal,1.05f);
            }
            m.Spawn(Root,"Mooring pier",paint.Surface);
            ship = Node(Root,"Sunbird",Mooring,Turn(180));
            rotor = Airship.Build(ship,paint,C(0xe34830));
        }

        private void HarborStep(float time)
        {
            windsock.localRotation = Rot(0,14+17*Mathf.Sin(time*1.67f),6*Mathf.Sin(time*4.3f));
            var wave = Mathf.SmoothStep(0,1,Mathf.Sin(time*1.58f)+.23f);
            hand.localRotation = Rot(-18-wave*13,0,12+wave*(111+19*Mathf.Sin(time*9.46f)));
            chart.localRotation = Rot(-21+4*Mathf.Sin(time*2.1f),-7,6);
            chart.localPosition = V(.07f,1.043f+.028f*Mathf.Sin(time*2.1f),.461f);
            ship.localPosition = Mooring+Y(Mathf.Sin(time*.862f)*.36f);
            ship.localRotation = Rot(Mathf.Sin(time*.522f)*2.04f,180+1.69f*Mathf.Cos(time*.631f),1.53f*Mathf.Sin(time));
            rotor.localRotation = Rot(0,0,178*time);
            spray.localRotation = Turn(time*83);
            spray.localPosition = Y(Mathf.Cos(time*4.93f)*.074f);
            compassStar.localPosition = Y(4.62f+Mathf.Sin(time*1.43f)*.12f);
            compassStar.localRotation = Turn(21*time);
        }
    }
}
