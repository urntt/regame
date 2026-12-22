#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        // The player builds from a fresh island with walking and direct input. No seeded materials.
        private IEnumerator CabinReview()
        {
            reviewEpoch = Now;
            yield return Click(ActionId.Begin);
            Ticks(42);
            Require(NeedsFirstSteps && !hasLooked && !hasWalked,"first landing hints");
            yield return Snap("landing");
            Dispatch(ActionId.Hints);
            Require(!NeedsFirstSteps,"respect hidden hints on a new island");
            Dispatch(ActionId.Hints);
            LookAt(V(12,1,-9));
            Require(NeedsFirstSteps && hasLooked && !hasWalked,"recognize the first camera turn");
            yield return Snap("turn");
            VisitSite(-6,-3,Item.Wood);
            Require(!NeedsFirstSteps && hasWalked && hasLooked,"retire movement hints");
            VisitSite(-12,-7,Item.Wood);
            VisitSite(-14,-1,Item.Stone);
            VisitSite(-14,3,Item.Wood);
            VisitSite(-5.5f,2.6f,Item.Stone);
            JourneyAt(Goal.Bench);
            Walk(V(-1.93f,0,0));
            StartBuild(-2,0);
            Assemble(Piece.Bench,-2,0,1);
            JourneyAt(Goal.Roof);
            Site tree = level.Nearest(Item.Wood,V(7,0,-1));
            Material normal = tree.Model.GetComponent<Renderer>().sharedMaterial;
            Walk(V(6,0,-4.59f));
            StartBuild(2,0);
            Simulate(new PlayerInput { Blueprint = true, Palette = true });
            var porch = new CabinPlan(2,0,2);
            Require(blueprint != null && blueprint.Plan.Equals(porch) && finish == Finish.Lagoon && !fixedPlot,
                "orient the doorway toward the builder");
            Require(tree.Faded && tree.Available && tree.Model.GetComponent<Collider>().enabled,
                "see the preview without removing natural resources");
            yield return Snap("site");
            Ticks(13,new PlayerInput { Move = Vector2.down });
            LookAt(V(6,2.84f,0));
            Require(blueprint.Plan.Equals(porch),"lift view to see the roof from the same site");
            var ridge = eyes.WorldToViewportPoint(V(6,Cabin.Deck+Cabin.WallTop+1.14f,-Cabin.Edge));
            Require(ridge.y < 1 && ridge.y > 0 && ridge.z > 0,"full gable in first person after stepping back");
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Snap("outline");
            if (En) Dispatch(ActionId.Language);
            Simulate(new PlayerInput { Build = true });
            Require(!tree.Faded && tree.Model.GetComponent<Renderer>().sharedMaterial == normal,
                "restore the preview material on exit");
            Walk(V(6,0,-4.59f));
            StartBuild(2,0);
            Simulate(new PlayerInput { Blueprint = true });
            LookAt(Building.Foundation(1,0));
            Simulate(new PlayerInput { Rotate = true });
            Require(!tree.Faded && tree.Available,"restore the last site when moving the plan");
            Require(blueprint.Layout == Result.OffGrid,"reserve the whole staircase outside the house");
            int before = game.Bag(Item.Wood);
            Simulate(new PlayerInput { Attack = true });
            Require(game.Buildings.Count == 1 && before == game.Bag(Item.Wood),"invalid footprint spends nothing");
            yield return Snap("blocked");
            LookAt(Building.Foundation(2,0));
            Ticks(3,new PlayerInput { Rotate = true });
            for (int i = 0; i < CabinPlan.Steps && placement == Result.Ok; i++)
            {
                Simulate(new PlayerInput { Attack = true });
                Ticks(14,new PlayerInput { Held = true });
                CheckRoute(game.Buildings.Count == 2+i,"one piece per click");
                if (i == 0)
                {
                    Simulate(new PlayerInput { Rotate = true });
                    Require(fixedPlot && blueprint.Plan.Equals(porch),"preserve the chosen plot and orientation");
                    Require(!tree.Available && !tree.Model.gameObject.activeSelf,"building now covers the tree");
                    yield return Snap("porch");
                }
            }
            Require(building && fixedPlot && placement == Result.NeedItems,"pause at first unaffordable part");
            int partialCount = blueprint.Installed;
            yield return Snap("short");
            Simulate(new PlayerInput { Track = true });
            Ticks(20);
            Require(!building && tracking?.House != null && ActivePlan?.Need == SupplyNeed.Material,
                "pin exactly the remaining cabin supplies");
            yield return Snap("supply");
            Simulate(new PlayerInput { Build = true });
            Require(fixedPlot && placement == Result.NeedItems,"keep current goal while checking an unfinished cabin");
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Snap("pinned");
            if (En) Dispatch(ActionId.Language);
            Simulate(new PlayerInput { Build = true });
            VisitSite(6.1f,6,Item.Stone);
            VisitSite(10,5,Item.Wood);
            Require(ActivePlan?.Need == SupplyNeed.None,"collect the missing supplies");
            Simulate(new PlayerInput { Build = true });
            Require(fixedPlot && placement == Result.OutOfRange,"reject remote construction");
            Simulate(new PlayerInput { Attack = true });
            Require(blueprint.Installed == partialCount,"remote click leaves layout intact");
            Simulate(new PlayerInput { Build = true });
            Ticks(10);
            Walk(V(6,0,-4.59f));
            LookAt(V(6,1.7f,0));
            Simulate(new PlayerInput { ChangeView = true });
            Simulate(new PlayerInput { Build = true });
            Ticks(26);
            Require(hero.Third && fixedPlot && blueprint.Plan.Equals(porch) && blueprint.Installed == partialCount,
                "resume in third person");
            yield return Snap("resume");
            for (int i = partialCount; i < CabinPlan.Steps; i++)
            {
                CheckRoute(placement == Result.Ok,$"resume at step {i}: {placement}");
                Simulate(new PlayerInput { Attack = true });
                Ticks(15);
            }
            Require(!building && !tracking.HasValue && game.Survey(porch).Complete &&
                game.Buildings.Count == 8 && game.Done(Goal.Roof),"finish and release the blueprint");
            yield return Snap("complete");
            Simulate(new PlayerInput { ChangeView = true });
            var door = level.Find(Piece.Door);
            Walk(door.Position,2.05f);
            Require(fixture == door && door.Style == Finish.Lagoon,"reach the planned doorway");
            Simulate(new PlayerInput { Action = true });
            Ticks(26);
            Ticks(43,new PlayerInput { Move = Vector2.up });
            Ticks(12);
            Require(hero.Position.y > .52f && hero.Position.z > -1.22f,"walk up the steps and into the cabin");
            yield return Snap("inside");
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Ticks(30);
            Require(!NeedsFirstSteps && !building && !tracking.HasValue && game.Survey(porch).Complete &&
                game.Lookup(door.Id).Value.Open,"restore cabin as ordinary modular pieces");
        }
    }
}
#endif
