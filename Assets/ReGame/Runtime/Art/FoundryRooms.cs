using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static partial class Foundry
    {
        // All changing scenery is outside the rim so that every path has identical clearance.
        public static Transform Room(Transform group, Palette paint, TideRoom room)
        {
            bool heated = room is TideRoom.Kiln or TideRoom.Spindle;
            var frame = new MeshDraft(14000);
            var motion = new MeshDraft(7400);
            var liquid = new MeshDraft();
            var accent = heated ? C(0xff9835) : room == TideRoom.Nest ? C(0xcc85ff) : Aqua;
            int pillars = room == TideRoom.Reef ? 21 : 12;
            var random = new System.Random(5113+(int)room);
            for (int i = 0; i < pillars; i++)
            {
                var rot = Turn((i+.5f)*360f/pillars);
                var p = rot * V(0,0,23.62f);
                frame.Push(p,rot);
                liquid.Push(p,rot);
                motion.Push(p,rot);
                if (room == TideRoom.Reef)
                {
                    frame.Gem(Y(-3),V(3.6f,5.4f,3.3f),Basalt);
                    for (int j = 0; j < 6; j++)
                    {
                        float h = random.Range(2.4f,11.5f);
                        var root = V(random.Range(-2,2),.37f,random.Range(-1,1));
                        var top = root+V(random.Range(-1.78f,1.78f),h,random.Range(-.95f,1.47f));
                        var c = random.OneOf(Jade,Teal,C(0x4e71d4),Violet);
                        frame.Glow = .27f;
                        frame.Cone(root-Y(2.38f),top,.94f,.42f,c,5);
                        frame.Glow = .49f;
                        frame.Cone(top,top+(top-root)*.16f,.42f,0,Shade(c,1.68f),5);
                    }
                    frame.Glow = 0;
                    motion.Glow = 1.12f;
                    motion.Gem(Y(9+1.8f*Mathf.Cos(i*7.3f)),V(.36f,1.57f,.42f),accent,6,2);
                }
                else if (room == TideRoom.Nest)
                {
                    // Ribs of an even older leviathan curve out over the lair.
                    var a = Y(-7);
                    var b = V(0,5.2f,-.21f);
                    var c = V(0,10,-1);
                    var d = V(0,14,-5);
                    var e = V(0,15,-10);
                    frame.Cone(a,b,2.6f,1.58f,Basalt,7);
                    frame.Cone(b,c,1.58f,1.18f,Slate,7);
                    frame.Cone(c,d,1.18f,.72f,Metal,7);
                    frame.Cone(d,e,.72f,0,Steel,7);
                    frame.Cone(b-Y(1.33f),b,1.84f,1.9f,Copper,7);
                    frame.Glow = .94f;
                    frame.Pipe(b-Y(.66f),b-Y(.42f),1.96f,accent,7);
                    frame.Gem(c,V(1.31f,1.79f,1.32f),accent,6,2,0);
                    frame.Glow = 0;
                    motion.Glow = .67f;
                    motion.Gem(V(0,17,-14),V(.41f,1.41f,.42f),accent,5,2);
                }
                else
                {
                    float h = room == TideRoom.Spindle ? 10.3f : i%2 == 0 ? 8.37f : 14.45f;
                    frame.Cone(Y(-11),Y(h),2.58f,1.91f,Basalt,8);
                    frame.Cone(Y(h-2.3f),Y(h-.32f),1.94f,2.56f,heated ? Copper : Slate,8);
                    frame.Pipe(Y(h-.42f),Y(h),2.74f,Bronze,8);
                    frame.Pipe(Y(-1.35f),Y(-.81f),2.79f,Brass,8);
                    frame.Glow = .7f;
                    frame.Pipe(Y(h-3.21f),Y(h-2.48f),2.28f,accent,8);
                    frame.Glow = 0;
                    if (room != TideRoom.Spindle)
                    {
                        float w = heated ? 1.14f : 2.98f;
                        frame.Block(V(0,h-.84f,-2.07f),V(w+.48f,1.53f,1.74f),Deep);
                        Curtain(liquid,V(0,h-.31f,-2.98f),w,heated ? C(0xfc531d) : C(0x40c7dd));
                        frame.Cone(Y(h),Y(h+3.6f),1.52f,.09f,Deep);
                        frame.Glow = 1;
                        frame.Gem(Y(h+2.66f),V(.6f,1.62f,.62f),accent,6,2);
                        frame.Glow = 0;
                    }
                    else
                    {
                        for (int row = 0; row < 3; row++)
                        {
                            frame.Ring(Y(h+row*.77f),Y(1),2.73f-row*.34f,.47f,Copper,18);
                            frame.Glow = .77f;
                            frame.Pipe(Y(h),Y(h+1.84f),.65f,accent,8);
                            frame.Glow = 0;
                        }
                        frame.Cone(Y(h+1.8f),Y(h+3.7f),1.38f,0,Gold,8);
                    }
                    motion.Block(V(0,12.37f,-5),V(2.15f,1.7f,2.53f),Copper);
                    motion.Glow = .94f;
                    motion.Block(V(0,12.39f,-5.02f),V(2.36f,.26f,2.67f),accent);
                    motion.Glow = 0;
                }
                frame.Pop();
                liquid.Pop();
                motion.Pop();
            }
            motion.Glow = .67f;
            float radius = room == TideRoom.Nest ? 9.74f : 17.9f;
            float height = room == TideRoom.Nest ? 17.1f : 12.48f;
            motion.Ring(Y(height),Vector3.up,radius,.23f,accent,80);
            motion.Ring(Y(height+.43f),Vector3.up,radius-.33f,.093f,accent,80);
            if (room == TideRoom.Spindle)
            {
                for (int i = 0; i < 36; i++)
                {
                    motion.Push(default,Turn(10*i));
                    motion.Beam(V(0,12.7f,18),V(-1.7f,14.24f,15.26f),.26f,.34f,Gold);
                    motion.Beam(V(-1.7f,14.24f,15.26f),V(.27f,15.64f,13.3f),.26f,.34f,Cream);
                    motion.Pop();
                }
                motion.Ring(Y(15.6f),Vector3.up,13.6f,.42f,Gold,72);
            }
            frame.Spawn(group,"Machinery",paint.Surface,false,false);
            if (liquid.Count > 0) liquid.Spawn(group,"Discharge",paint.Tide,false,false);
            return motion.Spawn(group,"Rotor",paint.Surface,false,false);
        }
    }
}
