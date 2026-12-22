using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed partial class Level
    {
        public Transform School { get; private set; }
        public Vector3 SchoolTarget => School.position+Y(1.48f);
        private Transform windsock;

        private void FlightSchool()
        {
            School = Node(Root,"Flight school",V(-22.65f,.108f,-.538f));
            Box(School,V(0,.53f,-.08f),V(3.43f,1.07f,1.19f));
            var m = new MeshDraft(12500);
            for (int i = -1; i <= 1; i+=2)
            {
                Vector3 p = V(i*1.384f,0,-.211f);
                m.Pipe(p,p+Y(1.99f),.092f,Bark);
                m.Pipe(p+Y(.42f),p+Y(.581f),.116f,Brass);
                m.Pipe(p+Y(1.287f),p+Y(1.425f),.108f,Gold);
                m.Block(V(i*.91f,.45f,0),V(1.4f,.9f,.84f),Oak);
                for (int j = 0; j < 4; j++)
                    m.Block(V(i*.91f,.13f+j*.224f,.43f),V(1.396f,.208f,.057f),j%2==1 ? Pine : Oak);
                m.Block(V(i*.91f,.48f,.473f),V(1.521f,.084f,.054f),Bark,Rot(0,0,i*25));
            }
            m.Block(Y(.89f),V(3.53f,.129f,1.164f),Walnut);
            m.Block(Y(.97f),V(3.59f,.067f,1.245f),Pine);
            m.Block(V(0,.573f,.507f),V(1.21f,.858f,.172f),Teal);
            m.Ring(V(0,.624f,.612f),Vector3.forward,.301f,.029f,Gold);
            for (int i = 0; i < 4; i++)
            {
                m.Push(V(0,.624f,.614f),Rot(0,0,i*90));
                m.Tri(V(-.118f,0,0),V(.118f,0,0),Y(.344f),Cream,Vector3.forward);
                m.Pop();
            }
            m.Push(V(0,2.18f,.012f),Rot(-63,0,0),.597f);
            SkySail.Wings(m,Finish.Hearth);
            m.Pop();
            m.Pipe(V(-1.64f,0,-.59f),V(-1.64f,4.13f,-.59f),.063f,Bark);
            m.Gem(V(-1.64f,4.14f,-.59f),V(.109f,.169f,.109f),Gold);
            m.Spawn(School,"Wing rack",paint.Surface);
            var sock = new MeshDraft();
            for (int i = 0; i < 6; i++)
            {
                Vector3 Point(int n) => V(-.276f*n,-.011f*n*n,0);
                sock.Cone(Point(i),Point(i+1),.247f-.025f*i,.222f-.025f*i,i%2==0 ? Coral : Paper,9);
            }
            sock.Pipe(V(-.021f,0,0),V(.028f,0,0),.265f,Brass,9);
            windsock = sock.Spawn(School,"Windsock",paint.Surface,false,false);
            windsock.localPosition = V(-1.64f,3.78f,-.59f);
        }
    }
}
