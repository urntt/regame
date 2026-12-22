using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal sealed class ClockKeeper
    {
        public readonly ClockSite Site;
        public readonly Transform Root;
        private readonly Transform body, part;
        public Vector3 Target => Root.position+Y(1.357f);

        public ClockKeeper(Island land, ClockSite site)
        {
            Site = site;
            var (point,yaw) = site switch
            {
                ClockSite.Tower => (V(.63f,.035f,12.58f),193f),
                ClockSite.Camp => (land.Point(-7.85f,-33.31f),104f),
                _ => (land.Point(26.79f,-22.74f),228f)
            };
            Root = Node(land.Root,"Keeper / "+Site,point,Turn(yaw));
            body = Node(Root,"Body",Y(.843f));
            if (Site == ClockSite.Quarry)
            {
                part = Node(body,"Head",Y(.911f));
                Keepers.Owl(Root,body,part,land.Paint);
            }
            else
            {
                part = Node(body,"Greeting",V(.274f,.427f,0));
                Keepers.Traveler(Root,body,part,land.Paint,Site == ClockSite.Camp);
            }
            Capsule(Root,.388f,2.02f);
            Animate(0);
        }

        public float Score(Hero hero) => Sight.Score(hero,Target,.788f,1,3.36f,Root);

        public void Animate(float time)
        {
            float t = time+(int)Site*1.43f;
            if (Site == ClockSite.Quarry)
            {
                body.localRotation = Rot(3.33f*Mathf.Sin(2*t),0,0);
                float pivot = Mathf.SmoothStep(-1,1,.5f+Mathf.Sin(1.34f*t)*.74f);
                part.localRotation = Rot(Mathf.Sin(3*t)*4,13*pivot,12*pivot);
            }
            else
            {
                body.localRotation = Rot(2.6f*Mathf.Sin(1.91f*t),4*Mathf.Sin(1.15f*t),0);
                float wave = Mathf.SmoothStep(0,1,Mathf.Sin(1.27f*t)*1.51f);
                part.localRotation = Rot(-12-29*wave,0,12+wave*(111+16*Mathf.Sin(t*9)));
            }
        }

        public void Portrait(Camera eyes, float time, float motion)
        {
            float offset = (Site == ClockSite.Camp ? -.373f : .391f)+.104f*motion*Mathf.Sin(.611f*time);
            float y = Site == ClockSite.Quarry ? 1.411f : 1.264f;
            eyes.fieldOfView = 48;
            eyes.transform.position = Root.TransformPoint(V(offset,1.619f,2.43f));
            eyes.transform.LookAt(Root.position+Y(y));
        }
    }
}
