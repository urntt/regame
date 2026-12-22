using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>A separate, non-physical figure. The player's controller never leaves the island.</summary>
    internal sealed class FittingStage
    {
        public readonly Transform Root;
        private readonly Palette palette;
        private readonly Transform stand;
        private Transform model, swordArm, familiar;
        public Loadout Kit { get; private set; }
        private readonly Finish scarf;
        public float Yaw { get; private set; } = 160;
        public float Zoom { get; private set; }

        public FittingStage(Transform scene, Palette paint, Loadout kit, Finish sail)
        {
            palette = paint;
            scarf = sail;
            Root = Node(scene,"Dressing room",Y(810));
            stand = Node(Root,"Turntable");
            var m = new MeshDraft();
            m.Quad(V(-100,-20,5),V(100,-20,5),V(100,20,5),V(-100,20,5),Ink);
            m.Spawn(Root,"Star chart",paint.Atelier,shadow:false);
            Platform();
            Try(kit);
        }

        public void Try(Loadout set)
        {
            if (model && set.Equals(Kit)) return;
            Kit = set;
            if (model)
            {
                model.gameObject.SetActive(false);
                Object.Destroy(model.gameObject);
            }
            var m = new MeshDraft();
            Outfit.Explorer(m,Teal,set.Coat,sail:scarf);
            for (int side = -1; side <= 1; side += 2)
            {
                m.Push(V(.144f*side,.866f,.036f*side),Turn(side*12));
                Outfit.Leg(m);
                m.Pop();
            }
            m.Push(V(-.272f,1.262f,0),Rot(-5,0,-9));
            Outfit.Sleeve(m,Teal,set.Coat);
            m.Pop();
            model = m.Spawn(stand,"Traveler preview",palette.Surface);
            m = new MeshDraft();
            Outfit.Sleeve(m,Teal,set.Coat);
            m.Push(V(0,-.615f,.165f),Rot(22,-9,-28));
            Outfit.Blade(m,Tool.Sword,set.Blade);
            m.Pop();
            swordArm = m.Spawn(model,"Try weapon",palette.Surface);
            swordArm.localPosition = V(.272f,1.262f,0);
            familiar = set.Relic == Relic.None ? null : RelicModel(m,set.Relic);
        }

        private Transform RelicModel(MeshDraft m, Relic relic)
        {
            m.Clear();
            var gem = relic switch
            {
                Relic.Eclipse => C(0xff712f), Relic.Falcon => Coral,
                Relic.Sparrow => C(0xcc94ff), _ => Aqua
            };
            m.Glow = .48f;
            m.Ring(Vector3.zero,Vector3.forward,.118f,.012f,Gold,32);
            for (int k = 0; k < 4; k++)
            {
                m.Push(Vector3.zero,Rot(0,0,90*k));
                m.Gem(Y(.122f),V(.021f,.045f,.013f),Paper,4,2,0);
                m.Pop();
            }
            m.Glow = 0;
            if (relic == Relic.Eclipse)
            {
                m.Gem(Vector3.zero,V(.095f,.095f,.04f),Ink,12,6);
                m.Glow = 1.06f;
                m.Ring(V(0,0,.034f),Vector3.forward,.094f,.019f,gem,32);
            }
            else
            {
                m.Gem(Vector3.zero,V(.071f,.112f,.047f),gem,6,2,0);
                m.Glow = 1.13f;
                if (relic == Relic.Turtle)
                    m.Gem(V(0,0,.032f),V(.048f,.056f,.029f),gem,5,4);
                else
                {
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        m.Cone(Y(-.035f),V(.125f*sign,.062f,.036f),.034f,.001f,gem,4);
                        if (relic == Relic.Sparrow) m.Cone(Vector3.zero,V(.115f*sign,-.068f,.022f),.029f,0,gem,4);
                    }
                }
            }
            return m.Spawn(model,"Vault jewel",palette.Surface,shadow:false);
        }

        private void Platform()
        {
            var m = new MeshDraft();
            var stone = C(0x334764);
            var metal = C(0xca924d);
            var finish = C(0x32606b);
            m.Cone(Y(-.225f),Y(-.094f),.657f,.995f,stone,32);
            m.Pipe(Y(-.137f),Y(-.09f),.974f,metal,32);
            m.Pipe(Y(-.095f),Y(-.014f),1,Ink,32);
            m.Cone(Y(-.027f),Y(0),1,.969f,metal,32,0,finish);
            m.Ring(Y(.0013f),Vector3.up,.91f,.066f,Ink,64);
            m.Ring(Y(.0013f),Vector3.up,.829f,.016f,Gold,64);
            m.Ring(Y(.0013f),Vector3.up,.571f,.011f,metal,64);
            m.Glow = .37f;
            for (int i = 0; i < 48; i++)
            {
                m.Push(Vector3.zero,Turn(i*7.5f));
                m.Block(V(0,.004f,.877f),V(.016f,.003f,i%3 == 0 ? .053f : .021f),i%3 == 0 ? Aqua : Gold);
                if (i%6 == 0)
                {
                    m.Tri(V(-.064f,.003f,.482f),V(.064f,.003f,.482f),V(0,.003f,.786f),Brass,Vector3.up);
                    m.Tri(V(0,.005f,.49f),V(.064f,.005f,.482f),V(0,.005f,.787f),Gold,Vector3.up);
                    m.Gem(V(0,-.059f,.998f),V(.05f,.057f,.036f),Gold,4,2,0);
                    m.Gem(V(0,-.059f,1.023f),V(.029f,.036f,.026f),Aqua,4,2,0);
                }
                m.Pop();
            }
            m.Spawn(stand,"Compass pedestal",palette.Surface);
        }

        public void Adjust(float turn, float zoom, bool reset)
        {
            if (reset) { Yaw = 160; Zoom = 0; }
            else
            {
                Yaw = Mathf.Repeat(Yaw+turn,360);
                Zoom = Mathf.Clamp01(Zoom+zoom);
            }
        }

        public void Pose(Camera camera, float time, float motion)
        {
            var lens = camera.transform;
            float distance = Mathf.Lerp(4.65f,2.45f,Zoom);
            lens.position = Root.position+V(0,1.48f,-distance);
            lens.LookAt(Root.position+Y(Mathf.Lerp(.997f,1.382f,Zoom)));
            camera.fieldOfView = 37.8f;
            stand.localRotation = Turn(Yaw);
            float phase = time*1.9f;
            swordArm.localRotation = Rot(-16+motion*1.36f*Mathf.Sin(phase),0,13+motion*1.8f*Mathf.Cos(phase));
            if (!familiar) return;
            familiar.localPosition = V(-.661f,1.237f+motion*.056f*Mathf.Sin(phase),.056f);
            familiar.localRotation = Turn(motion*32*Mathf.Cos(phase*.48f));
        }

        public void Release()
        {
            Root.gameObject.SetActive(false);
            Object.Destroy(Root.gameObject);
        }
    }
}
