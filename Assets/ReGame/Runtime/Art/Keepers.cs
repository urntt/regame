using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class Keepers
    {
        private static readonly Color32 Wine = C(0x9b3343), Moss = C(0x247450), Indigo = C(0x283a60);

        private static void Gear(MeshDraft m, Vector3 center, float radius, Color32 color)
        {
            m.Push(center,Quaternion.identity,radius);
            m.Pipe(-Vector3.forward*.16f,Vector3.zero,.86f,color,16);
            for (int i = 0; i < 10; i++)
            {
                var q = Rot(0,0,36*i);
                m.Block(q*Y(.888f),V(.29f,.289f,.138f),color,q);
            }
            m.Pipe(Vector3.zero,Vector3.forward*.049f,.692f,Bark,16);
            m.Ring(V(0,0,.055f),Vector3.forward,.539f,.086f,color,16);
            m.Glow = 1.12f;
            m.Gem(V(0,0,.081f),V(.27f,.36f,.14f),Aqua,6,2,0);
            m.Glow = 0;
            m.Pop();
        }

        public static void Traveler(Transform root, Transform body, Transform arm, Palette paint, bool ranger)
        {
            var m = new MeshDraft();
            for (int side = -1; side <= 1; side += 2)
            {
                m.Push(V(side*.131f,.856f,0),Turn(side*11));
                Outfit.Leg(m);
                m.Pop();
            }
            m.Spawn(root,"Gaiters",paint.Surface);

            Color32 coat = ranger ? Moss : Wine;
            m = new MeshDraft(11000);
            m.Push(-body.localPosition);
            Outfit.Explorer(m,coat,0);
            m.Cone(Y(.586f),Y(.946f),.361f,.243f,Shade(coat,.91f),12);
            m.Pipe(Y(.606f),Y(.638f),.361f,ranger ? Pine : Gold,12);
            m.Push(V(-.274f,1.27f,0),Rot(-14,0,-12));
            Outfit.Sleeve(m,coat,0);
            m.Pop();
            if (ranger)
            {
                m.Cone(Y(1.76f),Y(1.852f),.497f,.336f,Moss,11);
                m.Cone(Y(1.842f),V(-.042f,2.084f,-.129f),.338f,.167f,Leaf,10);
                m.Pipe(Y(1.80f),Y(1.89f),.364f,Oak,10);
                m.Push(V(-.21f,1.82f,.283f),Rot(-21,-29,25));
                m.Gem(Y(.225f),V(.065f,.203f,.032f),Cream,7,4);
                m.Gem(V(.065f,.122f,.004f),V(.041f,.154f,.031f),Coral,5,3,0,Rot(0,0,-31));
                m.Beam(Vector3.zero,Y(.355f),.012f,.013f,Gold);
                m.Pop();
                Gear(m,V(-.182f,1.831f,.331f),.071f,Gold);
                // Blown-glass walking staff with a double fork and two leaves.
                Vector3 foot = V(-.391f,.008f,.311f), top = V(-.398f,1.369f,.323f);
                m.Pipe(foot,top,.042f,Walnut);
                m.Pipe(top-Y(.212f),top-Y(.171f),.056f,Gold);
                m.Pipe(foot,foot+Y(.09f),.051f,Brass);
                for (int side = -1; side <= 1; side += 2)
                {
                    var branch = top+V(.127f*side,.162f,0);
                    m.Cone(top-Y(.031f),branch,.041f,.022f,Oak);
                    m.Gem(branch,V(.047f,.122f,.038f),side < 0 ? Mint : Leaf,6,3,0,Rot(0,0,-34*side));
                }
                m.Glow = .83f;
                m.Gem(top+Y(.192f),V(.076f,.159f,.077f),Aqua,6,2,0);
                m.Glow = 0;
            }
            else
            {
                m.Cone(Y(1.752f),Y(1.781f),.441f,.482f,Indigo,12);
                m.Pipe(Y(1.781f),Y(1.809f),.482f,Gold,12);
                m.Cone(Y(1.794f),Y(2.109f),.309f,.353f,Indigo,12);
                m.Pipe(Y(1.827f),Y(1.914f),.329f,Wine,12);
                m.Pipe(Y(2.081f),Y(2.117f),.364f,Brass,12);
                m.Pipe(Y(2.117f),Y(2.129f),.337f,Indigo,12);
                Gear(m,V(.101f,1.936f,.342f),.151f,Gold);
                Gear(m,V(-.113f,1.888f,.346f),.089f,Cream);
                // Monocle, chain, and a small brass key.
                m.Ring(V(-.087f,1.579f,.347f),Vector3.forward,.094f,.017f,Gold,16);
                m.Beam(V(-.182f,1.57f,.347f),V(-.23f,1.383f,.325f),.013f,.013f,Gold);
                m.Beam(V(-.23f,1.383f,.325f),V(-.281f,1.449f,.177f),.013f,.013f,Gold);
                var key = V(-.391f,1.021f,.307f);
                m.Ring(key,Vector3.forward,.094f,.032f,Gold,12);
                m.Pipe(key-Y(.088f),key-Y(.431f),.029f,Brass);
                for (int i = 0; i < 2; i++) m.Block(key+V(-.039f,-.371f+i*.067f,0),V(.116f,.04f,.05f),Gold);
            }
            m.Pop();
            m.Spawn(body,ranger ? "Ranger" : "Clockmaker",paint.Surface);
            m = new MeshDraft();
            Outfit.Sleeve(m,coat,0);
            m.Spawn(arm,"Wave",paint.Surface);
        }

        public static void Owl(Transform root, Transform body, Transform head, Palette paint)
        {
            var m = new MeshDraft();
            m.Cone(Y(-.24f),Y(.13f),.503f,.417f,Iron,8);
            m.Pipe(Y(.117f),Y(.164f),.442f,Brass,8);
            m.Pipe(Y(.157f),Y(.71f),.304f,Walnut,8);
            m.Cone(Y(.659f),Y(.797f),.299f,.479f,Brass,8);
            m.Pipe(Y(.785f),Y(.841f),.481f,Ink,8);
            Gear(m,V(0,.411f,.307f),.168f,Gold);
            m.Spawn(root,"Winding post",paint.Surface);
            m = new MeshDraft(10240);
            m.Gem(Y(.36f),V(.392f,.41f,.347f),Brass,12,6,0);
            m.Gem(V(0,.352f,.154f),V(.304f,.316f,.245f),Cream,10,5,0);
            m.Pipe(Y(.554f),Y(.659f),.401f,Red,12);
            m.Pipe(Y(.57f),Y(.615f),.403f,Coral,12);
            Gear(m,V(0,.359f,.407f),.123f,Brass);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = -1; i <= 1; i++)
                    m.Gem(V(side*.161f+i*.064f,.016f,.149f),V(.041f,.052f,.117f),Gold,5,3,0);
                m.Push(V(side*.364f,.357f,-.041f),Rot(13,0,side*14));
                m.Gem(Vector3.zero,V(.132f,.321f,.287f),Indigo,8,4,0);
                for (int i = 0; i < 3; i++)
                    m.Gem(V(.038f*side,-.092f,.155f-.144f*i),V(.097f,.228f,.081f),
                        i == 0 ? Teal : Iron,7,4,0,Rot(25,0,0));
                m.Gem(V(.024f*side,.131f,.033f),V(.128f,.14f,.213f),Gold,7,4,0);
                m.Pop();
            }
            m.Spawn(body,"Wing plates",paint.Surface);
            m = new MeshDraft(13500);
            m.Gem(Vector3.zero,V(.509f,.391f,.418f),Indigo,12,6,0);
            m.Cone(V(0,-.057f,.361f),V(0,-.248f,.531f),.087f,0,Gold,5);
            for (int side = -1; side <= 1; side += 2)
            {
                var ear = V(.33f*side,.189f,.005f);
                m.Cone(ear,V(.486f*side,.523f,.046f),.172f,.014f,Brass,6);
                m.Cone(ear+V(0,0,.124f),V(.456f*side,.437f,.098f),.084f,.012f,Gold,5);
                m.Push(V(.219f*side,.006f,.309f),Turn(12*side));
                m.Pipe(V(0,0,-.129f),Vector3.zero,.239f,Oak,14);
                m.Pipe(Vector3.zero,V(0,0,.081f),.251f,Gold,16);
                m.Pipe(V(0,0,.081f),V(0,0,.102f),.207f,Ink,16);
                m.Glow = 1.13f;
                m.Ring(V(0,0,.109f),Vector3.forward,.123f,.036f,Aqua,20);
                m.Gem(V(-.044f,.056f,.129f),V(.043f,.048f,.025f),Paper,7,3);
                m.Glow = 0;
                m.Pop();
                m.Beam(V(.063f*side,.211f,.386f),V(.449f*side,.312f,.299f),.061f,.063f,Brass);
            }
            m.Block(V(0,.249f,.297f),V(.094f,.094f,.107f),Gold,Rot(0,0,45));
            m.Spawn(head,"Binocular eyes",paint.Surface);
        }
    }
}
