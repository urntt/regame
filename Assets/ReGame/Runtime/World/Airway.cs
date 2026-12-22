using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>One temporary scene per course. Retries reuse all native objects.</summary>
    internal sealed class Airway
    {
        private const float Elevation = 78;
        private readonly Transform pilot, controls;
        private readonly FlightRings rings;
        private readonly Wake wake;
        private readonly Skerries scenery;
        public readonly Transform Root;
        public readonly FlightCourse Course;

        public Airway(Transform parent, Palette paint, FlightCourse course, Finish style, int armor)
        {
            Course = course;
            Root = Node(parent,"Course / "+course.Route,Y(Elevation));
            pilot = SkySail.Pilot(Root,paint,style,armor);
            controls = SkySail.Cockpit(Root,paint,style);
            controls.gameObject.SetActive(false);
            rings = new FlightRings(Root,paint);
            wake = new Wake(Root,paint,SkySail.Silk(style));
            scenery = new Skerries(Root,paint,course);
        }

        public void Reset()
        {
            rings.Reset();
            wake.Clear();
        }

        public Vector3 Next(Flight run)
        {
            Hoop hoop = Course.Hoops[Mathf.Min(Course.Length-1,run.Passed)];
            return Root.position+V(hoop.X,hoop.Y,hoop.Depth);
        }

        public Vector3 Position(Flight run) => Root.position+V(run.X,run.Y,run.Depth);

        public void Pose(Flight run, Camera eyes, float fieldOfView, float motion, bool first, float warmup)
        {
            Vector3 point = Position(run);
            float turn = run.Side/Flight.MaxSide;
            float climb = run.Climb/Flight.MaxClimb;
            float rush = Mathf.InverseLerp(FlightCourse.Cruise,FlightCourse.BoostSpeed,run.Speed);
            float time = run.Time*.01f+warmup;
            float roll = -turn*29f;
            pilot.SetPositionAndRotation(point,Rot(-climb*14f,turn*14f,roll));
            if (pilot.gameObject.activeSelf == first)
            {
                pilot.gameObject.SetActive(!first);
                controls.gameObject.SetActive(first);
            }
            // Leave room to read a descending gate above a banked wing. A narrower FOV
            // needs a longer boom to keep the pilot's boots in the frame.
            float fov = Mathf.Clamp(fieldOfView,59,83);
            float zoom = Mathf.Max(1,.676f/Mathf.Tan(fov*Mathf.Deg2Rad*.5f));
            Vector3 eye = first ? point : point+V(0,4.642f,-10.19f*zoom);
            float lean = roll*motion*(first ? .17f : .091f);
            var aim = Rot(first ? 0 : 5.21f,0,lean);
            eyes.transform.SetPositionAndRotation(eye,aim);
            eyes.fieldOfView = fov+motion*5.35f*rush;
            if (first)
            {
                controls.SetPositionAndRotation(eye,aim*Rot(-climb*3,0,turn*-9f));
                float ratio = Mathf.Tan(eyes.fieldOfView*Mathf.Deg2Rad*.5f)/.66f;
                controls.localScale = V(ratio,ratio,1);
            }
            rings.Step(Course,run.Passed,time);
            scenery.Step(time);
            wake.Step(pilot,run,rush,first);
        }
    }
}
