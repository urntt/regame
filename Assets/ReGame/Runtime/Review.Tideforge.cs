#if REGAME_QA
using System.Collections;
using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private readonly HashSet<TideRoom> photographedRooms = new HashSet<TideRoom>();
        private readonly HashSet<Pattern> photographedDragon = new HashSet<Pattern>();

        private IEnumerator IntoRoom(TideRoom room, bool walk)
        {
            var trip = game.Tide;
            int time = trip.Time;
            Require(trip.Stage == TideStage.Choose,"start chamber at a fork");
            Ticks(27);
            if (walk)
            {
                Walk(level.Forge.Target(room),2.61f);
                CheckRoute(forgeDoor == room,"aim at "+room+" from "+hero.Position);
                yield return Snap("at-"+room);
                Simulate(new PlayerInput { Action = true });
            }
            else
            {
                Simulate(new PlayerInput { LocalMap = true });
                Simulate(new PlayerInput { Slot = trip.Option(false) == room ? 1 : 2 });
            }
            Require(page == Page.TideChart && chartRoom == room && trip.Time == time,"preview "+room+" off the clock");
            if (walk) yield return Snap("choose-"+room);
            if (walk) yield return Click(new ActionKey(ActionId.ChooseRoom,(int)room));
            else Simulate(new PlayerInput { Action = true });
            Require(page == Page.Play && trip.Stage == TideStage.Fighting && trip.Room == room &&
                encounter.Enemies.Count == TideRun.Roster(room).Count && !level.Portal.gameObject.activeSelf,
                "roster and gate state "+room);
        }

        private static void CheckVentView(Texture2D capture)
        {
            // A vent cone used to cover nearly the whole first-person view as it crossed eye height.
            int covered = 0;
            for (int y = 2; y < 14; y++)
            for (int x = 2; x < 14; x++)
            {
                Color p = capture.GetPixel(x*capture.width/16,y*capture.height/16);
                if (p.r > p.b*2 && p.r > p.g*1.45f) covered++;
            }
            Require(covered < 108,"vent marker clears the camera");
        }

        private IEnumerator WinChamber(TideRoom room, bool walk)
        {
            yield return IntoRoom(room,walk);
            var trip = game.Tide;
            if (!hero.Third) Simulate(new PlayerInput { ChangeView = true });
            Ticks(20);
            if (walk)
            {
                yield return Snap("start-"+room);
                int elapsed = trip.Time;
                Simulate(new PlayerInput { LocalMap = true });
                Ticks(50);
                Require(page == Page.TideChart && trip.Time == elapsed,"inspect chamber without advancing the timer");
                yield return Snap("rules-"+room);
                Simulate(new PlayerInput { Cancel = true });
                Simulate(new PlayerInput { Photo = true });
                Ticks(30);
                Require(page == Page.Photo && trip.Time == elapsed,"photo pauses "+room);
                Simulate(new PlayerInput { Photo = true });
                Require(page == Page.Play && game.Tide == trip,"back to same trip");
            }
            int initial = trip.Remaining;
            bool angry = false;
            for (int i = 0; i < 5400 && page == Page.Play && trip.Remaining > 0; i++)
            {
                var e = encounter.Nearest(hero.Position);
                var input = Duel(e);
                if (encounter.Trap.Charging && encounter.Trap.Charge > .87f &&
                    encounter.Trap.Pending.Covers(hero.Position.x,hero.Position.z) && hero.DodgeCooldown <= 0)
                {
                    input.Dodge = true;
                    input.Move = Vector2.left;
                }
                if (e != null && game.Technique == Technique.DragonBreath && life.SkillDelay <= 0 && mana >= life.ManaCost &&
                    e.CanHit(hero,true,game.Technique)) input.Skill = true;
                Simulate(input);
                if (i%160 == 0) yield return null;
                if (page != Page.Play) break;
                if (encounter.Trap.Charging && encounter.Trap.Charge >= .57f && photographedRooms.Add(room))
                    yield return Snap("trap-"+room);
                if (e == null || e.Kind != Beast.Leviathan || !e.Alive) continue;
                angry |= e.Angry;
                if (e.Charging && e.Charge >= .48f && photographedDragon.Add(e.Move))
                {
                    if (Combat.IsPolar(e.Move))
                    {
                        var safe = e.Move == Pattern.Backwash ? e.Position : e.Position+Turn(74)*e.Direction*6;
                        Require(!e.Covers(safe) && encounter.WarningAt(safe) == null,"no false dodge warning "+e.Move);
                    }
                    yield return Snap("dragon-"+e.Move);
                    if (hero.Third)
                    {
                        hero.Third = false;
                        hero.Pose(0);
                        if (e.Move == Pattern.Maelstrom) yield return Snap("first-"+e.Move,CheckVentView);
                        else yield return Snap("first-"+e.Move);
                        hero.Third = true;
                        hero.Pose(0);
                    }
                }
            }
            CheckRoute(initial > 0 && trip.Remaining == 0 && page != Page.Down,
                $"defeat {room} remaining {trip.Remaining} page {page} hp {hp} pos {hero.Position}");
            if (TideRun.HasSeals(room))
            {
                for (int i = 0; i < TideRun.Seals; i++)
                {
                    if (trip.Charged(i)) continue;
                    Walk(V(TideRun.PlateX(i),0,TideRun.PlateZ(i)),1.21f);
                    Ticks(9);
                    if (walk && i == 0) yield return Snap("seal-"+room);
                    Ticks(28);
                    Require(trip.Charged(i),"stand on seal "+i);
                }
            }
            if (room == TideRoom.Nest)
            {
                Require(angry && page == Page.Victory && trip.Stage == TideStage.Won && encounter.Enemies.Count == 0,
                    "enraged dragon and victory");
                yield break;
            }
            CheckRoute(page == Page.Play && trip.Has(room) && trip.Stage == TideStage.Choose && level.Portal.gameObject.activeSelf &&
                encounter.Enemies.Count == 0 && (hero.Position-level.Entry).Flat().magnitude < .36f,"blessing and fork "+room);
        }

        private IEnumerator TideReview()
        {
            rolls = new System.Random(21871);
            Travel(Region.Tideforge);
            Require(level.Zone == Region.Home && game.Tide == null,"no direct entry before clear");
            OpenMap();
            var dest = new ActionKey(ActionId.Destination,(int)Region.Tideforge);
            yield return Click(dest);
            yield return Snap("locked");
            Require(!CanTravel(destination),"chart locks the foundry");
            Back();
            Supply();
            FacePlot(-2,0);
            Assemble(Piece.Bench,-2,0,2);
            BuildMode(false);
            game.Loot(Beast.Guard,out _,out _,out _);
            for (int i = 0; i < 3; i++) game.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(i == 2,6300));
            foreach (Recipe id in Rules.Recipes)
                if (id != Recipe.Tonic) CheckRoute(game.Craft(id) == Result.Ok,"craft "+id);
            for (int i = 0; i < 23; i++) game.Gather(Item.Berry);
            for (int i = 0; i < 16; i++) game.Craft(Recipe.Tonic);
            OutfitChanged();
            life.Restore();
            OpenMap();
            Simulate(new PlayerInput { Slot = 5 });
            Require(destination == Region.Tideforge && CanTravel(destination),"fifth chart destination");
            yield return Snap("open");
            yield return Click(ActionId.Travel);
            Ticks(150);
            Require(game.Tide.Time == 0 && hero.Grounded,"the fork is untimed");
            yield return Snap("crossroads");
            yield return IntoRoom(TideRoom.Sluice,false);
            int hpBefore = hp;
            for (int i = 0; i < 360 && !encounter.MechanismFired; i++) Simulate(default);
            Require(encounter.MechanismFired && hp < hpBefore && page == Page.Play,"wait for the sluice");
            var old = game.Tide;
            OpenMap();
            yield return Snap("leave");
            yield return Click(new ActionKey(ActionId.Destination,(int)Region.Home));
            yield return Click(ActionId.Travel);
            Require(level.Zone == Region.Home && old.Stage == TideStage.Abandoned && game.Tide == null,"abandon trip");
            Travel(Region.Tideforge);
            life.Restore();
            yield return WinChamber(TideRoom.Sluice,true);
            yield return WinChamber(TideRoom.Spindle,true);
            yield return IntoRoom(TideRoom.Nest,true);
            int hearts = game.Bag(Item.Heart);
            Ticks(19);
            CheckRoute(encounter.Boss.Kind == Beast.Leviathan,"dragon in the final chamber");
            if (!hero.Third) Simulate(new PlayerInput { ChangeView = true });
            bool plume = false;
            for (int i = 0; i < 6200 && page == Page.Play; i++)
            {
                Simulate(default);
                if (i%240 == 0) yield return null;
                if (!plume && encounter.Boss.Move == Pattern.Scald && encounter.Boss.State == Behavior.Recovering)
                {
                    Ticks(7);
                    yield return Snap("exhale");
                    plume = true;
                }
            }
            Require(page == Page.Down && !game.DragonUnlocked && game.Bag(Item.Heart) == hearts && game.Tide == null,
                "death removes blessings and grants no first-clear rewards");
            yield return Snap("down");
            yield return Click(ActionId.Retry);
            Require(level.Zone == Region.Tideforge && game.Tide.Time == 0 && game.Tide.Depth == 0 && hp == game.MaxHealth,
                "retry at a fresh fork");

            for (int route = 0; route < TideRun.Routes; route++)
            {
                var trip = game.Tide;
                yield return WinChamber(trip.Option(route >= 2),route == 2);
                yield return WinChamber(trip.Option(route%2 != 0),route == 0);
                Require(trip.Route == route,"selected route "+route);
                int coins = game.Coins;
                yield return WinChamber(TideRoom.Nest,route == 0);
                Require(page == Page.Victory && personalBest && game.DragonUnlocked &&
                    game.Defeated(Beast.Leviathan) == route+1 && game.Bag(Item.Heart) == hearts+(route+1)*TideRun.Hearts &&
                    game.Coins == coins+TideRun.Coins && game.TideBest(route) == trip.Time,"record and rewards "+route);
                yield return Snap("won-"+route);
                if (route == 0)
                {
                    yield return Click(ActionId.Respawn);
                    Require(level.Zone == Region.Home && game.Tide == null,"return to island");
                    Simulate(new PlayerInput { Technique = true });
                    OpenJournal(1);
                    Require(game.Technique == Technique.DragonBreath,"unlock dragon breath");
                    yield return Snap("dragon-breath");
                    Simulate(new PlayerInput { Technique = true });
                    Require(game.Technique == Technique.Windburst,"switch from equipment tab");
                    yield return Click(ActionId.ChangeArt);
                    Back();
                    Back();
                    yield return Click(ActionId.ReturnToTitle);
                    yield return Click(ActionId.Begin);
                    Require(game.Technique == Technique.DragonBreath && game.TideBest(route) == trip.Time && game.Tide == null,
                        "restore technique and time without a live trip");
                    Travel(Region.Wilds);
                    var moss = encounter.Nearest(level.Entry,Beast.Moss);
                    Ticks(18);
                    LookAt(moss.Center);
                    int health = moss.Health;
                    Simulate(new PlayerInput { Skill = true });
                    Ticks(5);
                    Require(moss.Health < health && life.SkillDelay > 0,"ranged piercing attack");
                    yield return Snap("lance");
                    float cooldown = life.SkillDelay;
                    Simulate(new PlayerInput { Technique = true });
                    Require(game.Technique == Technique.Windburst && life.SkillDelay > cooldown-.04f,"same cooldown");
                    Simulate(new PlayerInput { Technique = true });
                    Travel(Region.Tideforge);
                    life.Restore();
                }
                else if (route < TideRun.Routes-1) yield return Click(ActionId.Retry);
                else yield return Click(ActionId.Respawn);
                if (route == 1 && !En) Dispatch(new ActionKey(ActionId.Language,1));
            }
            OpenMap();
            yield return Click(dest);
            yield return Snap("records");
            Require(photographedDragon.Contains(Pattern.Scald) && photographedRooms.Contains(TideRoom.Nest),
                "the dragon breathes and wakes up the vents");
        }
    }
}
#endif
