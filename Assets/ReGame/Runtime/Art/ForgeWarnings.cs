using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class ForgeWarnings
    {
        private static readonly Color32 Dark = C(0x082739,179), Shine = C(0xffe488), Water = C(0x44f9ff);
        private static Vector3 Plate(int i) => V(TideRun.PlateX(i),.142f,TideRun.PlateZ(i));

        public static void Plates(MeshDraft m, TideRun run)
        {
            for (int i = 0; i < TideRun.Seals; i++)
            {
                const float r = TideRun.SealRadius;
                var center = Plate(i);
                bool active = run.Charged(i);
                var tint = active ? Shine : Water;
                m.Ring(center,Y(1),r,r,Dark,56);
                m.Ring(center+Y(.015f),Y(1),r,.126f,tint,56);
                m.Ring(center+Y(.017f),Y(1),r-.251f,.051f,tint,56);
                m.Ring(center+Y(.012f),Y(1),1.266f,.13f,tint,4);
                m.Ring(center+Y(.02f),Y(1),.722f,active ? .72f : .163f,tint,4);
                if (run.ChargingIndex == i)
                    m.Ring(center+Y(.058f),Y(1),r-.127f,.36f,Cream,48,0,run.SealCharge*2*Mathf.PI);
                if (!active)
                {
                    m.Pipe(center,center+Y(5.26f),.11f,C(0x4fffff,75));
                    m.Gem(center+Y(2.331f),V(.29f,.547f,.29f),Aqua,5,2,0);
                }
            }
        }

        public static void Mark(MeshDraft m, TideHazard move, float t)
        {
            Color32 edge = t > .78f ? C(0xffda5e) : C(0xff7241);
            Color32 fill = C(0xf94615,(byte)(67+t*88));
            float radius = move.Area.Radius;
            switch (move.Shape)
            {
                case HazardShape.Channels:
                    m.Push(Y(.087f),Turn(move.Yaw));
                    for (int i = -1; i <= 1; i++)
                    {
                        m.Push(V(TideHazard.ChannelGap*i,0,0));
                        const float span = TideHazard.HalfSpan;
                        m.Quad(V(-radius,0,-span),V(radius,0,-span),V(radius,0,span),V(-radius,0,span),fill);
                        for (int j = -1; j <= 1; j+=2)
                        {
                            m.Block(V(j*(radius-.063f),.014f,0),V(.126f,.03f,2*span),edge);
                            m.Block(V(j*t*(radius-.114f),.028f,0),V(.105f,.014f,2*span),Cream);
                        }
                        m.Pop();
                    }
                    m.Pop();
                    break;
                case HazardShape.Vents:
                    for (int i = 0; i < TideHazard.Vents; i++)
                    {
                        move.Vent(i,out float x,out float z);
                        var p = V(x,.094f,z);
                        m.Ring(p,Y(1),radius,radius,fill,40);
                        m.Ring(p+Y(.017f),Y(1),radius,.143f,edge,40);
                        m.Ring(p+Y(.041f),Y(1),Mathf.Max(.15f,radius*t),.101f,Cream,40);
                        m.Cone(p+Y(3.41f-2.93f*t),p+Y(2.93f-2.77f*t),.192f,0,edge,6);
                    }
                    break;
                default:
                    Warnings.PolarArea(m,Y(.091f),Turn(move.Yaw)*Vector3.forward,move.Area,t,edge,fill);
                    break;
            }
        }

        public static void Impact(Effects fx, TideHazard move)
        {
            var color = move.Shape is HazardShape.Vents or HazardShape.Wheel ? Coral : Aqua;
            if (move.Shape == HazardShape.Vents)
            {
                for (int i = 0; i < TideHazard.Vents; i++)
                {
                    move.Vent(i,out float x,out float z);
                    var p = V(x,.17f,z);
                    fx.Pulse(p,color,move.Area.Radius,.39f);
                    fx.Scatter(p,Gold,14,2.283f,10);
                }
                return;
            }
            if (move.Shape == HazardShape.Surge)
            {
                fx.Pulse(Y(.27f),Aqua,move.Area.Inner > 0 ? move.Area.Inner : move.Area.Radius,.36f);
                fx.Pulse(Y(.47f),Steel,move.Area.Radius,.53f);
            }
            for (int i = 0; i < 32; i++)
            {
                Vector3 p = move.Shape switch
                {
                    HazardShape.Channels => Turn(move.Yaw)*V((i%3-1)*TideHazard.ChannelGap,0,(i/3-5)*3f),
                    HazardShape.Surge => Polar(i*Mathf.PI/16,move.Area.Inner > 0 ? move.Area.Inner+.71f : move.Area.Radius),
                    _ => Turn(move.Yaw+90*(i%4))*V(0,0,(i/4+1)*2)
                };
                fx.Scatter(p+Y(.25f),color,3,1.62f,7);
            }
        }
    }
}
