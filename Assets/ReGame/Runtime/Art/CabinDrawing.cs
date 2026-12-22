using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Cabin;

namespace ReGame
{
    /// <summary>Draw only the unbuilt parts of the selected room, in the same coordinates as the cabin kit.</summary>
    internal static class CabinDrawing
    {
        public static void Outline(MeshDraft m, CabinProgress survey, float time)
        {
            var plot = survey.Plan;
            var basePoint = Building.Foundation(plot.X,plot.Z);
            bool valid = survey.Layout == Result.Ok;
            Color32 line = valid ? C(0xb4fff8,165) : C(0xff8965,180);
            Color32 glass = valid ? C(0x3dcde8,41) : C(0xee6f51,39);
            Color32 front = valid ? C(0xffe393,235) : C(0xff735d,208);
            void EdgeLine(Vector3 a, Vector3 b) => m.Beam(a,b,.028f,.028f,line);
            for (int i = 0; i < CabinPlan.Steps; i++)
            {
                if (survey.Includes(i) || i == survey.NextIndex) continue;
                Structure piece = plot.Step(i);
                m.Push(basePoint,Turn(piece.Face*90));
                var a = V(-Edge,Deck,Edge);
                var b = V(Edge,Deck,Edge);
                var c = b+Y(WallTop);
                var d = a+Y(WallTop);
                switch (piece.Kind)
                {
                    case Piece.Door:
                    case Piece.Wall:
                        EdgeLine(a,d);
                        EdgeLine(d,c);
                        EdgeLine(b,c);
                        if (piece.Kind == Piece.Door)
                        {
                            var left = V(-DoorHalf,Deck,Edge);
                            var right = V(DoorHalf,Deck,Edge);
                            m.Beam(left,left+Y(DoorHeight),.049f,.049f,front);
                            m.Beam(right,right+Y(DoorHeight),.049f,.049f,front);
                            m.Beam(left+Y(DoorHeight),right+Y(DoorHeight),.049f,.049f,front);
                            m.Quad(a,left,left+Y(WallTop),d,glass);
                            m.Quad(right,b,c,right+Y(WallTop),glass);
                        }
                        else
                        {
                            m.Quad(a,b,c,d,glass);
                            var p = a+V(.46f,.77f,0);
                            var q = b+V(-.46f,.77f,0);
                            EdgeLine(p,q);
                            EdgeLine(p+Y(1.12f),q+Y(1.12f));
                            EdgeLine((p+q)*.5f,(p+q)*.5f+Y(1.12f));
                        }
                        break;
                    case Piece.Stairs:
                        for (int step = 0; step < StepCount; step++)
                        {
                            Vector3 center = V(0,Deck-step*StepRise,Edge+(step+.5f)*StepRun);
                            m.Block(center,V(1.95f,.045f,StepRun),glass);
                            center.z += StepRun*.5f;
                            m.Beam(center-Vector3.right,center+Vector3.right,.04f,.04f,front);
                        }
                        break;
                    case Piece.Roof:
                        var peak = V(0,Deck+WallTop+1.14f,Edge);
                        var back = Vector3.back*Rules.Tile;
                        EdgeLine(peak,peak+back);
                        for (int side = 0; side < 2; side++)
                        {
                            var end = side == 0 ? c : d;
                            EdgeLine(end,peak);
                            EdgeLine(end+back,peak+back);
                            m.Quad(end,end+back,peak+back,peak,glass);
                        }
                        break;
                }
                m.Pop();
            }
            // A moving chevron marks the entrance even when the next step is the rear wall.
            m.Push(basePoint,Turn(plot.Face*90));
            float z = Edge+StepRun*StepCount+.54f+.13f*Mathf.Sin(time*3.4f);
            var tip = V(0,.072f,z);
            m.Beam(tip+V(-.39f,0,.32f),tip,.086f,.05f,front);
            m.Beam(tip+V(.39f,0,.32f),tip,.086f,.05f,front);
            m.Pop();
        }
    }
}
