using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>A model island on a brass compass, with a clear area in the middle for each exercise.</summary>
    internal static class LessonIsland
    {
        public const float Radius = 2.78f;

        public static void Make(Transform parent, Palette paint)
        {
            var m = new MeshDraft();
            var grass = C(0x87c759);
            var stone = C(0x385376);
            var enamel = C(0x0d4554);
            const float r = Radius;
            m.Cone(Y(-.21f),Vector3.zero,r-.07f,r,Pine,32,0,grass);
            m.Cone(Y(-.52f),Y(-.19f),r-.34f,r-.07f,stone,32);
            m.Cone(Y(-.84f),Y(-.52f),r-1,r-.34f,enamel,32);
            m.Cone(Y(-.9f),Y(-.83f),r-1.11f,r-1,Gold,32);
            m.Cone(Y(-1.38f),Y(-.89f),.44f,r-1.1f,Ink,16);
            m.Pipe(Y(-.48f),Y(-.26f),r-.04f,Brass,48);
            m.Pipe(Y(-.432f),Y(-.295f),r-.021f,enamel,48);
            m.Glow = .24f;
            for (int k = 0; k < 72; k++)
            {
                m.Push(Vector3.zero,Turn(5*k));
                m.Block(V(0,-.36f,r-.018f),V(.028f,k%3 == 0 ? .117f : .041f,.035f),Gold);
                if (k%9 == 0)
                {
                    m.Block(V(0,-.35f,r-.01f),V(.276f,.276f,.132f),Gold,Rot(0,0,45));
                    m.Block(V(0,-.35f,r+.023f),V(.203f,.203f,.12f),Ink,Rot(0,0,45));
                    m.Gem(V(0,-.35f,r+.078f),V(.086f,.106f,.073f),Aqua,4,2);
                }
                m.Pop();
            }
            m.Glow = 0;
            var random = new System.Random(435);
            for (int i = 0; i < 97; i++)
            {
                float angle = i*2.4f;
                var p = Polar(angle,random.Range(2.27f,r-.093f));
                if (p.z < -1.51f && Mathf.Abs(p.x) < 1.29f) continue;
                for (int n = 0; n < 3; n++)
                {
                    var spread = Polar(n*2.1f+angle,.1f);
                    m.Cone(p-Y(.024f),p+spread+Y(random.Range(.086f,.24f)),.044f,0,
                        n == 0 ? LightLeaf : Leaf,4);
                }
                if (i%4 == 0)
                {
                    var middle = p+Y(.156f);
                    for (int j = 0; j < 5; j++)
                        m.Gem(middle+Polar(j*1.257f,.051f),V(.048f,.033f,.048f),i%3 == 0 ? Coral : Paper,4,2);
                    m.Gem(middle+Y(.026f),V(.038f,.037f,.038f),HoneyGold,5,2);
                }
            }
            m.Spawn(parent,"Meadow compass",paint.Surface);
        }

        private static readonly Color32 LightLeaf = C(0xd5e875), HoneyGold = C(0xffbc38);

        public static Transform Traveler(Transform parent, Palette paint, Core.Adventure game, Tool tool,
            out Transform shoulder, out Transform grip)
        {
            var m = new MeshDraft();
            Outfit.Explorer(m,Teal,game.Coat,sail:game.Sail);
            for (int side = -1; side <= 1; side += 2)
            {
                m.Push(V(.144f*side,.866f,.08f*side),Turn(10*side));
                Outfit.Leg(m);
                m.Pop();
            }
            m.Push(V(-.272f,1.262f,0),Rot(-14,0,-12));
            Outfit.Sleeve(m,Teal,game.Coat);
            m.Pop();
            var body = m.Spawn(parent,"Model explorer",paint.Surface);
            m = new MeshDraft();
            Outfit.Sleeve(m,Teal,game.Coat);
            shoulder = m.Spawn(body,"Working arm",paint.Surface);
            shoulder.localPosition = V(.272f,1.262f,0);
            m = new MeshDraft();
            Outfit.Blade(m,tool,game.Blade);
            grip = m.Spawn(shoulder,"Tool grip",paint.Surface);
            grip.localPosition = V(0,-.615f,.095f);
            return body;
        }

        public static Transform Warning(Transform parent, Palette paint, float radius, bool fill)
        {
            var m = new MeshDraft { Glow = .58f };
            var light = fill ? C(0xffc95a) : C(0xf6324d);
            m.Ring(Vector3.zero,Vector3.up,radius,fill ? .068f : .09f,light,64);
            if (!fill)
            {
                for (int i = 0; i < 16; i++)
                {
                    m.Push(Vector3.zero,Turn(i*22.5f));
                    m.Tri(V(-.084f,0,radius-.13f),V(.084f,0,radius-.13f),V(0,0,radius-.29f),light,Vector3.up);
                    m.Pop();
                }
            }
            return m.Spawn(parent,fill ? "Approaching hit" : "Pounce radius",paint.Surface,shadow:false);
        }
    }
}
