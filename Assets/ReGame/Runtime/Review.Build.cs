#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void FacePlot(int x, int z, float distance = 4.2f, float yaw = 0, bool third = false)
        {
            if (!building) BuildMode(true);
            Approach(Building.Foundation(x,z),distance,yaw,third);
        }

        private void SelectPart(Piece id, int face)
        {
            if (Furnishing != (id >= Piece.Bed)) Ticks(1,new PlayerInput { BuildPage = true });
            Ticks(1,new PlayerInput { Slot = PartSlot(id) });
            Require(part == id,"select " + id);
            for (int i = 0; i < 4 && plan.Face != face; i++) Ticks(1,new PlayerInput { Rotate = true });
        }

        private void Assemble(Piece id, int x, int z, int face = 0)
        {
            SelectPart(id,face);
            Require(plan.At(x,z) && plan.Face == face,$"snap {id} at {x},{z} face {face} (saw {plan.X},{plan.Z} face {plan.Face})");
            int before = game.Buildings.Count;
            Ticks(1,new PlayerInput { Attack = true });
            CheckRoute(game.Buildings.Count == before+1,$"install {id} at {x},{z} ({placement})");
            Ticks(8);
        }

        private void OpenFixture(Piece kind, float distance = 2.88f, float yaw = 0, bool third = false)
        {
            if (building) BuildMode(false);
            var obj = level.Find(kind);
            Require(obj != null,"found " + kind);
            Approach(obj.Position,distance,yaw,third);
            Require(fixture == obj,"in reach " + kind);
            Step(new PlayerInput { Action = true },1f/60);
        }

        private void Supply()
        {
            // Controlled supplies isolate spatial tests from economy pacing and natural regrowth.
            for (int i = 0; i < 19; i++)
            {
                game.Gather(Item.Wood);
                game.Gather(Item.Stone);
                game.Gather(Item.Iron);
                game.Gather(Item.Crystal);
                game.Loot(Beast.Moss,out _,out _,out _);
            }
            RefreshStats();
            notices.Clear();
        }

        private IEnumerator PlansReview()
        {
            Harvest(Item.Wood);
            Harvest(Item.Wood,true);
            Harvest(Item.Stone,true);
            Harvest(Item.Stone);
            FacePlot(-2,0);
            Assemble(Piece.Bench,-2,0,2);
            BuildMode(false);
            Ticks(40);
            Require(ActivePlan?.Need == SupplyNeed.Material && ActivePlan?.Required.Item == Item.Wood &&
                ActivePlan.Value.Required.Count-game.Bag(Item.Wood) == 2,"exact timber deficit for the first shelter");
            yield return Snap("shortfall");
            Harvest(Item.Wood);
            FacePlot(2,0);
            SelectPart(Piece.Roof,2);
            Ticks(1,new PlayerInput { Track = true });
            BuildMode(false);
            Ticks(4);
            Require(tracking?.Part == Piece.Roof && ActivePlan?.Step.Part == Piece.Floor,"pin roof and suggest foundation");
            FacePlot(2,0);
            Require(part == Piece.Floor,"preselect foundation");
            Assemble(Piece.Floor,2,0);
            Require(ActivePlan?.Step.Part == Piece.Wall,"suggest supporting wall");
            Assemble(Piece.Door,2,0,2);
            Require(ActivePlan?.Step.Part == Piece.Roof,"door supports roof");
            Assemble(Piece.Roof,2,0);
            Require(!tracking.HasValue && game.Done(Goal.Roof),"return to journey after building");
            OpenFixture(Piece.Bench);
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Click(new ActionKey(ActionId.Recipe,(int)Recipe.DawnBlade));
            yield return Click(ActionId.Pin);
            Require(ActivePlan?.Step.Craft == Recipe.IronBlade && ActivePlan?.Need == SupplyNeed.Discovery,
                "resolve three tiers of prerequisites");
            yield return Snap("track-recipe");
            Back();
            hero.Warp(level.Entry);
            Ticks(36);
            yield return Snap("tracked");
            Ticks(1,new PlayerInput { Map = true });
            Require(destination == Region.Wilds,"preselect resource source on map");
            yield return Click(ActionId.Travel);
            Ticks(44);
            Require(ActivePlan?.Required.Item == Item.Iron && SupplyPoint(ActivePlan.Value).HasValue,
                "locate ore on the correct island");
            yield return Snap("ore-trail");
            Ticks(1,new PlayerInput { Track = true });
            Require(!tracking.HasValue && game.CurrentGoal == Goal.Harbor,"cancel via T");
        }

        private IEnumerator BuildingReview()
        {
            Supply();
            FacePlot(2,0);
            SelectPart(Piece.Floor,0);
            yield return Snap("preview");
            Assemble(Piece.Floor,2,0);
            int before = game.Bag(Item.Wood);
            Ticks(1,new PlayerInput { Attack = true });
            Require(game.Bag(Item.Wood) == before,"blocked placement keeps materials");
            SelectPart(Piece.Roof,0);
            Require(placement == Result.NeedsWall,"roof support feedback");
            Assemble(Piece.Wall,2,0);
            Assemble(Piece.Wall,2,0,1);
            Assemble(Piece.Wall,2,0,3);
            Assemble(Piece.Door,2,0,2);
            Assemble(Piece.Roof,2,0);
            Assemble(Piece.Stairs,2,0,2);
            BuildMode(false);
            hero.Warp(V(1.42f,0,-7.5f),33,-3);
            Ticks(32);
            AgeNotices(5);
            alertTime = 0;
            yield return Snap("cottage");
            worldClock = Atmosphere.DayLength*.49f;
            yield return Snap("evening");
            FacePlot(-1,-1,4.72f,41);
            SelectPart(Piece.Chest,0);
            yield return Snap("evening-build");
            worldClock = 0;
            OpenFixture(Piece.Door,2.02f);
            Ticks(23);
            Require(game.Lookup(fixture.Id).Value.Open,"door opens");
            Ticks(39,new PlayerInput { Move = Vector2.up });
            Ticks(12);
            Require(hero.Position.y > .52f && hero.Position.z > -1.22f,"walk up steps and through door");
            yield return Snap("inside");
            FacePlot(-2,0,4.85f,90,true);
            Assemble(Piece.Bench,-2,0,3);
            OpenFixture(Piece.Bench,2.6f,90,true);
            Require(page == Page.Craft,"workbench opens");
            yield return Snap("bench");
            yield return Click(new ActionKey(ActionId.Recipe,(int)Recipe.IronBlade));
            yield return Click(ActionId.Craft);
            Require(game.Blade == 1,"craft equips sword");
            yield return Click(new ActionKey(ActionId.Recipe,(int)Recipe.IronCoat));
            yield return Click(ActionId.Craft);
            Require(game.Coat == 1,"equip new armor");
            Back();
            FacePlot(-3,0,4.1f,0,true);
            Assemble(Piece.Chest,-3,0,2);
            OpenFixture(Piece.Chest);
            Require(page == Page.Storage,"chest opens");
            yield return Click(new ActionKey(ActionId.Item,(int)Item.Iron));
            yield return Click(new ActionKey(ActionId.Quantity,5));
            yield return Click(new ActionKey(ActionId.Transfer,1));
            Require(game.InChest(Item.Iron) == 5,"deposit");
            yield return Snap("storage");
            yield return Click(new ActionKey(ActionId.Transfer,0));
            Require(game.InChest(Item.Iron) == 0,"withdraw");
            Back();
            FacePlot(-3,0);
            Ticks(40,new PlayerInput { HeldSalvage = true });
            Require(!game.Exists(Piece.Chest),"dismantle empty storage");
            FacePlot(-3,0);
            Assemble(Piece.Driller,-3,0,2);
            BuildMode(false);
            Ticks(20);
            yield return Snap("automaton");
            OpenFixture(Piece.Driller,2.4f);
            Require(page == Page.Workshop,"helper panel");
            game.Produce(Now+Rules.Interval(1)*3);
            yield return Click(ActionId.Pin);
            Require(tracking?.HelperId == station.Id,"track specific helper");
            yield return Snap("helper");
            yield return Click(ActionId.Collect);
            Require(game.Harvested == 3,"collect production");
            yield return Click(ActionId.Upgrade);
            Require(game.Lookup(station.Id).Value.Rank == 2,"helper upgrade");
            Require(!tracking.HasValue,"upgrading helper clears tracking");
            Back();
            Ticks(2);
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Ticks(12);
            Require(level.Houses.Count == 9 && game.Buildings.Count == 9,"restore home");
            Require(game.Lookup(level.Find(Piece.Driller).Id).Value.Rank == 2,"restore upgraded helper");
            Require(game.Lookup(level.Find(Piece.Door).Id).Value.Open,"restore door");
            Require(game.Blade == 1 && game.Coat == 1,"restore gear");
            yield return Snap("restored");
        }
    }
}
#endif
