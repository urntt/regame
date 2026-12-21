#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator Crossings()
        {
            reviewEpoch = Now;
            hero.Warp(level.Entry);
            Ticks(36);
            var home = level;
            var tree = home.Nearest(Item.Wood,hero.Position);
            Approach(tree.Target,2.43f);
            Ticks(1,new PlayerInput { HeldAction = true });
            Require(tree.Remaining < tree.Hits && tree.Available,"begin chopping");
            Travel(Region.Harbor);
            Require(!home.Root.gameObject.activeInHierarchy &&
                Shader.GetGlobalInteger("_WindLanternCount") == 0,"deactivate terrain and lanterns");
            Travel(Region.Home);
            Require(home == level && tree.Remaining == tree.Hits && tree.Available,"cancel incomplete swing on return");
            Approach(tree.Target,2.43f);
            for (int i = 0; i < 160 && tree.Available; i++) Simulate(new PlayerInput { HeldAction = true });
            int timber = game.Bag(Item.Wood);
            Require(!tree.Available && tree.Model.gameObject.activeSelf && timber > 0,"leave while tree is falling");
            float due = tree.Deadline;
            Travel(Region.Harbor);
            Travel(Region.Home);
            Require(!tree.Available && !tree.Model.gameObject.activeSelf && tree.Deadline == due &&
                game.Bag(Item.Wood) == timber,"retain cooldown and loot through a quick return");
            Supply();
            FacePlot(2,0);
            Simulate(new PlayerInput { Palette = true });
            Assemble(Piece.Floor,2,0);
            Assemble(Piece.Door,2,0,2);
            Assemble(Piece.Stairs,2,0,2);
            OpenFixture(Piece.Door,2.02f);
            var door = fixture;
            Ticks(18);
            RingBell(home.Bells[0]);
            Require(game.Lookup(door.Id).Value.Open,"open before travel");
            FacePlot(-2,0);
            var ghost = preview.Root;
            Travel(Region.Wilds);
            var wilds = level;
            var guard = encounter.Boss;
            var previousActor = guard.Model.Root;
            guard.Damage(1);
            Travel(Region.Wilds);
            Require(level == wilds && encounter.Boss != guard && encounter.Boss.Health > guard.Health &&
                !previousActor.gameObject.activeInHierarchy,"fresh actors on same-area travel");
            Travel(Region.Harbor);
            yield return null;
            yield return null;
            Require(!previousActor && !ghost,"release former actors and building preview");
            Ticks(Mathf.CeilToInt((due-worldClock)*60)+4);
            Require(worldClock > due && page == Page.Play,"reach deadline off island");
            Travel(Region.Home);
            Ticks(20);
            Require(level == home && tree.Available && tree.Model.gameObject.activeSelf &&
                tree.Model.GetComponent<Collider>().enabled && tree.Remaining == tree.Hits,"return to regrown tree");
            Require(home.Find(Piece.Door) == door && door.Style == Finish.Lagoon &&
                game.Lookup(door.Id).Value.Open && home.Houses.Count == 3 && game.ChimeCount == 1 &&
                Shader.GetGlobalInteger("_WindLanternCount") > 0,"retain door, lights and chime");
            Approach(door.Position,2.02f);
            Ticks(42,new PlayerInput { Move = Vector2.up });
            Require(hero.Position.y > .52f && hero.Position.z > -1.22f,"walk through the retained doorway");
            yield return Snap("return");
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return null;
            yield return null;
            Require(page == Page.Title && !home.Root && !wilds.Root && islands.Count == 1,
                "release the previous session at title");
            yield return Click(ActionId.Slots);
            yield return Click(new ActionKey(ActionId.EnterSlot,1));
            Require(game.Buildings.Count == 0 && level.Houses.Count == 0 && game.ChimeCount == 0 &&
                game.Bag(Item.Wood) == 0 && level.Nearest(Item.Wood,tree.Base).Available,"isolate second slot");
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Slots);
            yield return Click(new ActionKey(ActionId.EnterSlot,0));
            var savedDoor = level.Find(Piece.Door);
            Require(savedDoor != null && savedDoor.Style == Finish.Lagoon &&
                game.Lookup(savedDoor.Id).Value.Open && game.ChimeCount == 1 &&
                level.Houses.Count == 3 && islands.Count == 1,"rebuild first slot from disk");
        }
    }
}
#endif
