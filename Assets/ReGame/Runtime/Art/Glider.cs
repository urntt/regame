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
        private static readonly Color32 Azure = C(0x3468ad);
        private static readonly Color32 Blue = C(0x123f66);
        private static readonly Color32 Silk = C(0xffefc9);
        private static readonly Color32 Luminous = C(0x5afff1);

        public Glider(Island land, float phase, float scale)
        {
            this.phase = phase;
            radius = land.Radius+14+phase*1.7f;
            height = 15+phase*.5f+scale*2.93f;
            root = Node(land.Root,"Cloud ray");
            root.localScale = Vector3.one*scale;
            var m = new MeshDraft(2900);
            m.Gem(V(0,.041f,.11f),V(1.62f,.612f,2.59f),Blue,14,8,0);
            m.Gem(V(0,-.207f,.37f),V(1.61f,.52f,2.53f),Silk,13,7,0);
            m.Gem(V(0,.295f,.572f),V(1.54f,.48f,2.13f),Azure,12,6,0);
            m.Push(Y(.758f),Rot(90,0,0));
            m.Ring(Vector3.zero,Vector3.forward,.574f,.122f,Inlay,4);
            m.Pop();
            for (int side = -1; side <= 1; side+=2)
            {
                var eye = V(side*1.274f,.123f,1.572f);
                m.Gem(eye,V(.257f,.198f,.256f),Ink,8,4,0);
                m.Glow = .674f;
                m.Gem(eye+V(side*.112f,.01f,.111f),V(.167f,.149f,.179f),Luminous,8,4,0);
                m.Glow = 0;
                var lip = V(side*.933f,-.16f,1.895f);
                var horn = V(side*1.36f,.224f,3.43f);
                m.Cone(lip,horn,.431f,.074f,Silk,7);
                m.Cone(lip*.39f+horn*.61f,horn+Vector3.forward*.071f,.246f,0,Gold,7);
                m.Tri(V(0,0,-1.76f),V(0,0,.68f),V(side*.318f,1.78f,-2.32f),Blue,V(side,.42f,0));
                m.Tri(V(0,.444f,-1.854f),V(0,0,.67f),V(side*.318f,1.78f,-2.32f),Teal,Y(1));
            }
            m.Spawn(root,"Body",land.Paint.Surface,false,false);
            Draw(0);
            var wings = fins.Spawn(root,"Wings and ribbons",land.Paint.Surface,false,false);
            mesh = wings.GetComponent<MeshFilter>().sharedMesh;
            mesh.MarkDynamic();
            Move(0);
        }

        private static readonly Color32 Inlay = C(0xffc965);

        private void Draw(float t)
        {
            fins.Clear();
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
            if (time-lastPose < 1/36f) return;
            lastPose = time;
            Draw(t);
            fins.Write(mesh);
        }
    }
}
