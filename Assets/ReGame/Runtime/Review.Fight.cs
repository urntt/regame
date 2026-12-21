#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        // A deterministic target follower uses the public input actions for melee, dodge, movement and healing.
        private PlayerInput Duel(Enemy target)
        {
            if (target == null) return default;
            Vector3 to = (target.Position-hero.Position).Flat();
            float angle = Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg;
            float distance = to.magnitude;
            float pitch = target.Kind switch
            {
                Beast.Moss => 19, Beast.Wisp => 8, Beast.Guard => 1, _ => -3
            };
            bool danger = false;
            foreach (var e in encounter.Enemies)
                if (e.Charging && e.Timer < .184f && (e.Covers(hero.Position) ||
                    (e.MarkCount == 0 && e.Move != Pattern.Rush && (e.Position-hero.Position).magnitude < 4.7f)))
                    danger = true;
            bool evade = danger && hero.DodgeCooldown <= 0;
            return new PlayerInput
            {
                Look = new Vector2(Mathf.DeltaAngle(hero.Yaw,angle),hero.Pitch-pitch)/hero.Sensitivity,
                Move = evade ? Vector2.right : distance > target.Spec.Radius+1.54f ? Vector2.up : Vector2.zero,
                Run = distance > 6, Dodge = evade, Held = distance < target.Spec.Radius+2.93f,
                Skill = distance < 5.6f && life.SkillDelay <= 0 && mana >= Rules.BurstCost,
                UseFood = hp < game.MaxHealth*.61f && eatTimer <= 0 && game.Bag(QuickFood) > 0
            };
        }

        private IEnumerator WinFight(Enemy target, string photo = null)
        {
            bool captured = photo == null;
            for (int i = 0; i < 2400 && target.Alive && page == Page.Play; i++)
            {
                Simulate(Duel(target));
                if (!captured && target.Charging && target.Charge > .49f)
                {
                    yield return Snap(photo);
                    captured = true;
                }
                if (i%180 == 0) yield return null;
            }
            Require(!target.Alive,"defeat " + target.Kind);
        }

        private IEnumerator ClearVault(bool takePhotos)
        {
            Ticks(32);
            if (!hero.Third) Ticks(1,new PlayerInput { ChangeView = true });
            if (takePhotos)
            {
                bannerTime = 0;
                yield return Snap("altar");
            }
            Ticks(95,new PlayerInput { Move = Vector2.up });
            Require(encounter.Wave == 1,"cross the threshold");
            bool bossPhoto = false, ragePhoto = false, warning = false, mid = false;
            bool rays = false, ring = false, elite = false;
            for (int i = 0; i < 9000 && page == Page.Play; i++)
            {
                var e = encounter.Nearest(hero.Position);
                Simulate(Duel(e));
                if (i%100 == 0) yield return null;
                if (!takePhotos || e == null) continue;
                if (level.Eclipse && e.Alive && e.Charging && e.Charge > .47f)
                {
                    if (e.Kind == Beast.Guard && !elite)
                    {
                        yield return Snap("elite");
                        elite = true;
                    }
                    if (e.Move == Pattern.Sunburst && !rays)
                    {
                        CheckSolar(e);
                        yield return Snap("sunburst");
                        hero.Third = false;
                        hero.Pose(0);
                        yield return Snap("sunburst-first");
                        hero.Third = true;
                        hero.Pose(0);
                        rays = true;
                    }
                    if (e.Move == Pattern.Corona && !ring)
                    {
                        CheckSolar(e);
                        yield return Snap("corona");
                        ring = true;
                    }
                }
                if (i > 25 && encounter.Wave == 1 && !mid)
                {
                    yield return Snap("defenders");
                    mid = true;
                }
                if (e.Kind != Beast.Warden || !e.Alive) continue;
                if (e.State == Behavior.Pursue && !bossPhoto &&
                    Vector3.Angle(hero.Facing,(e.Position-hero.Position).Flat()) < 8)
                {
                    yield return Snap("warden");
                    bossPhoto = true;
                }
                if (e.Charging && e.Charge > .65f && !warning)
                {
                    yield return Snap("boss-hit");
                    warning = true;
                }
                if (e.Angry && !ragePhoto && e.Charge > .35f)
                {
                    yield return Snap("enraged");
                    ragePhoto = true;
                }
            }
            Require(page == Page.Victory && game.Defeated(Beast.Warden) > 0,"clear vault");
            if (takePhotos && level.Eclipse) Require(rays && ring,"both solar hazards cast");
            if (takePhotos) yield return Snap(page == Page.Victory ? "victory" : "lost");
        }

        private void WaitForAttack(Enemy enemy, float until)
        {
            for (int i = 0; i < 360; i++)
            {
                if (enemy.Charging && enemy.Timer <= until) break;
                Step(default,1f/60);
            }
            Require(enemy.Charging && enemy.Timer <= until,"reach warning");
        }

        private IEnumerator BattleReview()
        {
            Travel(Region.Wilds);
            var moss = encounter.Nearest(level.Entry,Beast.Moss);
            Approach(moss.Center,2.33f,0,true);
            WaitForAttack(moss,.38f);
            Require(encounter.WarningAt(hero.Position) == moss, "show attack at player feet");
            bannerTime = 0;
            yield return Snap("pounce");
            int before = hp;
            Ticks(29);
            Require(hp == before - Combat.Attack(Pattern.Pounce).Power,"standing in the warning takes damage");
            WaitForAttack(moss,.04f);
            int wounded = hp;
            Ticks(1,new PlayerInput { Dodge = true, Move = Vector2.right });
            Ticks(5);
            Require(hero.Dodging && !moss.Charging && hp == wounded,"dodge avoids impact inside warning");
            Require(life.Riposte > 0 && life.Riposte <= Combat.RiposteWindow,"overlap arms riposte");
            yield return Snap("riposte-ready");
            Ticks(30);
            Ticks(1,new PlayerInput { UseFood = true });
            Require(hp > wounded && game.Bag(Item.Berry) == 4,"food heals and consumes berries");
            Approach(moss.Center,2.46f);
            int prior = moss.Health;
            Ticks(1,new PlayerInput { Attack = true });
            int hit = prior-moss.Health;
            Require(life.Riposte == 0 && (hit == Combat.Damage(game.Attack,false,1,false,true) ||
                hit == Combat.Damage(game.Attack,true,1,false,true)),"riposte damage on a real target");
            Ticks(6);
            yield return Snap("riposte");
            WaitForAttack(moss,.72f);
            before = hp;
            Ticks(58,new PlayerInput { Move = Vector2.left,Run = true });
            Require(!moss.Charging && hp == before && !moss.Covers(hero.Position),"leave the attack footprint");
            yield return WinFight(moss);
            Require(game.Bag(Item.Amber) == 1,"one reward after death");
            var wisp = encounter.Nearest(hero.Position,Beast.Wisp);
            Approach(wisp.Center,6.82f,90,true);
            bannerTime = 0;
            yield return WinFight(wisp,"wisp");
            Require(game.Defeated(Beast.Wisp) == 1,"ranged combat");
            int amber = game.Bag(Item.Amber);
            hero.Warp(V(85,0,85));
            Ticks(84);
            Require(page == Page.Down && fell,"falling");
            yield return Snap("fall");
            yield return Click(ActionId.Respawn);
            Require(level.Zone == Region.Home && hp == game.MaxHealth && amber == game.Bag(Item.Amber),"safe after fall");
            Travel(Region.Wilds);
            Approach(encounter.Boss.Center,2.63f);
            for (int stage = 1; stage <= Combat.BladesPerCombo; stage++)
            {
                for (int tick = 0; tick < 60 && life.AttackDelay > 0; tick++) Ticks(1);
                Require(life.AttackDelay <= 0,"blade recovered");
                Simulate(new PlayerInput { Attack = true });
                Require(life.Combo == stage,"blade sequence stage "+stage);
                Ticks(6);
                yield return Snap("blade-"+stage);
            }
            WaitForAttack(encounter.Boss,.63f);
            Require(encounter.WarningAt(hero.Position) == encounter.Boss,"prioritize quake over incoming bolts");
            for (int frame = 0; frame < 360 && life.Alive; frame++)
            {
                var guard = encounter.Boss;
                if (guard.Charging && guard.Move == Pattern.Rush) break;
                Simulate(default);
            }
            var rush = encounter.Boss;
            var along = rush.Direction;
            var side = Turn(90)*along;
            var middle = (rush.Position+rush.End)*.5f;
            Require(rush.Charging && rush.Move == Pattern.Rush && rush.Covers(middle) &&
                !rush.Covers(middle+side*(rush.Attack.Radius+.01f)) && !rush.Covers(rush.Position-along*.01f) &&
                !rush.Covers(rush.End+along*.01f),"rush matches visible edges");
            if (rush.Charging) yield return Snap("rush");
            Ticks(2100);
            Require(page == Page.Down && !fell,"combat defeat");
            yield return Snap("death");
            yield return Click(ActionId.Respawn);
            Require(amber == game.Bag(Item.Amber) && life.Alive,"respawn keeps loot");

            Supply();
            FacePlot(-2,0,4.2f,90);
            Assemble(Piece.Bench,-2,0);
            BuildMode(false);
            game.Craft(Recipe.IronBlade);
            game.Craft(Recipe.IronCoat);
            OutfitChanged();
            Travel(Region.Wilds);
            life.Restore();
            Approach(encounter.Boss.Center,8.6f,0,true);
            notices.Clear();
            bannerTime = 0;
            yield return Snap("approach-guard");
            yield return WinFight(encounter.Boss,"guard");
            Require(game.VaultOpen && game.Defeated(Beast.Guard) == 1,"open vault");
            if (!game.VaultOpen) yield break;
            OpenMap();
            yield return Click(new ActionKey(ActionId.Destination,(int)Region.Vault));
            yield return Click(ActionId.Travel);
            yield return ClearVault(true);
            if (page != Page.Victory) yield break;
            Require(game.Bag(Item.Heart) == 1 && game.Equipped == Relic.Falcon,"first clear relic and heart");
            yield return Click(ActionId.Retry);
            Require(level.Zone == Region.Vault && encounter.Wave == 0 && hp == game.MaxHealth,"fresh repeat");
        }
    }
}
#endif
