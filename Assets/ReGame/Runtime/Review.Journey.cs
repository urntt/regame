#if REGAME_QA
using System;
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        // The route starts from the title. The driver only looks, walks, fights and uses ordinary controls.
        // Advancing the isolated test clock never changes wall time or a real player's save directory.
        private void LookAt(Vector3 point)
        {
            for (int i = 0; i < 4; i++)
            {
                var delta = point-hero.Head;
                float yaw = Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg;
                float pitch = -Mathf.Atan2(delta.y,delta.Flat().magnitude)*Mathf.Rad2Deg;
                Simulate(new PlayerInput
                {
                    Look = new Vector2(Mathf.DeltaAngle(hero.Yaw,yaw),hero.Pitch-pitch)/hero.Sensitivity
                });
            }
        }

        private static void CheckRoute(bool condition, string stage)
        {
            if (!condition) throw new InvalidOperationException("Journey failed at " + stage);
        }

        private void Walk(Vector3 point, float stop = .32f)
        {
            if (hero.Third) Simulate(new PlayerInput { ChangeView = true });
            int sidestep = 0;
            const int maxSteps = 2100;
            for (int i = 0; i < maxSteps; i++)
            {
                CheckRoute(page is Page.Play or Page.Gallery,$"walk near {point} while on {page}");
                if (encounter?.Fighting == true)
                {
                    Enemy threat = null;
                    float closest = 16;
                    foreach (var e in encounter.Enemies)
                    {
                        float d = (e.Position-hero.Position).magnitude;
                        if (!e.Aggressive || !e.Alive || d > closest) continue;
                        closest = d;
                        threat = e;
                    }
                    if (threat != null)
                    {
                        Simulate(Duel(threat));
                        continue;
                    }
                }
                Vector3 delta = (point-hero.Position).Flat();
                float gap = delta.magnitude-stop;
                if (gap < .055f) break;
                Vector3 dir = delta.normalized;
                float arc = 0;
                var probe = hero.Position+Y(.98f);
                bool Blocked(Vector3 heading) => Physics.SphereCast(probe,.405f,heading,out _,
                    Mathf.Min(1.61f,gap),Hero.SceneryMask,QueryTriggerInteraction.Ignore);
                if (Blocked(dir))
                {
                    for (int k = 1; k <= 5; k++)
                    {
                        var offset = k*23*(sidestep == 0 ? 1 : sidestep);
                        if (!Blocked(Turn(offset)*dir)) { arc = offset; break; }
                        if (!Blocked(Turn(-offset)*dir)) { arc = -offset; break; }
                    }
                    sidestep = arc >= 0 ? 1 : -1;
                }
                else sidestep = 0;
                float yaw = Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg+arc;
                float turn = Mathf.DeltaAngle(hero.Yaw,yaw);
                Simulate(new PlayerInput
                {
                    Look = new Vector2(turn,hero.Pitch-8)/hero.Sensitivity,
                    Move = Mathf.Abs(turn) > 70 ? Vector2.zero : Vector2.up
                });
            }
            Ticks(9);
            CheckRoute((point-hero.Position).Flat().magnitude < stop+.52f,
                $"walk to {point} from {hero.Position} in {level.Zone}");
            LookAt(point);
        }

        private void VisitSite(float x, float z, Item item)
        {
            var node = level.Sites.Find(s => s.Kind == item && (s.Base.Flat()-V(x,0,z)).sqrMagnitude < .03f);
            CheckRoute(node?.Available == true,$"available {item} at {x},{z}");
            Walk(node.Target,2.47f);
            CheckRoute(site == node,$"aim at {item} at {node.Target} from {hero.Position}");
            int before = game.Bag(item);
            for (int i = 0; i < 161 && node.Available; i++)
                Simulate(new PlayerInput { HeldAction = true });
            CheckRoute(game.Bag(item) > before && !node.Available,"harvest " + item);
            Ticks(24);
        }

        private void StartBuild(int x, int z)
        {
            var p = Building.Foundation(x,z);
            LookAt(p);
            if (!building) Simulate(new PlayerInput { Build = true });
            Ticks(6);
        }

        private void ReachStation(Piece kind)
        {
            if (building) Simulate(new PlayerInput { Build = true });
            Ticks(3);
            var station = level.Find(kind);
            CheckRoute(station != null,"find " + kind);
            Walk(station.Position,2.41f);
            CheckRoute(fixture == station,"focus " + kind);
            Simulate(new PlayerInput { Action = true });
        }

        private IEnumerator Make(Recipe id)
        {
            int before = game.Revision;
            yield return Click(new ActionKey(ActionId.Recipe,(int)id));
            yield return Click(ActionId.Craft);
            CheckRoute(game.Revision > before,"craft " + id);
        }

        private void JourneyAt(Goal goal)
        {
            CheckRoute(game.CurrentGoal == goal, $"expected {goal}, got {game.CurrentGoal}");
            Require(!profiles.Failed,$"next objective {goal} at tick {reviewTicks}");
        }

        private IEnumerator FreshStart()
        {
            Require(profiles.Recent < 0 && profiles.FirstEmpty == 0,"empty test installation");
            yield return Click(ActionId.Begin);
            Ticks(35);
            JourneyAt(Goal.Gather);
            VisitSite(-6,-3,Item.Wood);
            VisitSite(-12,-7,Item.Wood);
            VisitSite(-14,-1,Item.Stone);
            VisitSite(-14,3,Item.Wood);
            VisitSite(-9,5,Item.Wood);
            VisitSite(-5.5f,2.6f,Item.Stone);
            JourneyAt(Goal.Bench);
            VisitSite(6.1f,6,Item.Stone);
            VisitSite(10,5,Item.Wood);
            VisitSite(7,-1,Item.Wood);
            VisitSite(13,-6.9f,Item.Stone);
            VisitSite(9,-6,Item.Berry);
            VisitSite(4.6f,-4.6f,Item.Stone);
            yield return Snap("timber");
            Walk(V(-1.93f,0,0));
            StartBuild(-2,0);
            Assemble(Piece.Bench,-2,0,1);
            JourneyAt(Goal.Roof);
            Walk(V(6,0,-4.59f));
            StartBuild(2,0);
            Assemble(Piece.Floor,2,0);
            Assemble(Piece.Wall,2,0);
            Assemble(Piece.Wall,2,0,1);
            Assemble(Piece.Wall,2,0,3);
            Assemble(Piece.Door,2,0,2);
            Assemble(Piece.Roof,2,0);
            Assemble(Piece.Stairs,2,0,2);
            JourneyAt(Goal.Harbor);
            Simulate(new PlayerInput { Build = true });
            Ticks(4);
            Walk(V(1.13f,0,-7.95f));
            LookAt(V(5.93f,2.27f,0));
            yield return Snap("home");
            yield return Sail(Region.Harbor);
            JourneyAt(Goal.Ore);
            Ticks(200);
            yield return Snap("arrival");
            yield return Sail(Region.Wilds);
            Ticks(24);
            VisitSite(-6,-30,Item.Iron);
            VisitSite(7,-28,Item.Iron);
            VisitSite(13,-26,Item.Iron);
            VisitSite(-12,-25,Item.Iron);
            Require(game.Done(Goal.Ore),"ore unlock without purchases");
            Walk(V(0,1,-21));
            Walk(V(0,1,-6));
            CheckRoute(game.Bag(Item.Amber) >= 3,"three amber from combat");
            JourneyAt(Goal.Helper);
            LookAt(level.Land.Point(0,24)+Y(2.91f));
            yield return Snap("hunt");
            yield return Sail(Region.Home);
            Walk(V(-3,0,-4.51f));
            StartBuild(-1,0);
            Assemble(Piece.Driller,-1,0,2);
            JourneyAt(Goal.Forge);
            ReachStation(Piece.Bench);
            yield return Snap("brass");
            int attack = game.Attack;
            yield return Make(Recipe.IronBlade);
            yield return Make(Recipe.IronCoat);
            yield return Make(Recipe.Tonic);
            yield return Make(Recipe.Tonic);
            Require(game.Blade == 1 && game.Coat == 1 && game.Attack > attack && game.Bag(Item.Tonic) > 0,
                "iron gear and tonics");
            JourneyAt(Goal.Elite);
            Back();
            yield return Sail(Region.Wilds);
            Walk(V(0,0,-16));
            Walk(V(0,0,4));
            Walk(V(0,0,18));
            if (encounter.Boss.Alive) yield return WinFight(encounter.Boss);
            JourneyAt(Goal.Vault);
            yield return Sail(Region.Vault);
            yield return ClearVault(true);
            CheckRoute(page == Page.Victory,"clear from new island");
            JourneyAt(Goal.Collect);
            yield return Click(ActionId.Respawn);
            Ticks(18);
            ReachStation(Piece.Driller);
            yield return Snap("workshop");
            yield return Click(ActionId.Collect);
            JourneyAt(Goal.Trade);
            Back();
            yield return Sail(Region.Harbor);
            Walk(level.MerchantTarget,2.67f);
            CheckRoute(atMerchant,"meet Rosie");
            Simulate(new PlayerInput { Action = true });
            yield return Click(new ActionKey(ActionId.Item,(int)Item.Amber));
            yield return Click(ActionId.Sell);
            yield return Click(new ActionKey(ActionId.Item,(int)Item.Berry));
            yield return Click(ActionId.Buy);
            JourneyAt(Goal.Beyond);
            Require(game.TotalTrades == 2 && game.Harvested > 0 && game.Bag(Item.Heart) == 1 &&
                game.Equipped == Relic.Falcon && game.Defeated(Beast.Warden) == 1,"complete first expedition");
            Back();
            yield return Sail(Region.Home);
            Ticks(10);
            Step(new PlayerInput { Inspect = true },1f/60);
            yield return Snap("journey-done");
            Back();
            Ticks(9);
            Step(new PlayerInput { Cancel = true },1f/60);
            yield return Click(ActionId.ReturnToTitle);
            Require(!profiles.Failed && profiles.State[0] == LoadState.Ready && game == null,"save final state");
        }

        private IEnumerator AwayAndBack()
        {
            var preview = profiles.Preview[0];
            CheckRoute(profiles.Recent == 0 && preview != null,"find previous process's save");
            var machine = preview.Buildings.Find(s => s.Kind == Piece.Driller);
            // Cross four whole cycles from the recorded production boundary, keeping a partial cycle.
            reviewEpoch = machine.Since+Rules.Interval(machine.Rank)*4+9;
            int expected = machine.Stored+4;
            int ore = preview.Bag[(int)Item.Iron];
            yield return Click(ActionId.Begin);
            Ticks(32);
            JourneyAt(Goal.Beyond);
            Require(game.Buildings.Count == 9 && level.Houses.Count == 9 &&
                game.Bag(Item.Heart) == 1 && game.Blade == 1 && game.Coat == 1 &&
                game.Coins == preview.Coins && game.Equipped == Relic.Falcon && game.TotalTrades == 2 &&
                game.Harvested == preview.Harvested,"cross-process recovery");
            Require(game.Lookup(machine.Id).Value.Stored == expected,"credit four offline cycles");
            yield return Snap("welcome-back");
            Step(new PlayerInput { Cancel = true },1f/60);
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Ticks(20);
            Require(game.Lookup(machine.Id).Value.Stored == expected,"no duplicate on reopen");
            ReachStation(Piece.Driller);
            yield return Snap("offline");
            CheckRoute(ui.PositionOf(ActionId.Collect,out var point),"claim control");
            yield return Click(ActionId.Collect);
            Require(game.Bag(Item.Iron) == ore+expected && game.Lookup(machine.Id).Value.Stored == 0,
                "collect exactly once");
            yield return Snap("claimed");
            Require(!ui.PositionOf(ActionId.Collect,out _),"empty bin disables collection");
            Step(new PlayerInput { Pointer = point, Attack = true },1f/60);
            Require(game.Bag(Item.Iron) == ore+expected,"claim again leaves inventory intact");
            Back();
            Ticks(8);
            Back();
            yield return Click(ActionId.ReturnToTitle);
        }
    }
}
#endif
