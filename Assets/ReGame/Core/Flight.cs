using System;

namespace ReGame.Core
{
    public readonly struct Rudder
    {
        public readonly float Horizontal, Vertical;
        public readonly bool Boost;
        public Rudder(float horizontal, float vertical, bool boost)
        {
            Horizontal = Axis(horizontal);
            Vertical = Axis(vertical);
            Boost = boost;
        }

        private static float Axis(float a) => float.IsNaN(a) ? 0 : Math.Min(1,Math.Max(-1,a));
    }

    /// <summary>One flight in a channel of steady lift. Local Z is distance along the channel.
    /// Time, movement, scoring and charge share a 120 Hz clock, independent of the render frame.</summary>
    public sealed class Flight
    {
        private const int Frequency = 120;
        private const float Step = 1f/Frequency;
        private const float YawResponse = 5.6f;
        private const float PitchResponse = 5.2f;
        public const float MaxSide = 16f;
        public const float MaxClimb = 12f;
        public const float FullCharge = 6f;
        private const float CenterCharge = 1.82f;
        private const float RimCharge = .82f;

        private double pending;
        private int ticks;
        private float x, y, side, climb;
        public readonly FlightCourse Course;
        public float X => x;
        public float Y => y;
        public float Side => side;
        public float Climb => climb;
        public float Depth { get; private set; }
        public float Speed { get; private set; } = FlightCourse.Cruise;
        public float Charge { get; private set; } = FullCharge*.62f;
        public bool Accelerating { get; private set; }
        public int Passed { get; private set; }
        public int Hits { get; private set; }
        public int Centers { get; private set; }
        public int Chain { get; private set; }
        public int Longest { get; private set; }
        public int Misses => Passed-Hits;
        public int Time => (ticks*100+Frequency/2)/Frequency;
        public int Total => Time+Misses*FlightCourse.MissCost;
        public Crossing Last { get; private set; }
        public bool Finished => Passed == Course.Length;
        public Medal Award => Finished ? Course.Award(Hits,Total) : Medal.None;
        public bool Recorded { get; internal set; }

        public Flight(SkyRoute route) => Course = FlightCourse.For(route);

        /// <summary>Advance with one sample of the controls. Long stalls contribute at most a quarter second.</summary>
        public void Advance(Rudder rudder, double seconds)
        {
            if (Finished || !(seconds > 0) || double.IsInfinity(seconds)) return;
            pending += Math.Min(.25,seconds)*Frequency;
            while (pending >= 1-1e-9 && !Finished)
            {
                pending -= 1;
                Move(rudder);
            }
        }

        private static void Bound(ref float position, ref float velocity, float middle, float radius)
        {
            float delta = position-middle;
            if (Math.Abs(delta) <= radius) return;
            position = middle+Math.Sign(delta)*radius;
            if (velocity*delta > 0) velocity = 0;
        }

        private void Move(Rudder rudder)
        {
            ticks++;
            Accelerating = rudder.Boost && Charge > 0;
            if (Accelerating) Charge = Math.Max(0,Charge-Step);
            float target = Accelerating ? FlightCourse.BoostSpeed : FlightCourse.Cruise;
            Speed += (target-Speed)*Step*4;
            float oldX = x, oldY = y, oldDepth = Depth;
            side += (rudder.Horizontal*MaxSide-side)*Step*YawResponse;
            climb += (rudder.Vertical*MaxClimb-climb)*Step*PitchResponse;
            x += side*Step;
            y += climb*Step;
            Depth += Speed*Step;
            Course.Center(Depth,out float cx,out float cy);
            Bound(ref x,ref side,cx,FlightCourse.HalfWidth);
            Bound(ref y,ref climb,cy,FlightCourse.HalfHeight);

            var hoop = Course.Hoops[Passed];
            if (Depth < hoop.Depth) return;
            float t = (hoop.Depth-oldDepth)/(Depth-oldDepth);
            Last = hoop.Judge(oldX+t*(x-oldX),oldY+t*(y-oldY));
            Passed++;
            if (Finished) Depth = Course.Distance;
            if (Last == Crossing.Missed)
            {
                Chain = 0;
                return;
            }
            Chain++;
            Hits++;
            Longest = Math.Max(Longest,Chain);
            if (Last == Crossing.Center) Centers++;
            Charge = Math.Min(FullCharge,Charge+(Last == Crossing.Center ? CenterCharge : RimCharge));
        }
    }

    [Serializable]
    public struct FlightRecord
    {
        public Medal Medal;
        public int Best, MostHits;
        internal bool Valid(FlightCourse course)
        {
            if (Medal == Medal.None) return Best == 0 && MostHits == 0;
            if ((uint)Medal > (uint)Medal.Gold || MostHits < course.BronzeHits || MostHits > course.Length) return false;
            int fastest = (int)(course.Distance/FlightCourse.BoostSpeed*100)+
                (course.Length-MostHits)*FlightCourse.MissCost;
            int slowest = (int)Math.Ceiling(course.Distance/FlightCourse.Cruise*100)+
                (course.Length-course.BronzeHits)*FlightCourse.MissCost+2;
            // The fastest time and the most hoops may be from different runs.
            return Best >= fastest && Best <= slowest && Medal <= course.Award(MostHits,Best);
        }
    }

    public sealed partial class Adventure
    {
        public Finish Sail => data.Sail;
        public int PilotRank => data.PilotRank;
        public FlightRecord Record(SkyRoute route) => data.Flights[(int)route];

        /// <summary>Record an actual completed run once. A practice flight cannot erase a better result.</summary>
        public Result Land(Flight run)
        {
            if (run == null || !run.Finished || run.Recorded) return Result.Invalid;
            if (!Visited(Region.Harbor)) return Result.Locked;
            run.Recorded = true;
            Medal medal = run.Award;
            if (medal == Medal.None) return Result.Ok;
            int i = (int)run.Course.Route;
            var record = data.Flights[i];
            if (medal <= record.Medal && record.Best <= run.Total && record.MostHits >= run.Hits) return Result.Ok;
            if (medal > record.Medal) record.Medal = medal;
            record.MostHits = Math.Max(record.MostHits,run.Hits);
            if (record.Best == 0 || run.Total < record.Best) record.Best = run.Total;
            data.Flights[i] = record;
            Revision++;
            return Result.Ok;
        }

        public Result ChooseSail(Finish style)
        {
            if ((uint)style >= Rules.Finishes.Count) return Result.Invalid;
            if (PilotRank < FlightCourse.RequiredRank(style)) return Result.Locked;
            if (Sail != style)
            {
                data.Sail = style;
                Revision++;
            }
            return Result.Ok;
        }
    }
}
