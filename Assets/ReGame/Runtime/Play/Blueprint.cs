using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private CabinProgress blueprint;
        private bool fixedPlot, facingPlot;

        private void BeginBlueprint(CabinPlan? pinned = null)
        {
            salvageProgress = 0;
            fixedPlot = pinned.HasValue;
            facingPlot = true;
            targeted = level.Intersect(hero.Ray,hero.Head,BuildReach);
            var hit = AimPart(true);
            orientation = pinned?.Face ?? ((Mathf.RoundToInt(hero.Yaw/90)+2)&3);
            if (!pinned.HasValue)
            {
                foreach (var piece in game.Buildings)
                {
                    if (!piece.At(hit.X,hit.Z) || piece.Kind is not (Piece.Door or Piece.Stairs)) continue;
                    orientation = piece.Face;
                    break;
                }
            }
            blueprint = game.Survey(pinned ?? new CabinPlan(hit.X,hit.Z,orientation));
        }

        private void EndBlueprint()
        {
            level?.PreviewPlot(null);
            blueprint = null;
            fixedPlot = false;
        }

        private string PlanAdvice()
        {
            if (blueprint.Complete) return T("这间小屋已完工。移向另一处空地。","This cabin is complete. Aim at a new site.");
            if (blueprint.Layout == Result.OffGrid)
                return T($"小屋和门外台阶都要在小路两侧的草地上。按 {Hot(Bind.Rotate)} 转向。",$"Keep the cabin and steps on buildable grass. Press {Hot(Bind.Rotate)} to turn.");
            if (blueprint.Layout == Result.Occupied)
                return T($"小屋或台阶会碰到建筑。按 {Hot(Bind.Rotate)} 转向，或换个位置。",$"The cabin or steps overlap another part. Rotate with {Hot(Bind.Rotate)} or move.");
            if (placement == Result.NeedItems)
            {
                if (Following(new PlanTarget(blueprint.Plan)))
                    return T($"按 {Hot(Bind.Build)} 暂停建造，跟随标记补齐用料。",$"Press {Hot(Bind.Build)} to leave and follow the supply marker.");
                return T($"这一步材料不足。按 {Hot(Bind.Track)} 追踪剩余用料，离开建造。",$"Missing materials. Press {Hot(Bind.Track)} to track supplies and leave build mode.");
            }
            if (placement == Result.Blocked)
                return T("往后退几步，给小屋和台阶留出空间。","Step back to leave room for the cabin and stairs.");
            if (!facingPlot || placement == Result.OutOfRange)
                return T($"靠近并面朝选好的地基，按 {Hot(Bind.Assist)} 取消图纸。",$"Move closer and face the foundation. Press {Hot(Bind.Assist)} to leave the plan.");
            if (placement != Result.Ok) return Reason(placement);
            if (!fixedPlot) return T($"用 {Hot(Bind.Rotate)} 选择入口方向，左键放置第一件。",$"Rotate the entrance with {Hot(Bind.Rotate)}. Click to place the first part.");
            return T("左键放置高亮构件。随时可以离开，已建部分会保留。","Click to place the highlighted part. Finished pieces stay when you leave.");
        }

        private void ChooseStep()
        {
            int index = blueprint.Complete ? 0 : blueprint.NextIndex;
            plan = blueprint.Plan.Step(index,finish);
            part = plan.Kind;
            Vector3 delta = Building.Foundation(plan.X,plan.Z)-hero.Position;
            facingPlot = !fixedPlot || delta.Flat().sqrMagnitude < 2.25f ||
                Vector3.Dot(hero.Facing,delta.Flat().normalized) > .30f;
            placement = blueprint.Layout != Result.Ok ? blueprint.Layout :
                blueprint.Complete ? Result.Occupied : !facingPlot ? Result.OutOfRange : CanPlace(plan);
        }

        private void BlueprintStep(PlayerInput cmd)
        {
            if (!fixedPlot)
            {
                if (cmd.Rotate) orientation = (orientation+1)&3;
                targeted = level.Intersect(hero.Ray,hero.Head,BuildReach);
                var hit = AimPart(true);
                blueprint = game.Survey(new CabinPlan(hit.X,hit.Z,orientation));
            }
            ChooseStep();
            if (cmd.Track)
            {
                if (blueprint.Layout != Result.Ok || blueprint.Complete) sounds.Sound(Cue.Denied);
                else
                {
                    ToggleTracking();
                    if (tracking?.House != null) { BuildMode(false); return; }
                }
            }
            if (cmd.Attack && !cmd.HeldSalvage && !cmd.Action)
            {
                if (placement != Result.Ok) sounds.Sound(Cue.Denied);
                else if (PlaceOne())
                {
                    fixedPlot = true;
                    blueprint = game.Survey(blueprint.Plan);
                    if (blueprint.Complete)
                    {
                        BuildMode(false);
                        sounds.Sound(Cue.Progress);
                        Notify(T($"小屋完工   ·   靠近门按 {Hot(Bind.Use)} 开门",$"Cabin complete   ·   Press {Hot(Bind.Use)} at the door"),Honey,4.5f);
                        return;
                    }
                    ChooseStep();
                }
            }
            bool nearby = placement != Result.OutOfRange && Construction.InBounds(plan.X,plan.Z);
            ShowPart(0,nearby && !blueprint.Complete);
            if (!nearby || blueprint.Complete) return;
            if (!fixedPlot) Grid();
            CabinDrawing.Outline(fx.Hints,blueprint,worldTime);
        }
    }
}
