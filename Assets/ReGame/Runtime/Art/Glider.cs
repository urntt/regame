using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>A ray riding the updraft. Adjacent wing bones share their tip, even on the downstroke.</summary>
    internal sealed class Glider
    {
        private readonly Transform root;
        private readonly MeshDraft fins = new MeshDraft(2700);
        private readonly Mesh mesh;
        private readonly float radius, height, phase;
        private float lastPose = -10;
        private Vector3 flightVelocity;
        private float idle;
        private readonly float followingScale;
        private static readonly Color32 Azure = C(0x3468ad);
        private static readonly Color32 Blue = C(0x123f66);
        private static readonly Color32 Silk = C(0xffefc9);
        private static readonly Color32 Luminous = C(0x5afff1);

        public Glider(Island land, float phase, float scale, bool juvenile = false)
        {
            this.phase = phase;
            radius = land.Radius+14+phase*1.7f;
            height = 15+phase*.5f+scale*2.93f;
            root = Node(land.Root,juvenile ? "Pip" : "Cloud ray");
            root.localScale = Vector3.one*scale;
            var m = new MeshDraft(2900);
            Body(m,juvenile);
            m.Spawn(root,"Body",land.Paint.Surface,false,false);
            Draw(0);
            var wings = fins.Spawn(root,"Wings and ribbons",land.Paint.Surface,false,false,mutable:true);
            mesh = wings.GetComponent<MeshFilter>().sharedMesh;
            if (juvenile)
            {
                root.gameObject.SetActive(false);
                followingScale = scale;
            }
            else Move(0);
        }

        private static readonly Color32 Inlay = C(0xffc965);

        public static void Figurine(MeshDraft m)
        {
            Body(m,true);
            Wings(m,1.76f);
        }

        private static void Body(MeshDraft m, bool juvenile)
        {
            m.Gem(V(0,.041f,.11f),V(1.62f,.612f,2.59f),Blue,14,8,0);
            m.Gem(V(0,-.207f,.37f),V(1.61f,.52f,2.53f),Silk,13,7,0);
            m.Gem(V(0,.295f,.572f),V(1.54f,.48f,2.13f),Azure,12,6,0);
            m.Push(Y(.758f),Rot(90,0,0));
            m.Ring(Vector3.zero,Vector3.forward,.574f,.122f,Inlay,4);
            m.Pop();
            if (juvenile) YoungRay(m);
            for (int side = -1; side <= 1; side+=2)
            {
                m.Tri(V(0,0,-1.76f),V(0,0,.68f),V(side*.318f,1.78f,-2.32f),Blue,V(side,.42f,0));
                m.Tri(V(0,.444f,-1.854f),V(0,0,.67f),V(side*.318f,1.78f,-2.32f),Teal,Y(1));
                if (juvenile) continue;
                var eye = V(side*1.274f,.123f,1.572f);
                m.Gem(eye,V(.257f,.198f,.256f),Ink,8,4,0);
                m.Glow = .674f;
                m.Gem(eye+V(side*.112f,.01f,.111f),V(.167f,.149f,.179f),Luminous,8,4,0);
                m.Glow = 0;
                var lip = V(side*.933f,-.16f,1.895f);
                var horn = V(side*1.36f,.224f,3.43f);
                m.Cone(lip,horn,.431f,.074f,Silk,7);
                m.Cone(lip*.39f+horn*.61f,horn+Vector3.forward*.071f,.246f,0,Gold,7);
            }
        }

        private static void YoungRay(MeshDraft m)
        {
            m.Gem(V(0,.1f,1.37f),V(1.94f,1.29f,1.64f),Blue,16,9,0);
            m.Gem(V(0,.31f,1.45f),V(1.83f,1.22f,1.54f),Azure,16,8,0);
            m.Glow = .17f;
            m.Gem(V(0,-.118f,2.18f),V(1.73f,1.015f,1.167f),Silk,16,9,0);
            m.Glow = 0;
            foreach (int side in Sides)
            {
                var ear = V(side*1.21f,.394f,2.125f);
                var tip = V(side*1.654f,2.095f,1.819f);
                m.Cone(ear,tip,.36f,.018f,Silk,8);
                m.Cone(Vector3.Lerp(ear,tip,.593f),tip+Y(.07f),.21f,0,Inlay,8);
                var eye = V(side*.756f,.016f,3.126f);
                m.Gem(eye,V(.32f,.402f,.198f),C(0x142240),10,7,0);
                m.Glow = .69f;
                m.Gem(eye+V(.061f,.115f,.154f),V(.109f,.116f,.071f),C(0xfffef0),7,5,0);
                m.Gem(eye-V(.079f,.175f,-.165f),V(.069f,.056f,.039f),Luminous,7,4,0);
                m.Glow = .23f;
                m.Gem(V(side*1.13f,-.359f,3.014f),V(.185f,.105f,.074f),C(0xff9372),8,5,0);
                m.Glow = 0;
                m.Pipe(V(0,-.281f,3.341f),V(side*.202f,-.21f,3.312f),.04f,Ink,6);
            }
            m.Glow = .26f;
            m.Gem(V(0,1.046f,2.665f),V(.458f,.65f,.203f),Inlay,4,2,0,Rot(-33,0,0));
            m.Glow = .64f;
            m.Gem(V(0,1.099f,2.79f),V(.248f,.357f,.16f),Luminous,4,2,0,Rot(-33,0,0));
            m.Glow = 0;
        }

        private void Draw(float t)
        {
            fins.Clear();
            Wings(fins,t);
        }

        private static void Wings(MeshDraft fins, float t)
        {
            foreach (int side in Sides)
            {
                Vector3 joint = V(.963f*side,0,.546f);
                Vector3 front = joint+Vector3.forward*1.512f, rear = joint-Vector3.forward*2.34f;
                for (int j = 1; j <= 9; j++)
                {
                    float f = j/9f;
                    float angle = Mathf.Sin(t*1.68f-1.79f*f)*(.316f+f*.666f)+f*.217f;
                    var step = V(side*Mathf.Cos(angle),Mathf.Sin(angle),-.31f)*.561f;
                    var next = joint+step;
                    float chord = Mathf.Pow(1-f,.62f);
                    var a = next+Vector3.forward*(1.512f*chord);
                    var b = next-Vector3.forward*(2.34f*chord);
                    Vector3 n = V(-side*Mathf.Sin(angle),Mathf.Cos(angle),-.026f);
                    var down = -n;
                    var shade = j == 1 || j == 6 ? Inlay : j%3 == 1 ? Teal : Azure;
                    var ridge = joint + Y(.249f*(1-f+.111f));
                    var end = next + Y(.249f*(1-f));
                    fins.Quad(front,a,end,ridge,Shade(shade,1.14f),n);
                    fins.Quad(ridge,end,b,rear,shade,n);
                    var start = joint-Y(.211f*(1-f+.111f));
                    var stop = next-Y(.211f*(1-f));
                    fins.Quad(front,start,stop,a,j == 6 ? Gold : Silk,down);
                    fins.Quad(rear,b,stop,start,j > 6 ? Blue : j == 3 ? Inlay : LightTeal,down);
                    fins.Pipe(front,a,.061f,Gold,5);
                    if (j < 8)
                    {
                        fins.Glow = .54f;
                        var spot = Vector3.Lerp(rear,b,.56f)+Vector3.forward*chord*.422f;
                        fins.Gem(spot,V(.094f,.092f,.197f),Luminous,6,2,0);
                        fins.Glow = 0;
                    }
                    front = a;
                    rear = b;
                    joint = next;
                }
                var tail = V(side*.254f,0,-1.45f);
                for (int j = 0; j < 15; j++)
                {
                    float f = j/15f;
                    float lift = Mathf.Sin(t*1.63f-j*.61f)*.275f-.17f;
                    float turn = Mathf.Cos(t*1.11f-j*.418f+side)*.31f+.124f*side;
                    var next = tail+V(turn,lift,-1).normalized*.478f;
                    float r = .148f-.119f*f;
                    fins.Cone(tail,next,r,r-.007f,j%3 == 2 ? Gold : Teal,5);
                    tail = next;
                }
                fins.Glow = .84f;
                fins.Gem(tail,V(.11f,.127f,.386f),Luminous,6,2);
                fins.Glow = 0;
            }
        }

        private static readonly int[] Sides = { -1, 1 };

        public void Move(float time)
        {
            float t = time+phase+1.37f;
            float angle = .986f+phase-time*.064f;
            var position = Polar(angle,radius)+Y(height+2.5f*Mathf.Sin(t*.39f));
            root.localPosition = position;
            root.localRotation = Rot(-4.3f*Mathf.Cos(t*.39f),angle*Mathf.Rad2Deg-90,-24-15*Mathf.Sin(t*.47f));
            Flap(time,t);
        }

        public void Follow(Hero traveler, float time, float dt, bool visible)
        {
            if (traveler.Moving || !visible) idle = 0;
            else idle += dt;
            float approach = Mathf.SmoothStep(0,1,(idle-.64f)/1.69f);
            Vector3 start = traveler.Head;
            Vector3 side = Vector3.Cross(Vector3.up,traveler.Facing);
            // Fit the wings in narrow windows without nudging the body over the reticle.
            float reach = Mathf.Clamp(2.16f/(Screen.width/(float)Screen.height *
                Mathf.Tan(traveler.FieldOfView*Mathf.Deg2Rad*.5f)),2.39f,3.29f);
            float forward = traveler.Third ? .24f+.76f*approach : Mathf.Lerp(-.81f,reach,approach);
            var delta = side*(-1.36f+.137f*Mathf.Sin(time*1.73f)) + traveler.Facing*forward +
                Y(.18f+.192f*Mathf.Cos(time*2.69f));
            if (visible && Physics.SphereCast(start,.43f,delta.normalized,out var obstruction,
                delta.magnitude,Hero.SceneryMask,QueryTriggerInteraction.Ignore))
            {
                delta = delta.normalized*Mathf.Max(0,obstruction.distance-.076f);
                visible = delta.sqrMagnitude > .81f;
            }
            if (!visible)
            {
                if (root.gameObject.activeSelf) root.gameObject.SetActive(false);
                return;
            }
            var desired = start+delta;
            if (!root.gameObject.activeSelf || (desired-root.position).sqrMagnitude > 49)
            {
                root.gameObject.SetActive(true);
                root.position = desired;
                root.localScale = Vector3.zero;
                flightVelocity = Vector3.zero;
            }
            root.position = Vector3.SmoothDamp(root.position,desired,ref flightVelocity,.173f,17,dt);
            if (Physics.CheckSphere(root.position,.24f,Hero.SceneryMask,QueryTriggerInteraction.Ignore))
                root.position = desired;
            var ray = traveler.Ray;
            Vector3 relative = root.position-ray.origin;
            bool clear = relative.sqrMagnitude > .83f && Vector3.Dot(relative.normalized,ray.direction) < .937f;
            var size = clear ? Vector3.one*followingScale : Vector3.zero;
            root.localScale = Vector3.MoveTowards(root.localScale,size,dt*.98f);
            var facing = Vector3.Slerp(traveler.Facing,-delta.normalized,approach);
            var roll = Mathf.Clamp(-Vector3.Dot(side,flightVelocity)*3.5f,-27,27)+Mathf.Sin(time*2.9f)*7;
            var attitude = Quaternion.LookRotation(facing)*Rot(-4*Mathf.Cos(time*2.69f),0,roll);
            root.rotation = Quaternion.Slerp(root.rotation,attitude,1-Mathf.Exp(-dt*8));
            Flap(time,time*2.17f);
        }

        private void Flap(float time, float t)
        {
            if (time-lastPose < 1/36f) return;
            lastPose = time;
            Draw(t);
            fins.Write(mesh);
        }
    }
}
