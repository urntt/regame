using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>A temporary indoor space. The island is inactive until these colliders have been retired.</summary>
    internal sealed class MillGallery
    {
        public readonly Transform Root;
        public static readonly Vector3 Entry = V(0,0,-6.82f);
        public static readonly Vector3 Exit = V(0,1.61f,-11.32f);
        private readonly Transform[] pedestals = new Transform[Passport.All.Count];
        private readonly Transform[] items = new Transform[Passport.All.Count];
        private readonly Transform wheel, fan, backing;
        private readonly Vector4[] lights = new Vector4[8];
        private readonly bool[] earned = new bool[Passport.All.Count];
        private float angle;
        public Stamp Selection { get; private set; }
        public int Count { get; }

        public MillGallery(Transform parent, Palette palette, Adventure game)
        {
            Root = Node(parent,"Windmill gallery");
            Count = game.Stamps;
            Rotunda.Build(Root,palette);
            wheel = Orrery.Hang(Root,palette,game);
            backing = Orrery.Display(Root,palette);
            var plinths = new MeshDraft(36000);
            var shadows = new MeshDraft(2500);
            for (int i = 0; i < items.Length; i++)
            {
                var stamp = (Stamp)i;
                var p = game.Progress(stamp);
                earned[i] = p.Earned;
                var facing = Turn((i-(items.Length-1)*.5f)*Rotunda.Step);
                var location = facing*V(0,0,8.93f);
                var yaw = facing*Turn(180);
                var stand = pedestals[i] = Node(Root,"Plinth",location,yaw);
                Capsule(stand,1.01f,4.26f,-1.01f);
                plinths.Push(location,yaw);
                Orrery.Plinth(plinths,p);
                plinths.Pop();
                Orrery.Shadow(shadows,location+Y(.011f),.951f,1.4f);
                Orrery.Shadow(shadows,location+Y(1.168f),0,p.Earned ? .461f : .263f);
                items[i] = Keepsakes.Make(stand,palette,stamp,p.Earned,out var propeller);
                if (propeller) fan = propeller;
            }
            plinths.Spawn(Root,"Enamel and brass",palette.Surface);
            shadows.Spawn(Root,"Contact shadows",palette.Mist,false,false);
            for (int i = 0; i < lights.Length; i++)
            {
                var point = Polar(i*Mathf.PI*.25f,8.28f)+Y(3.42f);
                lights[i] = new Vector4(point.x,point.y,point.z,1/36f);
            }
            Shader.SetGlobalVectorArray("_WindLantern",lights);
            Shader.SetGlobalInteger("_WindLanternCount",lights.Length);
            Physics.SyncTransforms();
        }

        public Vector3 Target(Stamp stamp) => pedestals[(int)stamp].position+Y(1.71f);

        public Stamp? Closest(Hero hero)
        {
            float best = float.PositiveInfinity;
            Stamp? found = null;
            for (int i = 0; i < pedestals.Length; i++)
            {
                float score = Sight.Score(hero,Target((Stamp)i),.853f,1.07f,2.94f,pedestals[i]);
                if (score >= best) continue;
                best = score;
                found = (Stamp)i;
            }
            return found;
        }

        public bool NearExit(Hero hero) => Sight.Score(hero,Exit,1.52f,1.75f,2.6f,Root) < float.PositiveInfinity;

        public void Select(Stamp stamp)
        {
            Selection = stamp;
            var stand = pedestals[(int)stamp];
            backing.SetPositionAndRotation(stand.TransformPoint(V(0,1.743f,-1.471f)),stand.rotation*Rot(-8,0,0));
            angle = 0;
        }

        public void Rotate(float delta) => angle = Mathf.Repeat(angle+delta,360);

        public void Animate(float time, float motion, bool inspecting)
        {
            wheel.localRotation = Turn(time*5.35f);
            if (backing.gameObject.activeSelf != inspecting) backing.gameObject.SetActive(inspecting);
            if (fan) fan.localRotation = Rot(0,0,time*140);
            for (int i = 0; i < items.Length; i++)
            {
                var item = items[i];
                bool close = inspecting && Selection == (Stamp)i;
                float bob = Mathf.Sin(time*1.66f+i*1.24f)*motion;
                item.localPosition = Y(1.971f+bob*.047f);
                item.localRotation = Turn(close ? angle : 11*motion*Mathf.Sin(time*.64f+i));
                if (!earned[i]) item.localRotation *= Rot(0,0,4*bob);
            }
        }

        public void View(Camera camera, float shift)
        {
            var stand = pedestals[(int)Selection];
            var center = stand.position+Y(1.855f);
            camera.fieldOfView = 37;
            var eye = center + stand.forward*3.86f + Y(.563f);
            var q = Quaternion.LookRotation(center-eye);
            // Keep the selected piece in the open part of the viewport, including on narrow displays.
            float right = shift*2*camera.aspect*Mathf.Tan(.5f*camera.fieldOfView*Mathf.Deg2Rad);
            camera.transform.SetPositionAndRotation(eye,q*Turn(Mathf.Atan(right)*Mathf.Rad2Deg));
        }

        public void Release()
        {
            Root.gameObject.SetActive(false);
            Object.Destroy(Root.gameObject);
        }
    }
}
