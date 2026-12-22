using System;

namespace ReGame.Core
{
    public enum HazardShape { Channels, Vents, Surge, Wheel }

    /// <summary>Immutable warning. Both the renderer and the hit test use this snapshot until impact.</summary>
    public readonly struct TideHazard
    {
        public const float HalfSpan = 19;
        public const float ChannelGap = 9.5f;
        public const float VentRing = 5.62f;
        public const int Vents = 5;
        public readonly HazardShape Shape;
        public readonly Telegraph Area;
        public readonly float X, Z, Yaw;

        private TideHazard(HazardShape shape, Telegraph area, float x, float z, float yaw)
        {
            Shape = shape;
            Area = area;
            X = x;
            Z = z;
            Yaw = yaw;
        }

        public static TideHazard Prepare(TideRoom room, int turn, float x, float z)
        {
            bool alternate = turn%2 == 1;
            switch (room)
            {
                case TideRoom.Sluice:
                    return new TideHazard(HazardShape.Channels,new Telegraph(1.62f,1.93f,2.56f,24),0,0,alternate ? 90 : 0);
                case TideRoom.Reef:
                    return new TideHazard(HazardShape.Surge,alternate ? new Telegraph(1.91f,HalfSpan,2.83f,27,inner:9.62f) :
                        new Telegraph(1.78f,7.21f,2.83f,27),0,0,0);
                case TideRoom.Spindle:
                    return new TideHazard(HazardShape.Wheel,
                        new Telegraph(1.41f,HalfSpan,2.23f,31,inner:1.37f,sectors:4,halfAngle:18),0,0,(turn*37)%90);
                default:
                    bool boss = room == TideRoom.Nest;
                    return new TideHazard(HazardShape.Vents,boss ? new Telegraph(1.93f,2.67f,5.63f,34) :
                        new Telegraph(1.56f,2.47f,2.46f,27),x,z,(turn*31)%90);
            }
        }

        public void Vent(int i, out float x, out float z)
        {
            if (i == 0) { x = X; z = Z; return; }
            double angle = (Yaw+360d*(i-1)/(Vents-1))*Math.PI/180d;
            x = X+VentRing*(float)Math.Sin(angle);
            z = Z+VentRing*(float)Math.Cos(angle);
        }

        public bool Covers(float x, float z)
        {
            switch (Shape)
            {
                case HazardShape.Channels:
                    float lateral = Math.Abs(Yaw == 0 ? x : z), along = Math.Abs(Yaw == 0 ? z : x);
                    return along <= HalfSpan && (lateral <= Area.Radius || Math.Abs(lateral-ChannelGap) <= Area.Radius);
                case HazardShape.Vents:
                    for (int i = 0; i < Vents; i++)
                    {
                        Vent(i,out float a,out float b);
                        if ((a-x)*(a-x)+(b-z)*(b-z) <= Area.Radius*Area.Radius) return true;
                    }
                    return false;
                default:
                    float direction = (float)(Math.Atan2(x,z)*(180/Math.PI))-Yaw;
                    return Area.Covers((float)Math.Sqrt(x*x+z*z),direction);
            }
        }
    }

    /// <summary>Advances on the combat clock. One tick may emit at most one impact, with the rest interval preserved.</summary>
    public sealed class TideMechanism
    {
        private const float FirstDelay = 2.44f;
        private float wait = FirstDelay;
        private int turn;
        public bool Charging { get; private set; }
        public TideHazard Pending { get; private set; }
        public float Remaining => Charging ? wait : 0;
        public float Charge => Charging ? 1-wait/Pending.Area.Delay : 0;

        public void Reset()
        {
            wait = FirstDelay;
            Charging = false;
            turn = 0;
            Pending = default;
        }

        /// <summary>Returns true only on the impact tick. Pending keeps that exact footprint until the next warning.</summary>
        public bool Tick(float dt, TideRoom room, float x, float z)
        {
            if (!(dt > 0) || float.IsInfinity(dt)) return false;
            wait -= dt;
            if (wait > 0) return false;
            if (!Charging)
            {
                Pending = TideHazard.Prepare(room,turn++,x,z);
                wait = Pending.Area.Delay;
                Charging = true;
                return false;
            }
            Charging = false;
            wait = Pending.Area.Rest;
            return true;
        }
    }
}
