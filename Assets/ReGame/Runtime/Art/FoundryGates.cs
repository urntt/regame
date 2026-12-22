using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static partial class Foundry
    {
        public static Transform Clock(Island land)
        {
            var frame = Node(land.Root,"Great lock",V(0,10.64f,32.22f));
            var m = new MeshDraft(10240);
            var z = Vector3.forward;
            m.Pipe(z*.51f,z*1.86f,11.38f,Deep,52);
            m.Pipe(z*1.93f,z*3.5f,11.8f,Copper,52);
            m.Ring(z*.35f,-z,11.86f,1.14f,Slate,72);
            m.Ring(z*.29f,-z,11.69f,.28f,Bronze,72);
            m.Ring(z*.26f,-z,10.79f,.071f,Gold,72);
            m.Ring(z*.28f,-z,8.17f,1.64f,Ink,72);
            m.Ring(z*.21f,-z,7.82f,.13f,Bronze,72);
            m.Ring(z*.16f,-z,6.85f,.34f,Copper,72);
            m.Glow = .78f;
            m.Ring(z*.13f,-z,10.56f,.071f,Jade,72);
            m.Ring(z*.11f,-z,6.32f,.067f,Aqua,72);
            m.Glow = 0;
            for (int i = 0; i < 24; i++)
            {
                m.Push(default,Rot(0,0,i*15));
                m.Block(Y(12.23f)+z*1.19f,V(1.6f,1.52f,1.44f),Basalt);
                m.Block(Y(12.86f)+z*1.19f,V(1.68f,.19f,1.64f),Copper);
                m.Glow = .8f;
                m.Block(Y(9.68f)+z*.35f,V(.13f,i%2 == 0 ? 1.36f : .67f,.37f),i%2 == 0 ? Bronze : Jade);
                m.Glow = 0;
                m.Pop();
            }
            for (int i = 0; i < 8; i++)
            {
                m.Push(default,Rot(0,0,i*45));
                m.Block(Y(4.91f),V(.41f,4.53f,.7f),Copper);
                m.Block(Y(5.98f)-z*.42f,V(1.36f,1.36f,.28f),Bronze,Rot(0,0,45));
                m.Block(Y(5.98f)-z*.63f,V(.93f,.93f,.28f),Deep,Rot(0,0,45));
                m.Glow = .88f;
                m.Block(Y(5.98f)-z*.8f,V(.54f,.54f,.24f),Aqua,Rot(0,0,45));
                m.Glow = 0;
                m.Pop();
            }
            m.Cone(z*.27f,-z*1.45f,4.28f,3.11f,Copper,24);
            m.Pipe(-z*1.3f,-z*1.73f,2.87f,Deep,24);
            m.Ring(-z*1.87f,-z,2.54f,.23f,Bronze,45);
            m.Glow = 1.26f;
            m.Gem(-z*1.85f,V(1.31f,1.94f,1.16f),Jade,8,4,0);
            m.Ring(-z*2.14f,-z,2.98f,.062f,Aqua,60);
            return m.Spawn(frame,"Counterweight",land.Paint.Surface,false,false);
        }

        public static Transform Arch(Transform group, Palette paint, int index)
        {
            var color = index switch { 0 => C(0x45fff4), 1 => C(0xffb241), _ => C(0xe587ff) };
            var shade = index switch { 0 => Teal, 1 => Red, _ => Violet };
            var m = new MeshDraft(6000);
            m.Cone(Y(-.09f),Y(.12f),2.42f,2.28f,Basalt,16);
            m.Pipe(Y(.12f),Y(.18f),2.13f,Copper,16);
            m.Pipe(Y(.18f),Y(.2f),1.97f,Deep,16);
            m.Glow = .92f;
            m.Ring(Y(.216f),Y(1),1.84f,.074f,color,52);
            m.Glow = 0;
            Vector3 z = Vector3.forward;
            var center = Y(2.11f);
            m.Pipe(center+z*.13f,center+z*.33f,1.92f,Deep,40);
            m.Ring(center,-z,1.89f,.44f,shade,44);
            m.Ring(center-z*.016f,-z,1.71f,.126f,Bronze,44);
            m.Ring(center-z*.029f,-z,1.48f,.044f,color,44);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 p = V(side*1.76f,0,0);
                m.Block(p+Y(.72f),V(.81f,1.28f,.88f),Ink);
                m.Block(p+Y(.48f),V(1.04f,.33f,1.18f),Copper);
                m.Block(p+Y(1.21f),V(.73f,1.11f,.72f),shade);
                m.Block(p+Y(1.68f),V(.96f,.16f,.96f),Bronze);
                m.Cone(p+Y(1.72f),p+Y(3.53f)+V(side*.66f,0,0),.49f,.21f,Basalt);
                m.Cone(p+Y(3.42f)+V(side*.62f,0,0),p+Y(4.21f)+V(side*.72f,0,0),.27f,0,Bronze,5);
                m.Block(p+V(0,1.14f,-.38f),V(.48f,.48f,.24f),Gold,Rot(0,0,45));
                m.Glow = 1.34f;
                m.Block(p+V(0,1.14f,-.54f),V(.34f,.34f,.16f),color,Rot(0,0,45));
                m.Glow = 0;
            }
            m.Block(Y(4.03f),V(.91f,.91f,.76f),Bronze,Rot(0,0,45));
            m.Block(Y(4.03f)-z*.39f,V(.69f,.69f,.33f),Ink,Rot(0,0,45));
            m.Glow = .95f;
            m.Gem(Y(4.03f)-z*.67f,V(.31f,.39f,.28f),color,5,2,0);
            m.Ring(center-z*.36f,-z,1.16f,.038f,color,56);
            // Distinct silhouettes remain visible without relying on the colors of the doors.
            if (index == 0)
            {
                m.Cone(center-Y(.23f),center+Y(.88f),.55f,0,color,10);
                m.Cone(center-Y(.79f),center-Y(.23f),.12f,.55f,color,10);
                m.Gem(center-V(.21f,.18f,.32f),V(.13f,.22f,.26f),Paper,6,3,0);
            }
            else if (index == 1)
            {
                for (int i = -1; i <= 1; i++)
                    m.Cone(center+V(i*.18f,-.66f,0),center+V(i*.68f,i == 0 ? .92f : .48f,0),.284f,0,color,5);
                m.Gem(center-V(0,.37f,.28f),V(.27f,.43f,.15f),Cream,5,2);
            }
            else
            {
                m.Gem(center,V(1,.56f,.27f),color,8,4,.008f);
                m.Gem(center-z*.24f,V(.17f,.54f,.155f),Deep,6,2,0);
            }
            m.Spawn(group,"Sealed arch",paint.Surface);
            Box(group,Y(2),V(4.21f,4.08f,.78f));
            var wheel = new MeshDraft();
            wheel.Ring(default,-z,1.4f,.086f,Bronze,58);
            for (int i = 0; i < 12; i++)
            {
                wheel.Push(default,Rot(0,0,i*30));
                wheel.Block(Y(1.39f),V(.14f,.29f,.12f),Bronze);
                wheel.Glow = .82f;
                wheel.Block(Y(1.38f)-z*.08f,V(.13f,.13f,.08f),color,Rot(0,0,45));
                wheel.Glow = 0;
                wheel.Pop();
            }
            var ring = wheel.Spawn(group,"Seal",paint.Surface,false,false);
            ring.localPosition = center-z*.34f;
            return ring;
        }
    }
}
