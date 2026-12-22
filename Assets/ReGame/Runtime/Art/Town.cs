using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class Town
    {
        private static readonly Color32 Stucco = C(0xffddae);
        private static readonly Color32 Tile = C(0xc74535);
        private static readonly Color32 Timber = C(0x693a33);
        private static readonly Color32 Cobalt = C(0x264b6d);

        private static void Window(MeshDraft m, Vector3 p, Color32 paint, float size = 1)
        {
            m.Push(p,default,size);
            m.Block(Vector3.zero,V(1.23f,1.68f,.17f),Bark);
            m.Block(V(0,.02f,.104f),V(1.06f,1.49f,.08f),Cobalt);
            m.Glow = .62f;
            m.Block(V(0,.021f,.153f),V(.89f,1.32f,.023f),C(0xffba5a));
            m.Glow = 0;
            m.Block(V(0,0,.185f),V(.076f,1.55f,.069f),Walnut);
            m.Block(V(0,.192f,.185f),V(1.05f,.077f,.07f),Walnut);
            m.Block(V(0,-.825f,.171f),V(1.57f,.124f,.46f),Pine);
            m.Block(V(0,.883f,.138f),V(1.50f,.127f,.457f),Timber,Rot(14,0,0));
            for (int i = -1; i <= 1; i+=2)
            {
                m.Block(V(i*.804f,.03f,.072f),V(.362f,1.491f,.128f),paint);
                for (int j = -1; j <= 1; j+=2)
                    m.Block(V(i*.804f,j*.46f,.149f),V(.376f,.097f,.089f),Shade(paint,.72f));
            }
            m.Pop();
        }

        private static void Door(MeshDraft m, Color32 paint)
        {
            m.Block(V(0,1.51f,.172f),V(2.01f,2.95f,.22f),Walnut);
            m.Block(V(0,1.45f,.281f),V(1.68f,2.80f,.086f),Ink);
            for (int k = -2; k <= 2; k++)
                m.Block(V(k*.313f,1.391f,.344f),V(.292f,2.57f,.065f),paint);
            for (int j = 0; j < 2; j++)
                m.Block(V(0,.47f+j*1.78f,.396f),V(1.631f,.155f,.091f),Shade(paint,.65f));
            m.Block(V(0,1.872f,.393f),V(.597f,.597f,.077f),Brass,Rot(0,0,45));
            m.Glow = .63f;
            m.Block(V(0,1.872f,.445f),V(.413f,.413f,.077f),Gold,Rot(0,0,45));
            m.Glow = 0;
            m.Gem(V(.524f,1.22f,.442f),Vector3.one*.098f,Gold);
            m.Block(V(0,.11f,.336f),V(2.28f,.214f,.736f),Sandstone);
            m.Block(V(0,3.16f,.456f),V(2.73f,.215f,1.413f),paint,Rot(13,0,0));
            m.Block(V(0,2.993f,1.162f),V(2.84f,.146f,.172f),Timber);
        }

        // Half-timbered gables and shutters face local +Z. A single solid collider is used for the closed shell.
        public static void House(Transform wall, Palette palette, int style)
        {
            var m = new MeshDraft(16000);
            Color32 roof = (style % 3) switch { 0 => Tile, 1 => Teal, _ => Cobalt };
            Color32 paint = style%2 == 1 ? C(0xcf3f35) : Teal;
            Color32 plaster = style%3 == 2 ? C(0xffcc8c) : Stucco;
            int floors = style == 0 || style == 4 ? 1 : style == 6 ? 3 : 2;
            float top = 3.61f+(floors-1)*3.048f;
            m.Block(Y(top*.5f-.46f),V(7.64f,top+.92f,6.22f),plaster);
            m.Block(Y(.141f),V(7.84f,.749f,6.437f),Sandstone);
            Box(wall,Y((top+1.69f)*.5f),V(7.94f,top+2.12f,6.54f));
            for (int side = 0; side < 4; side++)
            {
                bool gable = (side%2) == 0;
                float width = gable ? 3.84f : 3.11f;
                m.Push(Vector3.zero,Turn(side*90));
                m.Push(V(0,0,gable ? 3.141f : 3.84f));
                m.Block(Y(top-.12f),V(width*2+.29f,.239f,.173f),Bark);
                for (int i = -1; i <= 1; i+=2)
                {
                    m.Block(V(i*width,top*.5f,0),V(.242f,top,.224f),Timber);
                    m.Block(V(i*1.29f,top*.5f,0),V(.18f,top,.156f),Walnut);
                }
                for (int floor = 0; floor < floors; floor++)
                {
                    float y = floor*3.048f;
                    if (side != 0 || floor != 0) Window(m,Y(y+1.926f),paint);
                    else Door(m,paint);
                    for (int i = -1; i <= 1; i+=2)
                    {
                        if (gable) Window(m,V(i*2.53f,y+1.902f,0),paint,.914f);
                        else
                        {
                            m.Beam(V(i*1.35f,y+.602f,.083f),V(i*3.05f,y+3.31f,.083f),.13f,.21f,Walnut);
                            m.Beam(V(i*3.05f,y+.602f,.073f),V(i*1.35f,y+3.31f,.073f),.125f,.208f,Walnut);
                        }
                    }
                    m.Block(Y(y+.523f),V(2*width+.23f,.231f,.252f),Bark);
                    if (side == 0 && floor > 0 && floor == floors-1)
                    {
                        m.Block(V(0,y+.84f,.486f),V(4.35f,.215f,1.04f),Oak);
                        for (int i = -5; i <= 5; i++)
                            m.Block(V(i*.403f,y+1.218f,.92f),V(.113f,.824f,.116f),Walnut);
                        m.Block(V(0,y+1.67f,.912f),V(4.32f,.13f,.135f),Oak);
                        for (int i = -1; i <= 1; i+=2) Market.Flowers(m,V(i*1.518f,y+.96f,.487f),1.01f);
                    }
                }
                if (gable)
                {
                    m.Tri(V(-3.94f,top-.05f,0),V(3.94f,top-.05f,0),Y(top+3.43f),plaster,Vector3.forward);
                    for (int i = -1; i <= 1; i+=2)
                        m.Beam(V(i*3.92f,top-.1f,.05f),V(0,top+3.36f,.05f),.19f,.217f,Bark);
                    Window(m,Y(top+1.25f),paint,.88f);
                }
                m.Pop();
                m.Pop();
            }
            var peak = Y(top+3.53f);
            for (int i = -1; i <= 1; i+=2)
            {
                var lip = V(i*4.52f,top-.45f,0);
                for (int row = 0; row < 9; row++)
                {
                    Vector3 a = Vector3.Lerp(lip,peak,row/9f);
                    Vector3 b = Vector3.Lerp(lip,peak,(row+1)/9f);
                    m.Block((a+b)*.5f,V(.825f,.146f,7.61f),Shade(roof,1-row%2*.09f),Rot(0,0,-i*35.54f));
                }
                for (int j = -1; j <= 1; j+=2)
                    m.Beam(lip+V(0,0,j*3.815f),peak+V(0,0,j*3.815f),.243f,.333f,Timber);
                m.Block(lip,V(.327f,.303f,7.86f),Walnut);
            }
            m.Block(peak,V(.42f,.406f,7.978f),Shade(roof,.74f));
            m.Block(V(-2.32f,top+2.27f,-.65f),V(.762f,3.12f,.866f),Sandstone);
            m.Block(V(-2.32f,top+3.67f,-.65f),V(.976f,.365f,1.08f),Walnut);
            m.Block(V(-2.32f,top+3.87f,-.65f),V(.684f,.08f,.762f),Ink);
            m.Spawn(wall,"Townhouse",palette.Surface);
        }

        public static Transform[] Tower(Transform root, Palette palette)
        {
            var hands = new Transform[4];
            var m = new MeshDraft(12000);
            m.Cone(Y(-.56f),Y(11),3.47f,2.97f,Stucco,8,Mathf.PI/8);
            m.Cone(Y(-.56f),Y(1.05f),3.74f,3.55f,C(0x9f7b66),8,Mathf.PI/8);
            Capsule(root,3.22f,17,-.55f);
            for (int j = 0; j < 8; j++)
            {
                m.Push(Vector3.zero,Turn(45*j));
                m.Beam(V(1.327f,.84f,3.17f),V(1.11f,11,2.672f),.238f,.273f,Timber);
                m.Push(V(0,0,3.09f));
                if (j%2 == 0) Door(m,Teal);
                else Window(m,Y(2.35f),Tile,.93f);
                m.Pop();
                Window(m,V(0,5.479f,2.99f),Teal,.911f);
                if (j%2 == 0)
                {
                    var face = V(0,8.966f,3.047f);
                    m.Pipe(face-Vector3.forward*.406f,face,1.333f,Cobalt,24);
                    m.Glow = -1.68f;
                    m.Ring(face+Vector3.forward*.026f,Vector3.forward,1.268f,.102f,Gold);
                    for (int k = 0; k < 12; k++)
                    {
                        var tick = Rot(0,0,30*k);
                        m.Block(face+tick*Y(.986f)+Vector3.forward*.046f,V(.086f,.212f,.126f),Cream,tick);
                    }
                    m.Beam(face+Vector3.forward*.047f,face+V(.337f,-.589f,.068f),.123f,.135f,Paper);
                    m.Gem(face+Vector3.forward*.118f,Vector3.one*.139f,Gold);
                    m.Glow = 0;
                    var minute = new MeshDraft { Glow = -1.54f };
                    minute.Block(Y(.384f),V(.086f,1.075f,.081f),Gold);
                    minute.Gem(Y(.882f),V(.113f,.173f,.063f),Cream,4,2,0);
                    Transform hand = minute.Spawn(root,"Minute hand",palette.Surface);
                    hand.localPosition = Turn(45*j)*(face+Vector3.forward*.139f);
                    hands[j/2] = hand;
                }
                m.Pipe(V(1.396f,11.167f,2.856f),V(1.396f,14.218f,2.856f),.193f,Walnut,6);
                m.Pop();
            }
            for (int j = 0; j < 3; j++)
                m.Cone(Y(3.81f+j*3.47f),Y(4.19f+j*3.47f),3.47f,3.86f,Walnut,8,Mathf.PI/8);
            m.Glow = .65f;
            m.Cone(Y(11.21f),Y(14.325f),1.858f,1.435f,Gold,8);
            m.Glow = 0;
            m.Cone(Y(13.941f),Y(14.27f),4.336f,3.946f,Cobalt,8,Mathf.PI/8);
            m.Cone(Y(14.23f),Y(17.74f),4,1.46f,Teal,8,Mathf.PI/8);
            m.Cone(Y(17.62f),Y(21.7f),1.573f,.123f,LightTeal,8,Mathf.PI/8);
            m.Cone(Y(17.42f),Y(17.72f),1.839f,1.664f,Gold,8,Mathf.PI/8);
            m.Gem(Y(21.82f),V(.428f,.896f,.428f),Gold,8,3);
            m.Pipe(Y(21.99f),Y(24.3f),.072f,Bark);
            m.Wind = .69f;
            m.Tri(Y(24.3f),Y(22.97f),V(4,23.84f,.2f),Red,Coral,Gold,Vector3.back,true);
            m.Spawn(root,"Belfry",palette.Surface);
            return hands;
        }
    }
}
