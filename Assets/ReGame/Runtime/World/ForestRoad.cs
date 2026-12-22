using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Level
    {
        private static readonly Color32 Granite = C(0x586080);
        private static readonly Color32 Inlay = C(0xffc76a);
        private static readonly Color32 Pillar = C(0x555672);
        private static readonly Vector3 Camp = V(-11,0,-35);
        private Transform fire, forestDial;
        public Vector3? Campfire => fire ? fire.position : null;
        public Vector3 Ruins { get; private set; }

        public static Vector3 MiningTrack(float t) => V(4.04f+24.26f*t,0,-34.4f+13.25f*t*t);

        private static bool ReserveRoad(Vector3 p)
        {
            if ((p-Camp).sqrMagnitude < 7.3f*7.3f) return true;
            if (p.z > 15 && Mathf.Abs(p.x) < 9.25f && p.z < 39) return true;
            if ((p-V(22,0,-22)).sqrMagnitude < 11*11) return true;
            if (p.x < 0 || p.z > -17) return false;
            var nearest = MiningTrack(Mathf.Clamp01((p.x-4.04f)/24.26f));
            return (p-nearest).sqrMagnitude < 16;
        }

        private void ForestRoad()
        {
            var m = new MeshDraft(45000);
            var tent = Land.Point(Camp.x,Camp.z);
            Outpost.Tent(m,tent,107);
            var canvas = Node(Root,"Rangers' camp",tent,Turn(107));
            Box(canvas,V(1.55f,1.09f,0),V(1.46f,2.23f,4.39f));
            Box(canvas,V(-1.55f,1.09f,0),V(1.46f,2.23f,4.39f));
            Box(canvas,V(0,.296f,0),V(4.4f,.58f,4.09f));
            Box(canvas,V(0,1,-1.947f),V(4.39f,2,.45f));
            fire = Outpost.Fire(Root,paint,Land.Point(-6.39f,-36.39f));
            Market.Crate(m,Land.Point(-8.57f,-32.15f),.87f,11);
            Market.Barrel(m,Land.Point(-9.62f,-32.36f),1.17f);
            Landmarks.Lamp(m,Land.Point(-5.68f,-34.77f),2.16f);
            Landmarks.Banner(m,Land.Point(-14.48f,-34),Turn(131),Coral,1.43f);
            Outpost.PickSign(m,Land.Point(3.36f,-31.51f),215);
            MineRail(m);
            m.Spawn(Root,"Prospectors' camp",paint.Surface);
            ApproachToVault();
        }

        private void MineRail(MeshDraft m)
        {
            Vector3 Ground(Vector3 p) => Land.Point(p.x,p.z);
            Vector3 Rail(float t, float side)
            {
                var p = MiningTrack(t);
                var step = (MiningTrack(t+.01f)-p).normalized;
                return Ground(p+Turn(90)*step*side)+Y(.172f);
            }
            const int count = 43;
            for (int i = 0; i < count; i++)
            {
                float t = i/(float)count;
                m.Beam(Rail(t,-1.024f)-Y(.092f),Rail(t,1.024f)-Y(.092f),.246f,.135f,i%2 == 1 ? Walnut : Oak);
                for (int side = -1; side <= 1; side+=2)
                {
                    var a = Rail(t,side*.62f);
                    var b = Rail((i+1)/(float)count,side*.62f);
                    m.Beam(a,b,.113f,.118f,Iron);
                    m.Beam(a+Y(.067f),b+Y(.067f),.132f,.049f,Steel);
                    m.Block(a-Y(.061f),V(.267f,.113f,.186f),Brass);
                }
            }
            var cart = Rail(.326f,0);
            var q = Quaternion.LookRotation((Rail(.36f,0)-Rail(.29f,0)).normalized);
            Outpost.Cart(m,cart,q);
            Box(Node(Root,"Ore cart",cart,q),Y(.96f),V(1.54f,1.926f,2.166f));
            var frameBase = Ground(MiningTrack(.91f));
            var frame = Turn(51);
            m.Push(frameBase,frame);
            for (int side = -1; side <= 1; side+=2)
            {
                var foot = V(side*2.64f,0,0);
                m.Block(foot+Y(1.85f),V(.685f,6.08f,.688f),Bark);
                m.Beam(foot+Y(2.77f),V(side*.946f,4.69f,0),.394f,.539f,Oak);
                m.Block(foot+Y(4.1f),V(.79f,.429f,.79f),Iron);
                m.Block(foot+Y(.946f),V(.81f,.405f,.81f),Slate);
                Box(Node(Root,"Timber",frameBase+frame*foot,frame),Y(1.854f),V(.746f,5.66f,.742f));
                m.Pipe(V(side*1.61f,4.6f,0),V(side*1.61f,3.37f,0),.053f,Walnut);
                m.Glow = 1.03f;
                m.Gem(V(side*1.61f,3.19f,0),V(.226f,.414f,.228f),Gold,6,3);
                m.Glow = 0;
                for (int i = 0; i < 6; i++)
                {
                    var p = V(side*(4.5f+i*.79f),.36f+i*.22f,3.01f+i*1.28f);
                    m.Gem(p,V(2.42f,3.27f+.46f*i,2.61f),i%2 == 0 ? Granite : Stone,7,4,.231f);
                    m.Gem(p+Y(2.65f+.4f*i),V(1.942f,.783f,2.19f),Leaf,8,3,.13f);
                    Capsule(Node(Root,"Bluff",frameBase+frame*p),1.928f,5.08f,-2.64f);
                }
            }
            m.Block(Y(4.78f),V(7.421f,.694f,.787f),Oak);
            m.Block(Y(5.19f),V(7.717f,.195f,.992f),Walnut);
            m.Pop();
        }

        private void ApproachToVault()
        {
            var m = new MeshDraft(50000);
            void Column(float x, float z, float height, float yaw, bool cap)
            {
                var p = Land.Point(x,z);
                m.Push(p,Turn(yaw));
                m.Block(Y(.305f),V(2.59f,1.635f,2.419f),Granite);
                m.Block(Y(.897f),V(2.73f,.44f,2.692f),Stone);
                m.Block(Y(1.09f),V(2.18f,.231f,2.213f),Brass);
                m.Block(Y(height*.5f+.3f),V(1.97f,height-.397f,1.93f),Pillar);
                for (int j = 0; j < 4; j++)
                {
                    m.Push(default,Turn(j*90));
                    m.Block(V(-.895f,height*.5f+.389f,.986f),V(.23f,height-.578f,.202f),Stone);
                    m.Block(V(0,height*.5f+.533f,1),V(.121f,height-.653f,.109f),Teal);
                    var gem = V(0,height-.849f,1.063f);
                    m.Block(gem,V(.733f,.733f,.135f),Brass,Rot(0,0,45));
                    m.Glow = .404f;
                    m.Block(gem+Vector3.forward*.08f,V(.513f,.513f,.127f),Aqua,Rot(0,0,45));
                    m.Glow = 0;
                    m.Pop();
                }
                m.Block(Y(height),V(2.245f,.24f,2.228f),Brass);
                m.Block(Y(height+.201f),V(2.58f,.379f,2.51f),Slate);
                m.Gem(Y(height+.317f),V(1.692f,.594f,1.671f),Leaf,8,3,.187f);
                if (cap)
                {
                    m.Glow = .35f;
                    m.Gem(Y(height+1.699f),V(.659f,1.51f,.633f),Aqua,6,2,0);
                    m.Glow = 0;
                }
                m.Pop();
                Box(Node(Root,"Standing stone",p,Turn(yaw)),Y(height*.5f),V(2.34f,height+1,2.34f));
            }

            for (int side = -1; side <= 1; side+=2)
            {
                Column(6.88f*side,32.98f,12.15f,8*side,true);
                Column(9.77f*side,26,side < 0 ? 3.63f : 5.42f,27*side,false);
                Column(5.66f*side,16.68f,side < 0 ? 6.69f : 4.21f,19*side,false);
                var corner = Land.Point(side*5.66f,16.68f);
                m.Block(corner+V(-1.274f*side,side < 0 ? 7.52f : 5.04f,0),
                    V(4.62f,.841f,2.09f),Granite,Turn(side*4));
                for (int j = 0; j < 4; j++)
                {
                    var p = Land.Point(side*(5.26f+j*.83f),34.89f+j*1.84f);
                    m.Gem(p,V(3.89f,3.55f+.542f*j,3.72f),Granite,7,4,.161f);
                    m.Gem(p+Y(2.942f+.46f*j),V(3.89f,1.42f,3.76f),Leaf,7,3,.185f);
                    Capsule(Node(Root,"Bastion",p),3.024f,6.82f,-1.71f);
                }
                for (int i = 0; i < 6; i++)
                {
                    Vector3 b = Land.Point((1.64f+i*.28f)*side,12+i*1.79f);
                    m.Gem(b,V(.83f,.31f,.67f),i%2 == 0 ? Stone : Slate,6,3,.132f);
                }
                var flag = Land.Point(side*4.19f,14.75f);
                Landmarks.Banner(m,flag,Turn(side < 0 ? -12 : 192),Teal,1.28f);
            }

            Vector3 origin = Land.Point(0,34.23f);
            Ruins = origin;
            var center = origin+Y(7.71f);
            for (int i = 0; i < 24; i++)
            {
                var rotation = Rot(0,0,i*15);
                m.Push(center,rotation);
                m.Block(Y(6.1f),V(1.461f,1.24f,1.674f),i%3 == 2 ? Granite : Slate);
                m.Block(V(0,6.1f,-.862f),V(1.327f,.834f,.14f),Pillar);
                m.Block(V(0,6.1f,-.993f),V(.32f,.32f,.18f),Gold,Rot(0,0,45));
                if (i%6 == 0) m.Gem(Y(6.49f),V(1.255f,2.15f,1.112f),Brass,4,2,0);
                m.Pop();
                Box(Node(Root,"Broken ring",center+rotation*Y(6.1f),rotation),Vector3.zero,V(1.571f,1.26f,1.673f));
            }
            m.Ring(center,Vector3.back,5.519f,.107f,Gold,48);
            m.Spawn(Root,"The watchers",paint.Surface);
            var star = new MeshDraft { Glow = .77f };
            star.Ring(Vector3.zero,Vector3.back,4.74f,.137f,Inlay,48);
            star.Ring(Vector3.zero,Vector3.back,3.68f,.097f,Aqua,32);
            for (int k = 0; k < 8; k++)
            {
                star.Push(default,Rot(0,0,k*45));
                star.Gem(Y(4.18f),V(.468f,1.06f,.39f),k%2 == 0 ? Aqua : Inlay,5,2,0);
                star.Gem(Y(1.76f),V(.513f,k%2 == 0 ? 1.56f : .751f,.824f),Inlay,5,2,0);
                star.Pop();
            }
            star.Gem(Vector3.zero,V(1.19f,1.476f,1.079f),Aqua,7,3,0);
            forestDial = star.Spawn(Root,"The compass of stars",paint.Surface,false,false);
            forestDial.localPosition = center;
        }

        private void ForestStep(float time)
        {
            forestDial.localRotation = Rot(0,0,6.54f*time);
            fire.localRotation = Turn(64*time);
            fire.localScale = V(1,1+.078f*Mathf.Sin(time*9.84f)+.086f*Mathf.Cos(time*13.74f),1);
        }
    }
}
