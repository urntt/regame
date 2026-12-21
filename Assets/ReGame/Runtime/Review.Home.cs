#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator FurnishedHome()
        {
            reviewEpoch = Now;
            Supply();
            game.Gather(Item.Berry);
            game.Gather(Item.Berry);
            game.Loot(Beast.Guard,out _,out _,out _);
            game.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(false,4800));
            FacePlot(2,0);
            Simulate(new PlayerInput { Palette = true });
            Require(finish == Finish.Lagoon,"choose lagoon");
            Assemble(Piece.Floor,2,0);
            SelectPart(Piece.Bed,2);
            Require(Furnishing && PartSlot(part) == 1,"first furnishing slot");
            Simulate(new PlayerInput { Scroll = 1 });
            Require(part == Piece.Railing,"cycle back within furnishings");
            Simulate(new PlayerInput { Scroll = -1 });
            Require(part == Piece.Bed,"cycle forward within furnishings");
            yield return Snap("furnishings");
            Assemble(Piece.Bed,2,0,2);
            Assemble(Piece.Wall,2,0);
            Assemble(Piece.Wall,2,0,1);
            Assemble(Piece.Wall,2,0,3);
            Assemble(Piece.Door,2,0,2);
            Assemble(Piece.Roof,2,0);
            Assemble(Piece.Stairs,2,0,2);
            BuildMode(false);
            OpenFixture(Piece.Door,2.02f);
            Ticks(23);
            Require(game.Lookup(fixture.Id).Value.Open,"open furnished house");
            Ticks(42,new PlayerInput { Move = Vector2.up });
            Ticks(10);
            var bed = level.Find(Piece.Bed);
            LookAt(bed.Position);
            Require(hero.Position.y > .52f && hero.Position.z > -1.22f && fixture == bed,
                $"reach bed from outside at {hero.Position} focus {fixture?.Kind}");
            AgeNotices(6);
            yield return Snap("bed");
            life.Hit(35,false);
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Rest,"rest menu");
            float clock = worldClock;
            long before = Now;
            yield return Snap("rest");
            yield return Click(new ActionKey(ActionId.RestAt,2));
            Require(page == Page.Play && sky.Night && life.Health == game.MaxHealth && life.Mana == Rules.MaxMana,
                "starry night restores health and mana");
            Require(Now == before && worldClock == clock,"no change to production and regrowth clocks");
            Ticks(12);
            yield return Snap("bed-at-night");
            LookAt(bed.Position);
            Simulate(new PlayerInput { Action = true });
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Snap("rest-en");
            yield return Click(new ActionKey(ActionId.RestAt,1));
            Ticks(4);
            Require(!sky.Night && daylightOffset > 0,"rest until sunset");
            Ticks(1,new PlayerInput { Action = true });
            if (En) Dispatch(ActionId.Language);
            yield return Click(new ActionKey(ActionId.RestAt,2));
            FacePlot(1,0,4.16f,0,true);
            Assemble(Piece.Floor,1,0);
            Assemble(Piece.Railing,1,0,0);
            SelectPart(Piece.Lantern,2);
            Simulate(new PlayerInput { Track = true });
            BuildMode(false);
            Ticks(12);
            Require(ActivePlan?.Step.Part == Piece.Lantern && ActivePlan.Value.Need == SupplyNeed.None,"pin lamp");
            FacePlot(1,0);
            Require(part == Piece.Lantern && PartSlot(part) == 2,"restore furnishings bar from supply target");
            Assemble(Piece.Lantern,1,0,2);
            FacePlot(3,0);
            Simulate(new PlayerInput { Palette = true });
            Assemble(Piece.Gardener,3,0,2);
            BuildMode(false);
            Approach(level.Find(Piece.Gardener).Position,2.41f);
            yield return Snap("beekeeper");
            FacePlot(-2,0);
            Assemble(Piece.Relay,-2,0,2);
            FacePlot(-3,0);
            Assemble(Piece.Driller,-3,0,2);
            FacePlot(-4,0);
            Assemble(Piece.Forester,-4,0,2);
            BuildMode(false);
            hero.Warp(V(1.42f,0,-7.5f),33,-3);
            Ticks(48);
            AgeNotices(6);
            alertTime = 0;
            yield return Snap("lagoon-night");
            var garden = game.Lookup(level.Find(Piece.Gardener).Id).Value;
            int heartCount = game.Bag(Item.Heart);
            Approach(level.Find(Piece.Gardener).Position,3.21f);
            Simulate(new PlayerInput { Build = true });
            Ticks(7);
            Simulate(new PlayerInput { Palette = true });
            Require(targeted?.Id == garden.Id && finish == Finish.Twilight,"choose an existing helper");
            yield return Snap("paint");
            Simulate(new PlayerInput { Action = true });
            var painted = game.Lookup(garden.Id).Value;
            Require(painted.Style == Finish.Twilight && painted.Since == garden.Since,"preserve gardener production");
            BuildMode(false);
            OpenFixture(Piece.Gardener,2.33f);
            yield return Click(ActionId.Upgrade);
            Require(game.Lookup(garden.Id).Value.Rank == 2 && station.Style == painted.Style,"paint survives upgrade");
            Back();
            Ticks(2);
            reviewTicks += 60*Rules.Interval(1)*5;
            Approach(level.Find(Piece.Relay).Position,2.48f);
            Require(fixture?.Kind == Piece.Relay,"target star relay");
            yield return Snap("star-relay");
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Relay,"star relay");
            var result = game.CanCollectAll(station.Id,out int ready);
            Require(result == Result.Ok && ready >= 18,"read all three helper types");
            int berries = game.Bag(Item.Berry), iron = game.Bag(Item.Iron), wood = game.Bag(Item.Wood);
            yield return Snap("relay");
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Snap("relay-en");
            yield return Click(ActionId.CollectAll);
            Require(game.Harvested == ready && game.Bag(Item.Berry) > berries && game.Bag(Item.Iron) > iron &&
                game.Bag(Item.Wood) > wood && game.Bag(Item.Heart) == heartCount,"receive all products exactly once");
            yield return Snap("empty-relay");
            Require(!ui.PositionOf(ActionId.CollectAll,out _),"no repeated collection");
            Back();
            Ticks(3);
            Back();
            int count = game.Buildings.Count;
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Ticks(8);
            Require(game.Buildings.Count == count && level.Houses.Count == count &&
                game.Lookup(garden.Id).Value.Style == Finish.Twilight && game.Lookup(garden.Id).Value.Rank == 2 &&
                game.Harvested == ready && !profiles.Failed,"restore upgraded garden, colors and stock");
            hero.Warp(V(1.42f,0,-7.5f),33,-3);
            Ticks(210);
            yield return Snap("lagoon-day");
        }
    }
}
#endif
