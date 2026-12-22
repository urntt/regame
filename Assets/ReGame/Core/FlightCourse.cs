using System;
using System.Collections.Generic;

namespace ReGame.Core
{
    public enum SkyRoute { Sunrise, Gorge }
    public enum Medal { None, Bronze, Silver, Gold }
    public enum Crossing { None, Missed, Through, Center }

    /// <summary>A circular target on a plane perpendicular to the course axis. All coordinates in meters.</summary>
    public readonly struct Hoop
    {
        public readonly float X, Y, Depth, Radius;
        public float Inner => Radius*.46f;

        internal Hoop(float x, float y, float depth, float radius)
        {
            X = x;
            Y = y;
            Depth = depth;
            Radius = radius;
        }

        public Crossing Judge(float x, float y)
        {
            float d = (x-X)*(x-X)+(y-Y)*(y-Y);
            if (d <= Inner*Inner) return Crossing.Center;
            return d <= Radius*Radius ? Crossing.Through : Crossing.Missed;
        }
    }

    /// <summary>Course records assume this course geometry and scoring. Preserve the numeric route identifiers.</summary>
    public sealed class FlightCourse
    {
        public const float Cruise = 18f;
        public const float BoostSpeed = 29f;
        public const float HalfWidth = 28f;
        public const float HalfHeight = 19f;
        public const int MissCost = 160;

        private static readonly FlightCourse[] All =
        {
            new FlightCourse(SkyRoute.Sunrise,59,7.35f,
                (0,0), (3,1), (10,4), (17,8), (26,6), (28,1),
                (23,-4), (13,-7), (0,-8), (-14,-4), (-23,3), (-27,11),
                (-23,15), (-10,11), (1,2), (14,-5), (18,-12), (11,-8),
                (-3,2), (-15,9), (-21,10), (-9,6), (0,3), (0,2)),
            new FlightCourse(SkyRoute.Gorge,51,5.8f,
                (0,0), (-8,5), (-21,10), (-29,3), (-22,-7),
                (-4,-12), (14,-8), (28,3), (36,12), (27,18),
                (12,8), (-4,-3), (-11,-13), (1,-21), (17,-18),
                (31,-7), (35,5), (20,14), (3,19), (-14,12),
                (-28,0), (-24,-10), (-8,-16), (8,-9), (4,3),
                (-11,14), (-27,8), (-34,-3), (-21,-12), (-5,-9),
                (11,1), (25,13), (17,19), (3,10), (0,1))
        };

        private static readonly int[] StyleRanks = { 0, 1, 3, 5 };
        public static int RequiredRank(Finish finish) => StyleRanks[(int)finish];
        public static int Count => All.Length;
        public static int MaxRank => Count*(int)Medal.Gold;
        public static FlightCourse For(SkyRoute route) => All[(int)route];
        public readonly SkyRoute Route;
        public readonly IReadOnlyList<Hoop> Hoops;
        public readonly float Gap;
        public int Length => Hoops.Count;
        public float Distance => Gap*Length;
        public int BronzeHits => (Length*55+99)/100;
        public int SilverHits => (Length*80+99)/100;
        public int GoldHits => Length-1;
        // A perfect cruise must qualify even when the finish falls between two simulation steps.
        public int SilverTime => (int)Math.Ceiling(Distance/Cruise)*100;
        public int GoldTime => (int)(Distance*82/Cruise);

        private FlightCourse(SkyRoute route, float gap, float radius, params (int x,int y)[] points)
        {
            Route = route;
            Gap = gap;
            var hoops = new Hoop[points.Length];
            for (int i = 0; i < hoops.Length; i++)
                hoops[i] = new Hoop(points[i].x,points[i].y,gap*(i+1),radius+(i == 0 || i == hoops.Length-1 ? 1 : 0));
            Hoops = Array.AsReadOnly(hoops);
        }

        // The flight boundary and the scenery sample the same reference line. Neither steers toward a hoop.
        public void Center(float depth, out float x, out float y)
        {
            float f = Math.Min(Length,Math.Max(0,depth/Gap));
            int k = Math.Min(Length-1,(int)f);
            var b = Hoops[k];
            var a = k == 0 ? default : Hoops[k-1];
            x = a.X+(b.X-a.X)*(f-k);
            y = a.Y+(b.Y-a.Y)*(f-k);
        }

        public Medal Award(int hits, int adjustedTime)
        {
            if (hits < BronzeHits || hits > Length || adjustedTime < 1) return Medal.None;
            if (hits >= GoldHits && adjustedTime <= GoldTime) return Medal.Gold;
            if (hits >= SilverHits && adjustedTime <= SilverTime) return Medal.Silver;
            return Medal.Bronze;
        }
    }
}
