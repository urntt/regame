using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    // The front of each furnishing faces local +Z. Keep a walkable aisle in front of the bed.
    internal sealed partial class Cabin
    {
        public const float BedOffset = -.594f;
        public const float LanternHeight = 1.68f;

        private void Bed(MeshDraft m)
        {
            // Woven runner with brass diamonds and a fringe on both short ends.
            m.Block(V(0,.009f,.485f),V(1.849f,.014f,.813f),Tile);
            m.Block(V(0,.018f,.485f),V(1.72f,.012f,.71f),cream);
            m.Block(V(0,.026f,.485f),V(1.63f,.009f,.624f),teal);
            for (int i = -2; i <= 2; i++)
            {
                m.Block(V(.321f*i,.034f,.485f),V(.183f,.008f,.183f),Gold,Turn(45));
                m.Block(V(.321f*i,.042f,.485f),V(.103f,.008f,.103f),Tile,Turn(45));
            }
            for (int side = -1; side <= 1; side+=2)
                for (int i = -4; i <= 4; i++)
                    m.Block(V(side*.964f,.01f,.485f+i*.079f),V(.109f,.016f,.044f),cream);

            m.Push(V(0,0,BedOffset));
            for (int side = -1; side <= 1; side+=2)
            {
                float h = side < 0 ? 1.015f : .71f;
                for (int k = -1; k <= 1; k+=2)
                {
                    var foot = V(side*1.094f,0,k*.507f);
                    m.Block(foot+Y(h/2),V(.129f,h,.129f),bark);
                    m.Block(foot+Y(.203f),V(.159f,.091f,.159f),Brass);
                    m.Block(foot+Y(h),V(.164f,.069f,.164f),pine);
                    m.Gem(foot+Y(h+.076f),V(.099f,.112f,.099f),Gold,6,4,0);
                }
                m.Block(V(side*1.093f,h-.173f,0),V(.122f,.328f,1.01f),walnut);
                m.Block(V(side*1.093f,h-.012f,0),V(.14f,.086f,1.096f),pine);
                m.Block(V(0,.364f,side*.511f),V(2.17f,.213f,.121f),oak);
            }
            m.Block(Y(.337f),V(2.08f,.164f,1.071f),bark);
            m.Block(Y(.526f),V(2.081f,.218f,1.073f),paper);
            m.Gem(V(-.787f,.749f,0),V(.32f,.17f,.508f),C(0xfff8e7),9,5,.03f,Rot(0,0,-15));
            m.Gem(V(-.618f,.737f,-.269f),V(.179f,.229f,.245f),Tile,7,5,0,Rot(0,0,-24));
            m.Block(V(.251f,.632f,0),V(1.522f,.127f,1.107f),teal);
            for (int side = -1; side <= 1; side+=2)
            {
                m.Block(V(.249f,.511f,side*.551f),V(1.522f,.335f,.086f),teal);
                m.Block(V(.249f,.38f,side*.558f),V(1.52f,.036f,.09f),Gold);
                for (int i = -2; i <= 2; i++)
                    m.Block(V(.234f+i*.272f,.53f,side*.603f),V(.09f,.09f,.016f),cream,Rot(0,0,45));
            }
            m.Block(V(-.432f,.709f,0),V(.217f,.086f,1.126f),cream);
            m.Block(V(-.34f,.753f,0),V(.034f,.019f,1.132f),Gold);
            m.Block(V(.315f,.704f,0),V(.425f,.012f,.425f),Gold,Turn(45));
            m.Block(V(.315f,.715f,0),V(.299f,.012f,.299f),Tile,Turn(45));
            m.Block(V(.315f,.726f,0),V(.155f,.012f,.155f),cream,Turn(45));
            m.Pop();
        }

        private void Lantern(MeshDraft m)
        {
            m.Cone(Y(-.029f),Y(.218f),.372f,.299f,Slate,8);
            m.Cone(Y(.2f),Y(.267f),.301f,.26f,Gold,8);
            m.Cone(Y(.263f),Y(.484f),.223f,.139f,walnut,8);
            m.Pipe(Y(.425f),Y(1.32f),.082f,bark,8);
            for (int i = 0; i < 3; i++)
                m.Pipe(Y(.524f+i*.33f),Y(.58f+i*.33f),.105f,Brass,8);
            m.Cone(Y(1.244f),Y(1.423f),.125f,.4f,teal,8);
            m.Pipe(Y(1.4f),Y(1.462f),.404f,Gold,8);
            m.Glow = -3.21f;
            m.Gem(Y(LanternHeight),V(.329f,.437f,.329f),C(0xffd871),8,5,0);
            m.Glow = 0;
            for (int i = 0; i < 4; i++)
            {
                m.Push(Vector3.zero,Turn(i*90));
                m.Pipe(V(.23f,1.438f,.23f),V(.23f,1.951f,.23f),.027f,bark,5);
                m.Glow = -1.57f;
                m.Gem(V(0,LanternHeight,.329f),V(.092f,.159f,.032f),Gold,4,2,0);
                m.Glow = 0;
                m.Pipe(V(.345f,1.953f,.345f),V(.345f,1.696f,.345f),.015f,Brass,4);
                m.Gem(V(.345f,1.648f,.345f),V(.041f,.09f,.041f),Tile,5,3,0);
                m.Pop();
            }
            m.Pipe(Y(1.924f),Y(1.993f),.485f,Brass,8);
            m.Cone(Y(1.991f),Y(2.258f),.51f,.08f,Tile,8);
            m.Gem(Y(2.282f),V(.092f,.138f,.092f),Gold,5,3,0);
        }

        private void Orchard(MeshDraft m)
        {
            m.Cone(Y(.031f),Y(.456f),.69f,.862f,walnut,10);
            m.Pipe(Y(.101f),Y(.171f),.755f,Brass,10);
            m.Pipe(Y(.377f),Y(.46f),.899f,pine,10);
            m.Pipe(Y(.46f),Y(.484f),.815f,bark,10);
            for (int i = 0; i < 11; i++)
            {
                m.Push(Vector3.zero,Turn(i*360f/11));
                var p = V(0,.515f,.622f);
                m.Gem(p,V(.269f,.188f,.256f),i%2 == 0 ? Leaf : Mint,7,4);
                m.Gem(p+V(.043f,.052f,.177f),V(.122f,.076f,.183f),Mint,6,3,.03f,Rot(24,0,0));
                if (i%3 == 0)
                {
                    for (int k = 0; k < 5; k++)
                        m.Gem(p+Polar(k*1.257f,.102f)+Y(.188f),V(.078f,.054f,.078f),paper,5,3);
                    m.Gem(p+Y(.229f),V(.069f,.058f,.069f),Gold,6,3);
                }
                else
                {
                    m.Gem(p+V(-.06f,.124f,.184f),V(.102f,.114f,.113f),Red,7,5);
                    m.Gem(p+V(.046f,.167f,.11f),V(.085f,.093f,.085f),C(0xfb5c4a),7,4);
                }
                m.Pop();
            }
        }

        public void Bee(MeshDraft m, int rank)
        {
            m.Gem(Vector3.zero,V(.424f,.346f,.477f),Gold,10,6,0);
            m.Pipe(V(0,0,-.211f),V(0,0,-.086f),.397f,bark,12);
            m.Gem(V(0,0,.265f),V(.427f,.33f,.279f),teal,10,6,.022f);
            m.Gem(V(0,0,.309f),V(.389f,.25f,.269f),Ink,10,6,0);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Glow = 1.58f;
                m.Gem(V(.132f*j,.019f,.563f),V(.06f,.101f,.036f),Aqua,7,4);
                m.Glow = 0;
                m.Gem(V(.277f*j,-.064f,.502f),V(.068f,.047f,.057f),Coral,7,3);
                m.Gem(V(.177f*j,-.298f,.069f),V(.097f,.101f,.107f),bark);
                m.Pipe(V(.129f*j,.21f,.25f),V(.288f*j,.431f,.32f),.024f,bark,5);
                m.Gem(V(.288f*j,.431f,.32f),V(.065f,.068f,.069f),Gold,6,4,0);
            }
            for (int i = 0; i < rank; i++)
                m.Block(V((i-(rank-1)*.5f)*.111f,.245f,.417f),V(.074f,.074f,.034f),Gold,Rot(0,0,45));
        }

        public static void BeeWing(MeshDraft m, int side)
        {
            m.Gem(V(.229f*side,0,-.078f),V(.427f,.062f,.158f),C(0xbffbed),8,4,0,Turn(16*side));
            m.Gem(V(.126f*side,-.03f,-.186f),V(.27f,.042f,.118f),C(0x78dfde),7,4,0,Turn(43*side));
            m.Gem(V(.515f*side,.048f,-.171f),V(.086f,.022f,.064f),Gold,6,3,0);
        }

        private void Plinth(MeshDraft m)
        {
            m.Cone(Y(-.024f),Y(.183f),.817f,.76f,Slate,8);
            m.Pipe(Y(.173f),Y(.229f),.736f,Brass,8);
            m.Cone(Y(.215f),Y(.691f),.639f,.427f,teal,8);
            m.Cone(Y(.684f),Y(.839f),.421f,.761f,Iron,8);
            m.Pipe(Y(.827f),Y(.916f),.772f,Gold,8);
            m.Pipe(Y(.914f),Y(.959f),.722f,Ink,8);
            for (int i = 0; i < 8; i++)
            {
                m.Push(Vector3.zero,Turn(22.5f+45*i));
                m.Beam(V(0,.23f,.607f),V(0,.714f,.423f),.103f,.063f,Brass);
                m.Glow = .72f;
                m.Block(V(0,.486f,.529f),V(.133f,.133f,.063f),Aqua,Rot(-21,0,45));
                m.Glow = 0;
                m.Pop();
            }
            m.Glow = 1.03f;
            m.Ring(Y(.973f),Vector3.up,.581f,.045f,Aqua,32);
            m.Ring(Y(.973f),Vector3.up,.331f,.024f,Gold,24);
            m.Glow = 0;
        }

        public void Star(MeshDraft m)
        {
            m.Glow = .56f;
            m.Gem(Vector3.zero,V(.342f,.493f,.342f),Tile,6,2,0);
            m.Glow = 1.24f;
            m.Gem(Vector3.zero,V(.398f,.371f,.398f),C(0xffb661),6,2,0,Turn(30));
            m.Glow = 0;
            for (int side = -1; side <= 1; side+=2)
            {
                m.Push(Vector3.zero,Rot(47,55*side,0));
                for (int j = 0; j < 20; j++)
                    m.Pipe(Polar(j*Mathf.PI/10,.617f),Polar((j+1)*Mathf.PI/10,.617f),.019f,Gold,5);
                m.Glow = 1.3f;
                m.Gem(V(side*.618f,0,0),V(.067f,.073f,.067f),Aqua,6,3);
                m.Glow = 0;
                m.Pop();
            }
        }

        private void Balustrade(MeshDraft m)
        {
            m.Push(V(0,0,Edge));
            m.Block(Y(.217f),V(2.81f,.089f,.124f),bark);
            m.Block(Y(.844f),V(2.86f,.114f,.139f),walnut);
            m.Block(Y(.925f),V(2.84f,.052f,.164f),pine);
            for (int i = -4; i <= 4; i++)
            {
                float x = i*.324f;
                if (Mathf.Abs(i) == 4)
                {
                    m.Block(V(x,.529f,0),V(.193f,1.058f,.192f),bark);
                    m.Block(V(x,1.015f,0),V(.251f,.093f,.249f),Brass);
                    m.Cone(V(x,1.061f,0),V(x,1.219f,0),.183f,0,Tile,4,.7854f);
                }
                else
                {
                    m.Block(V(x,.531f,0),V(.086f,.586f,.09f),oak);
                    m.Block(V(x,.53f,0),V(.163f,.163f,.112f),teal,Rot(0,0,45));
                }
            }
            m.Pop();
        }
    }
}
