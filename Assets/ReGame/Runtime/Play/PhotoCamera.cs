using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Detached camera for a paused game. All movement stays relative to the original traveler.</summary>
    internal sealed class PhotoCamera
    {
        public const float Range = 26, MinFov = 22, MaxFov = 91;
        private readonly Vector3 start;
        private readonly float initialYaw, initialPitch, initialFov;
        private Vector3 position;
        private float yaw, pitch;
        public bool Grid { get; private set; }
        public bool Traveler { get; private set; }
        public bool Hidden { get; private set; }
        public float Fov { get; private set; }
        public int Light { get; private set; }

        public PhotoCamera(Hero hero, Camera camera)
        {
            start = camera.transform.position;
            initialYaw = hero.Yaw;
            initialPitch = hero.Pitch;
            initialFov = Mathf.Clamp(hero.FieldOfView,MinFov,MaxFov);
            Reset();
        }

        private void Reset()
        {
            position = start;
            yaw = initialYaw;
            pitch = initialPitch;
            Fov = initialFov;
            Traveler = true;
            Grid = Hidden = false;
            Light = -1;
        }

        public void Step(PlayerInput frame, float dt, Hero hero, bool home)
        {
            if (frame.Rotate) { Reset(); return; }
            if (frame.Hide) Hidden = !Hidden;
            if (frame.ChangeView) Traveler = !Traveler;
            if (frame.BuildPage) Grid = !Grid;
            if (frame.Track && home) Light = Light == 2 ? -1 : Light+1;
            Fov = Mathf.Clamp(Fov-frame.Scroll*3,MinFov,MaxFov);
            float look = hero.Sensitivity*Fov/82;
            yaw += frame.Look.x*look;
            pitch = Mathf.Clamp(pitch-frame.Look.y*look,-88,88);
            var direction = Turn(yaw)*V(frame.Move.x,frame.Lift,frame.Move.y);
            float speed = frame.Run ? 11.5f : 3.74f;
            Vector3 desired = position+Vector3.ClampMagnitude(direction,1)*(speed*dt);
            desired = hero.Head+Vector3.ClampMagnitude(desired-hero.Head,Range);
            var delta = desired-position;
            if (delta.sqrMagnitude < .0000001f) return;
            // Slide at walls, keeping the camera near plane outside the geometry.
            const float radius = .156f;
            for (int i = 0; i < 3 && delta.sqrMagnitude > .0000001f; i++)
            {
                var dir = delta.normalized;
                if (!Physics.SphereCast(position,radius,dir,out var hit,delta.magnitude,
                    Hero.SceneryMask,QueryTriggerInteraction.Ignore))
                {
                    position += delta;
                    break;
                }
                Vector3 advance = dir*Mathf.Max(0,hit.distance-.013f);
                position += advance;
                delta = Vector3.ProjectOnPlane(delta-advance,hit.normal);
            }
            position = hero.Head+Vector3.ClampMagnitude(position-hero.Head,Range);
        }

        public void Apply(Hero hero, Camera view)
        {
            var distance = position-hero.Head;
            var nearest = distance-Y(Mathf.Clamp(distance.y,-1.41f,0));
            hero.Portrait(Traveler && nearest.sqrMagnitude > .78f*.78f);
            view.fieldOfView = Fov;
            view.transform.SetPositionAndRotation(position,Rot(pitch,yaw,0));
        }
    }
}
