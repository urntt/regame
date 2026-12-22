using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Brass plates on an articulated swimmer. Each joint retains its length as the wave reaches the tail.</summary>
    internal sealed class Leviathan
    {
        private const int Links = 15;
        private readonly Transform[] spine = new Transform[Links];
        private readonly Transform[] flippers = new Transform[2], crests = new Transform[2];
        private readonly Transform face, mandible, furnace, wake;
        private static readonly Color32 Deep = C(0x102b42), Scale = C(0x13586b), Enamel = C(0x188b94),
            Bronze = C(0xb8612b), Rim = C(0xffc465), Flame = C(0xff6022), Eye = C(0x6dfdf5);

        public Leviathan(Transform parent, Palette palette)
        {
            var head = new MeshDraft(10000);
            Skull(head);
            face = head.Spawn(parent,"Crest of the undertow",palette.Surface);
            var jaw = new MeshDraft(3400);
            Jaw(jaw);
            mandible = jaw.Spawn(face,"Brass mandible",palette.Surface);
            mandible.localPosition = V(0,-.32f,.12f);
            var glow = new MeshDraft(900) { Glow = 3.74f };
            glow.Gem(default,V(.41f,.278f,.488f),Flame,10,5,.015f);
            furnace = glow.Spawn(face,"Heartfire",palette.Surface,false,false);
            furnace.localPosition = V(0,-.421f,.626f);
            for (int j = 0; j < 2; j++)
            {
                int s = j*2-1;
                var fan = new MeshDraft(2500);
                Fin(fan,s,1.94f,1.1f,1.54f,7);
                crests[j] = fan.Spawn(face,"Gill crown",palette.Surface);
                crests[j].localPosition = V(.779f*s,.086f,-.36f);
            }
            for (int j = 0; j < Links; j++)
            {
                var m = new MeshDraft(2600);
                Vertebra(m,j);
                spine[j] = m.Spawn(parent,"Spine",palette.Surface);
                spine[j].localScale = Vector3.one*Size(j);
            }
            for (int j = 0; j < 2; j++)
            {
                int s = j*2-1;
                var wing = new MeshDraft(4500);
                Fin(wing,s,3.97f,1.94f,2.56f,9);
                flippers[j] = wing.Spawn(spine[1],"Pectoral fin",palette.Surface);
                flippers[j].localPosition = V(.594f*s,0,.15f);
            }
            var tail = new MeshDraft(3400);
            for (int s = -1; s <= 1; s+=2) Fin(tail,s,1.91f,.63f,2.15f,5);
            wake = tail.Spawn(spine[Links-1],"Tail fin",palette.Surface);
            wake.localScale = Vector3.one*2.04f;
        }

        private static void Skull(MeshDraft m)
        {
            m.Gem(V(0,.13f,-.211f),V(1.011f,.866f,1.08f),Deep,12,7,.032f);
            m.Gem(V(0,.402f,-.194f),V(.976f,.691f,.966f),Enamel,11,5,.016f);
            m.Gem(V(0,.11f,.647f),V(.667f,.474f,.911f),Bronze,10,5,.018f);
            m.Gem(V(0,-.093f,1.083f),V(.717f,.289f,.564f),Scale,9,4,.023f);
            m.Gem(V(0,.088f,1.244f),V(.678f,.214f,.453f),Rim,11,4,.025f);
            m.Gem(V(0,.474f,.529f),V(.434f,.394f,.748f),Teal,8,4,0,Rot(23,0,0));
            m.Cone(V(0,.31f,.984f),V(0,.994f,-.39f),.109f,.242f,Gold,5);
            m.Gem(V(0,.728f,.625f),V(.236f,.393f,.167f),Rim,5,2,0,Rot(-37,0,0));
            m.Glow = 1.71f;
            m.Gem(V(0,.762f,.712f),V(.173f,.267f,.126f),Flame,5,2,0,Rot(-37,0,0));
            m.Glow = 0;
            for (int s = -1; s <= 1; s+=2)
            {
                m.Gem(V(s*.315f,.193f,1.491f),V(.113f,.088f,.184f),Deep,7,4,0,Rot(0,-s*11,0));
                m.Gem(V(s*.712f,-.107f,.148f),V(.414f,.562f,.653f),Enamel,10,5,0,Rot(0,s*14,0));
                m.Cone(V(s*.68f,-.346f,.429f),V(s*1.215f,-.616f,-.573f),.351f,0,Rim,6);
                m.Cone(V(s*.721f,-.176f,.407f),V(s*1.59f,.081f,-.72f),.245f,0,Bronze,6);
                m.Push(V(s*.657f,.257f,.607f),Rot(0,s*37,-s*26));
                m.Gem(default,V(.339f,.209f,.168f),Deep,10,5,0);
                m.Glow = 2.37f;
                m.Gem(V(0,0,.107f),V(.246f,.106f,.089f),Eye,9,5,0);
                m.Glow = 0;
                m.Gem(V(0,0,.188f),V(.032f,.094f,.016f),Deep,5,2,0);
                m.Pop();
                m.Cone(V(s*.413f,.311f,.817f),V(s*1.272f,.919f,-.185f),.197f,.034f,Gold,7);
                m.Cone(V(s*.616f,.409f,.687f),V(s*1.284f,.993f,-.162f),.156f,.018f,Cream,6);

                // Forked antlers have copper ferrules where they leave the mask.
                var a = V(s*.518f,.657f,-.36f);
                var b = V(s*.917f,1.198f,-.866f);
                var c = V(s*1.141f,1.478f,-1.85f);
                var d = V(s*1.372f,2.224f,-2.724f);
                m.Cone(a,b,.302f,.238f,Bronze,8);
                m.Cone(b,c,.243f,.159f,Gold,8);
                m.Cone(c,d,.168f,.008f,Cream,8);
                m.Cone(Vector3.Lerp(b,c,.27f),V(s*.902f,2.04f,-1.182f),.153f,0,Cream,7);
                m.Cone(Vector3.Lerp(c,d,.31f),V(s*1.864f,1.84f,-2.174f),.097f,0,Rim,7);
                m.Pipe(Vector3.Lerp(a,b,.23f),Vector3.Lerp(a,b,.46f),.318f,Rim,9);
                m.Glow = .95f;
                m.Pipe(Vector3.Lerp(a,b,.54f),Vector3.Lerp(a,b,.64f),.286f,Flame,9);
                m.Glow = 0;

                // Hinged upper teeth and luminous whiskers curl back out of the melee camera.
                for (int i = 0; i < 4; i++)
                {
                    float z = 1.32f-i*.222f;
                    m.Cone(V(s*.464f,-.212f,z),V(s*.414f,i == 0 ? -.674f : -.511f,z+.067f),
                        i == 0 ? .098f : .073f,0,Paper,6);
                }
                var from = V(.411f*s,.016f,1.278f);
                for (int j = 1; j <= 12; j++)
                {
                    float u = j/12f;
                    var to = V(s*(.411f+2.51f*u),.016f-.67f*Mathf.Sin(u*4.93f),1.278f-2.37f*u*u);
                    m.Pipe(from,to,.055f-u*.034f,Rim,6);
                    from = to;
                }
                m.Glow = 1.96f;
                m.Gem(from,Vector3.one*.079f,Eye,7,3,0);
                m.Glow = 0;
            }
        }

        private static void Jaw(MeshDraft m)
        {
            m.Gem(V(0,-.13f,.546f),V(.591f,.226f,.867f),Bronze,11,5,0);
            m.Gem(V(0,-.028f,.662f),V(.568f,.166f,.736f),C(0x691d28),10,4,.02f);
            m.Gem(V(0,-.204f,.857f),V(.513f,.191f,.564f),Gold,9,4,.016f);
            for (int s = -1; s <= 1; s+=2)
            {
                m.Pipe(V(s*.469f,.023f,0),V(s*.637f,.021f,0),.198f,Gold,9);
                for (int j = 0; j < 3; j++)
                    m.Cone(V(.393f*s,0,.46f+j*.251f),V(s*.373f,.207f,.423f+j*.251f),.061f,0,Paper,6);
            }
        }

        private static float Size(int link) => Mathf.Lerp(1.07f,.303f,Mathf.Pow(link/(Links-1f),1.43f));

        private static void Vertebra(MeshDraft m, int link)
        {
            m.Gem(default,V(.786f,.742f,.849f),Deep,11,5,0);
            m.Pipe(V(0,0,-.34f),V(0,0,-.179f),.746f,Bronze,12);
            m.Cone(V(0,0,-.183f),V(0,0,.326f),.75f,.697f,link%3 == 1 ? Enamel : Scale,12);
            m.Glow = .92f;
            m.Pipe(V(0,0,.299f),V(0,0,.407f),.714f,link%3 == 1 ? Eye : Flame,12);
            m.Glow = 0;
            m.Gem(V(0,-.556f,.01f),V(.466f,.234f,.529f),Cream,8,4,0);
            m.Cone(V(0,.534f,.154f),V(0,link < 3 ? 1.666f : 1.44f,-.885f),.327f,0,Gold,6);
            for (int s = -1; s <= 1; s+=2)
            {
                m.Cone(V(s*.456f,.362f,.146f),V(s*1.033f,.86f,-.857f),.209f,.01f,Bronze,5);
                m.Gem(V(s*.718f,.016f,0),V(.121f,.301f,.328f),Gold,6,2,0);
                m.Glow = .78f;
                m.Gem(V(s*.793f,.016f,0),V(.087f,.176f,.195f),Eye,6,2,0);
                m.Glow = 0;
            }
        }

        private static void Fin(MeshDraft m, int side, float width, float high, float sweep, int rays)
        {
            Vector3 last = default, joint = default;
            for (int i = 0; i <= rays; i++)
            {
                float u = i/(float)rays;
                var start = V(0,.21f-u*.514f,-u*.514f);
                var tip = V(side*width*(1-u*.59f),high*(1-u*1.42f),-sweep*(.276f+u));
                if (i > 0)
                {
                    var n = V(side*.37f,.48f,.84f);
                    m.Quad(joint,start,tip,last,Scale,i%2 == 0 ? LightTeal : Enamel,n);
                    m.Beam(last,tip,.068f,.055f,Gold);
                }
                m.Cone(start,tip,.111f,.025f,i == 0 ? Rim : Brass,6);
                m.Glow = .48f;
                m.Cone(Vector3.Lerp(start,tip,.68f),Vector3.LerpUnclamped(start,tip,i%2 == 0 ? 1.14f : 1.039f),
                    .075f,0,i%2 == 0 ? Eye : Gold,5);
                m.Glow = 0;
                last = tip;
                joint = start;
            }
        }

        public void Pose(float t, float speed, float charge, float snap, bool rage)
        {
            float beat = Mathf.Sin(t*2.3f);
            float pulse = Mathf.Sin(t*4.1f);
            float forward = Mathf.Clamp01(speed/5);
            var head = V(.103f*beat,2.19f+.139f*pulse+.526f*charge-.241f*snap,-.28f*charge+.26f*snap);
            face.localPosition = head;
            face.localRotation = Rot(13+4*pulse-charge*16+snap*13,6*beat,3*pulse);
            mandible.localRotation = Rot(4+charge*36+snap*21+pulse*2,0,0);
            furnace.localScale = Vector3.one*((rage ? .67f : .35f)+charge*.77f+snap*.55f);
            var prev = head;
            for (int i = 0; i < Links; i++)
            {
                float lag = t*2.15f-i*.508f;
                float yaw = Mathf.Sin(lag)*32+Mathf.Sin(t*.87f-i*.19f)*(i*6.17f+6);
                float pitch = Mathf.Cos(lag)*16+Mathf.Cos(i*.318f)*18;
                var q = Rot(pitch,yaw*(1-forward*.4f),Mathf.Cos(lag)*12);
                prev += q*Vector3.back*(Size(i)*.82f);
                spine[i].localPosition = prev;
                spine[i].localRotation = q;
            }
            for (int i = 0; i < 2; i++)
            {
                float s = i*2-1;
                flippers[i].localRotation = Rot(-forward*13,s*(16*forward+9*beat),s*(pulse*12+charge*22-snap*21));
                crests[i].localRotation = Rot(9*charge,17*s,s*(beat*6+charge*24-snap*14));
            }
            wake.localRotation = Rot(0,24*beat,68+19*pulse);
        }
    }
}
