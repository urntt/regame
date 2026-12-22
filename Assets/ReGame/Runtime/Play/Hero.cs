using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Physical motion and eye pose. Alternate cameras share the same motor, yaw and actions.</summary>
    internal sealed class Hero
    {
        public const int SceneryMask = 1 << 0;
        private readonly Camera eyes;
        private readonly Palette paint;
        private readonly Transform pivot;
        private readonly CharacterController motor;
        private Transform body, leftFoot, rightFoot, leftArm, rightArm, weapon, hand;
        private float stride, air, grace, jumpBuffer, sprint, boom, swipe, swipeLength, impact, sway;
        private Vector3 planar, dashDir;
        private bool heavy;
        private int stroke;
        private Tool shown;
        private int armor = -1, sword = -1;
        private Finish sail;
        public float Yaw, Pitch;
        public float Sensitivity = 0.115f;
        public float FieldOfView = 68;
        public float Motion = 1;
        public bool LeftShoulder;
        public bool Third;
        public bool Moving => planar.sqrMagnitude > 0.42f && Grounded;
        public bool Grounded => motor.isGrounded;
        public bool Dodging => DashTime > 0;
        public bool Jumped { get; private set; }
        public bool Dodged { get; private set; }
        public bool Stepped { get; private set; }
        public float Stamina { get; private set; } = 100;
        public float DashTime { get; private set; }
        public float DodgeCooldown { get; private set; }
        public Vector3 Position => pivot.position;
        public Vector3 Head => Position + Y(1.59f);
        public Vector3 Facing => Turn(Yaw) * Vector3.forward;
        public Ray Ray => new Ray(eyes.transform.position, eyes.transform.forward);

        public Hero(Transform root, Camera eyes, Palette paint)
        {
            this.eyes = eyes;
            this.paint = paint;
            pivot = Node(root, "Traveler");
            pivot.gameObject.layer = 2;
            motor = pivot.gameObject.AddComponent<CharacterController>();
            motor.height = 1.80f;
            motor.radius = 0.345f;
            motor.center = Y(0.915f);
            motor.skinWidth = 0.03f;
            motor.minMoveDistance = 0;
            motor.stepOffset = 0.34f;
            motor.slopeLimit = 49;
            Dress(0);
            Equip(Tool.Sword,0);
        }

        public void Dress(int tier, Finish style = Finish.Hearth)
        {
            if (tier == armor && sail == style) return;
            bool newSleeves = tier != armor;
            armor = tier;
            sail = style;
            if (body)
            {
                body.gameObject.SetActive(false);
                Object.Destroy(body.gameObject);
            }
            var m = new MeshDraft();
            Outfit.Explorer(m, Teal, tier, sail: sail);
            body = m.Spawn(pivot, "Pathfinder", paint.Surface);
            for (int i = -1; i <= 1; i += 2)
            {
                m = new MeshDraft();
                Outfit.Leg(m);
                Transform boot = m.Spawn(body, "Boot", paint.Surface);
                boot.localPosition = V(i * 0.125f,0.865f,0);
                m = new MeshDraft();
                Outfit.Sleeve(m, Teal, tier);
                Transform sleeve = m.Spawn(body, "Arm", paint.Surface);
                sleeve.localPosition = V(i * 0.272f,1.262f,0);
                if (i == -1) { leftFoot = boot; leftArm = sleeve; }
                else { rightFoot = boot; rightArm = sleeve; }
            }
            if (weapon)
            {
                weapon.SetParent(rightArm, false);
                weapon.localPosition = V(0,-0.615f,0.17f);
                if (newSleeves) ReplaceHand();
            }
        }

        public void Equip(Tool tool, int blade)
        {
            if (tool == shown && blade == sword) return;
            shown = tool;
            sword = blade;
            if (weapon)
            {
                weapon.gameObject.SetActive(false);
                Object.Destroy(weapon.gameObject);
            }
            var m = new MeshDraft();
            Outfit.Blade(m, tool, blade);
            weapon = m.Spawn(rightArm, "Weapon", paint.Surface);
            weapon.localPosition = V(0,-0.615f,0.17f);
            weapon.localRotation = Rot(53,-8,-12);
            ReplaceHand();
        }

        private void ReplaceHand()
        {
            if (hand)
            {
                hand.gameObject.SetActive(false);
                Object.Destroy(hand.gameObject);
            }
            var m = new MeshDraft();
            Outfit.Glove(m,armor);
            m.Push(Vector3.zero, Rot(32,-4,-14));
            Outfit.Blade(m, shown, sword);
            m.Pop();
            hand = m.Spawn(eyes.transform, "First person", paint.Surface, false, false);
            hand.localScale = Vector3.one * 0.245f;
            hand.gameObject.SetActive(!body.gameObject.activeSelf);
        }

        public void Warp(Vector3 ground, float yaw = 0, float pitch = 6) => Reposition(ground+Y(.18f),yaw,pitch);

        public void Reposition(Vector3 feet, float yaw, float pitch)
        {
            motor.enabled = false;
            pivot.position = feet;
            motor.enabled = true;
            Yaw = yaw;
            Pitch = pitch;
            pivot.rotation = Turn(yaw);
            planar = Vector3.zero;
            air = -1;
            swipe = impact = DashTime = DodgeCooldown = jumpBuffer = 0;
            boom = 4.15f;
            Stamina = 100;
            Physics.SyncTransforms();
            Pose(0);
        }

        public void Display(bool show)
        {
            pivot.gameObject.SetActive(show);
            hand.gameObject.SetActive(show && !Third);
        }

        public void Strike(bool power, int stage = 1)
        {
            heavy = power;
            stroke = stage;
            swipeLength = power ? .535f : stage == 3 ? .5f : .345f;
            swipe = swipeLength;
        }

        public void Kick(float strength) => impact = Mathf.Max(impact, strength);

        public void Push(Vector3 delta)
        {
            motor.Move(delta - Y(.004f));
            Pose(0);
        }

        public void Step(PlayerInput cmd, float dt)
        {
            if (cmd.ChangeView) Third = !Third;
            Yaw += Mathf.Clamp(cmd.Look.x * Sensitivity, -80, 80);
            Pitch = Mathf.Clamp(Pitch - Mathf.Clamp(cmd.Look.y * Sensitivity, -70, 70), -84, 85);
            pivot.rotation = Turn(Yaw);
            Vector3 move = pivot.rotation * V(cmd.Move.x, 0, cmd.Move.y);
            grace = Grounded ? 0.115f : grace - dt;
            jumpBuffer = cmd.Jump ? 0.135f : jumpBuffer - dt;
            DashTime = Mathf.Max(0, DashTime - dt);
            DodgeCooldown = Mathf.Max(0,DodgeCooldown - dt);
            Jumped = Dodged = Stepped = false;
            if (cmd.Dodge && DodgeCooldown <= 0 && Stamina >= 25)
            {
                DashTime = Combat.DodgeDuration;
                DodgeCooldown = Combat.DodgeCooldown;
                dashDir = move.sqrMagnitude > 0.1f ? move.normalized : -Facing;
                Stamina -= 25;
                Dodged = true;
            }

            if (jumpBuffer > 0 && grace > 0 && !Dodging)
            {
                air = 7.8f;
                Jumped = true;
                jumpBuffer = grace = 0;
            }
            else if (Grounded && air < 0) air = -2.2f;
            air = Mathf.Max(-43, air - 22.5f * dt);
            bool running = cmd.Run && cmd.Move.sqrMagnitude > 0.24f && !Dodging;
            sprint = Mathf.MoveTowards(sprint, running ? 1 : 0, dt * 7.5f);
            if (DodgeCooldown < 0.29f) Stamina = Mathf.Min(100, Stamina + 24 * dt);
            float speed = running ? 7.65f : 4.88f;
            planar = Vector3.MoveTowards(planar, move * speed, (Grounded ? 46 : 22) * dt);
            var v = Dodging ? dashDir * (12 + DashTime * 20) : planar;
            var flags = motor.Move((v + Y(air)) * dt);
            if ((flags & CollisionFlags.Above) != 0 && air > 0) air = 0;
            float old = stride;
            if (Moving) stride += planar.magnitude * dt * 2.16f;
            Stepped = Mathf.FloorToInt(old / Mathf.PI) != Mathf.FloorToInt(stride / Mathf.PI);
            sway = Mathf.MoveTowards(sway, Moving ? 1f : 0, dt * 7);
            swipe = Mathf.Max(0, swipe - dt);
            impact = Mathf.Max(0, impact - dt * 4f);
            Pose(dt);
        }

        public void Portrait(bool visible)
        {
            if (visible != body.gameObject.activeSelf)
            {
                body.gameObject.SetActive(visible);
                if (visible) AnimateBody();
            }
            if (hand.gameObject.activeSelf) hand.gameObject.SetActive(false);
        }

        private void AnimateBody()
        {
            float gait = Mathf.Sin(stride)*sway;
            float progress = Progress;
            float cut = Cut;
            float reverse = stroke == 2 ? -1 : 1;
            float finish = stroke == 3 ? cut : 0;
            float leg = Grounded ? gait * 35 : -22;
            leftFoot.localRotation = Rot(leg,0,0);
            rightFoot.localRotation = Rot(-leg,0,0);
            leftArm.localRotation = Rot(-leg*.62f+cut*22,0,6+cut*16);
            rightArm.localRotation = Rot(-21+leg*.46f-cut*73-finish*9,
                reverse*cut*(progress*130-41),-8+reverse*cut*29-finish*42);
            body.localPosition = Y(Mathf.Abs(gait) * 0.062f - DashTime * 0.47f);
            body.localRotation = Rot(DashTime*65+sprint*6+finish*15,-cut*reverse*39,-DashTime*26+cut*reverse*6);
        }

        private float Progress => swipe <= 0 ? 1 : 1f-swipe/swipeLength;
        private float Cut => swipe <= 0 ? 0 : Mathf.Sin(Mathf.PI*Mathf.Pow(Progress,.71f));

        public void Pose(float dt, bool hideTool = false)
        {
            float gait = Mathf.Sin(stride) * sway;
            float bob = Mathf.Sin(Time.time * 2.45f) * 0.003f + Mathf.Cos(stride * 2) * sway * 0.024f;
            float cut = Cut;
            float reverse = stroke == 2 ? -1 : 1;
            float finish = stroke == 3 ? cut : 0;
            float roll = Motion * (impact * 1.8f + DashTime * 11 + gait * 0.49f - reverse*cut*1.7f);
            Vector3 eye = Head + Y(Motion * (bob - DashTime * 0.61f + impact * 0.046f));
            var aim = Rot(Pitch - impact * 2.5f * Motion, Yaw, roll);
            if (Third)
            {
                float target = 4.15f;
                Vector3 offset = aim * V(LeftShoulder ? -.57f : .57f,.70f,-4.02f);
                if (Physics.SphereCast(eye, 0.205f, offset.normalized, out var hit, target,
                    SceneryMask, QueryTriggerInteraction.Ignore))
                {
                    target = Mathf.Max(0,hit.distance - 0.065f);
                }
                boom = Mathf.Min(target, boom + 9 * dt);
                eye += offset.normalized * boom;
            }
            eyes.transform.SetPositionAndRotation(eye,aim);
            eyes.fieldOfView = FieldOfView + Motion * (sprint * 4 + DashTime * 28);
            bool showBody = Third && boom > 0.68f;
            if (showBody != body.gameObject.activeSelf) body.gameObject.SetActive(showBody);
            bool showHand = !showBody && !hideTool;
            if (showHand != hand.gameObject.activeSelf) hand.gameObject.SetActive(showHand);
            if (showBody) AnimateBody();
            if (!showHand) return;
            float t = Mathf.Tan(eyes.fieldOfView * Mathf.Deg2Rad / 2);
            float swing = cut * (heavy ? 1.54f : stroke == 2 ? .79f : stroke == 3 ? 1.31f : 1f);
            float offsetX = Mathf.Min(1.78f,eyes.aspect) * 0.58f;
            float lift = stroke == 2 ? cut*.067f : finish*.022f;
            hand.localPosition = V(t * 0.198f * (offsetX - swing * 1.14f) + gait * Motion * 0.008f,
                -t*(.159f+cut*.024f-lift)+bob*.32f*Motion,.202f+.1f*cut+finish*.061f);
            hand.localRotation = Rot(12+54*cut+6*sprint+finish*15,
                -7-39*swing*reverse,-6+74*swing*reverse+gait*3-finish*39);
        }
    }
}
