using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private Effects fx;
        private Site site;
        private bool atGate, atMerchant, atPier;
        private float attackTimer, worldClock;
        private bool hasWalked, hasLooked;
        private float lookTravel;
        private int previousGoals;
        private readonly int[] lastLevels = new int[3];

        private void ResetSession()
        {
            tracking = null;
            guidingSong = false;
            ResetPassport();
            readingBell = NextBell(Region.Home) ?? Chime.Mill;
            worldClock = daylightOffset = 0;
            hasWalked = hasLooked = false;
            lookTravel = 0;
            finish = Finish.Hearth;
            previousGoals = 0;
            for (Goal g = 0; g < Goal.Beyond; g++) if (game.Done(g)) previousGoals |= 1 << (int)g;
            for (int i = 0; i < lastLevels.Length; i++) lastLevels[i] = game.Skill((Profession)i);
            notices.Clear();
        }

        // Return whether the caller should checkpoint a newly earned milestone.
        private bool RefreshStats()
        {
            if (game == null) return false;
            bool milestone = false;
            for (Goal g = 0; g < Goal.Beyond; g++)
            {
                int bit = 1 << (int)g;
                if ((previousGoals & bit) != 0 || !game.Done(g)) continue;
                previousGoals |= bit;
                Notice(Icon.Coin,GoalName(g) + "   +" + Rules.GoalCoins(g),Honey);
                milestone = true;
            }
            for (int i = 0; i < lastLevels.Length; i++)
            {
                int rank = game.Skill((Profession)i);
                if (rank <= lastLevels[i]) continue;
                lastLevels[i] = rank;
                sounds.Sound(Cue.Progress,.75f);
                Notice(i == 0 ? Icon.Axe : i == 1 ? Icon.Pick : Icon.Sword,
                    NameOf((Profession)i) + T($"  升至 {rank} 级",$"   Lv. {rank}"),Sea);
                fx.Pulse(hero.Position+Y(.12f),Aqua,2);
                fx.Scatter(hero.Position+Y(.43f),Gold,20,.8f,1);
            }
            if (milestone) sounds.Sound(Cue.Progress);
            return milestone;
        }

        private void Wield(Tool value)
        {
            if (tool == value) return;
            tool = value;
            sounds.Sound(Cue.Toggle,.52f);
            hero.Equip(tool,game.Blade);
            hero.Pose(0);
        }

        private void FindFocus()
        {
            site = null;
            fixture = null;
            chime = null;
            keeper = null;
            forgeDoor = null;
            atMill = atBeacon = false;
            atNavigator = atSchool = false;
            float best = level.Portal.gameObject.activeSelf ?
                Sight.Score(hero,level.Gate+Y(1.9f),1.65f,1.32f,3.08f,level.Portal) : float.PositiveInfinity;
            atGate = best < float.PositiveInfinity;
            atPier = level.Boarding && Sight.Score(hero,level.Boarding.position+Y(1.22f),
                1.47f,1.09f,3.1f,level.Boarding) < best;
            if (atPier) atGate = true;
            atMerchant = false;
            if (level.Forge != null && game.Tide?.Stage == TideStage.Choose)
            {
                forgeDoor = level.Forge.Focus(hero,game.Tide);
                if (forgeDoor.HasValue) { atGate = false; return; }
            }
            if (level.Mill && Sight.Score(hero,level.MillDoor,.96f,1.4f,3.1f,level.Mill) < best)
            {
                atGate = false;
                atMill = true;
                return;
            }
            if (level.Beacon != null && level.Beacon.InReach(hero))
            {
                atGate = false;
                atBeacon = true;
                return;
            }
            if (level.Merchant)
            {
                if (Sight.Score(hero,level.SchoolTarget,1.14f,.95f,3.33f,level.School) < best)
                {
                    atGate = false;
                    atSchool = true;
                    return;
                }
                if (Sight.Score(hero,level.NavigatorTarget,.78f,.991f,3.18f,level.Navigator) < best)
                {
                    atGate = false;
                    atNavigator = true;
                    return;
                }
                float score = Sight.Score(hero,level.MerchantTarget,.78f,.976f,3.18f,level.Merchant);
                if (score < best)
                {
                    atGate = false;
                    atMerchant = true;
                    return;
                }
            }
            foreach (var s in level.Sites)
            {
                float score = s.Score(hero);
                if (score >= best) continue;
                best = score;
                site = s;
                atGate = false;
            }
            foreach (var house in level.Houses)
            {
                float score = house.Score(hero);
                if (score >= best) continue;
                best = score;
                fixture = house;
                site = null;
                atGate = false;
            }
            foreach (var bell in level.Bells)
            {
                float score = bell.Score(hero);
                if (score >= best) continue;
                best = score;
                chime = bell;
                fixture = null;
                site = null;
                atGate = false;
            }
            foreach (var actor in level.Keepers)
            {
                float score = actor.Score(hero);
                if (score >= best) continue;
                best = score;
                keeper = actor;
                chime = null;
                fixture = null;
                site = null;
                atGate = false;
            }
        }

        private Color32 Chips(Item item) => item switch
        {
            Item.Wood => Pine, Item.Stone => Steel, Item.Berry => Coral, Item.Iron => Gold, _ => C(0xbc80ff)
        };

        private void ShowDiscoveries(Item item, int collected)
        {
            int total = game.Collected(item);
            foreach (Recipe recipe in Rules.Recipes)
            {
                Cost unlock = Rules.Plan(recipe).Discovery;
                if (unlock.Item != item || unlock.Count <= total-collected || unlock.Count > total) continue;
                Notice(Icon.Book,T("解锁  ","Unlocked   ") + NameOf(recipe),Pale);
            }
            foreach (var p in Rules.Pieces)
            {
                Cost unlock = Rules.Unlock(p);
                if (unlock.Item != item || unlock.Count <= total-collected || unlock.Count > total) continue;
                Notice((Icon)((int)Icon.Floor+(int)p),T("解锁  ","Unlocked   ") + NameOf(p),Pale);
            }
        }

        private void Gather(Site target)
        {
            Profession skill = Adventure.TradeSkill(target.Kind);
            int rank = game.Skill(skill);
            int collected = game.Yield(target.Kind);
            Wield(target.Tool);
            sounds.Sound(target.Kind switch
            {
                Item.Wood => Cue.Chop, Item.Stone => Cue.Chip, Item.Berry => Cue.Bush, _ => Cue.Mine
            });
            hero.Strike(false);
            hero.Kick(.115f);
            attackTimer = .39f - .014f*rank;
            if (!target.Strike(rank >= 6 ? 2 : 1))
            {
                Vector3 point = target.Target + (hero.Head-target.Target).normalized * target.Radius;
                fx.Scatter(point,Chips(target.Kind),8,.7f);
                return;
            }
            Result result = game.Gather(target.Kind);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            ShowDiscoveries(target.Kind,collected);
            target.Deplete(worldClock);
            sounds.Sound(Cue.Take,.83f);
            fx.Scatter(target.Target,Chips(target.Kind),23,1.2f);
            fx.Pulse(target.Base+Y(.11f),PaleGreen,1.7f,.42f);
            Notice((Icon)target.Kind,NameOf(target.Kind) + "   +" + collected,Ivory);
            site = null;
            if (RefreshStats()) profiles.Flush(Now);
        }

        private Item QuickFood => (game.Bag(Item.Tonic) > 0 &&
            (hp <= game.MaxHealth - Rules.TonicHeal*.65f || game.Bag(Item.Berry) == 0)) ? Item.Tonic : Item.Berry;

        private void Eat(Item food)
        {
            if (eatTimer > 0)
            {
                Notify(T("稍等片刻再使用","Food is on cooldown"),Sunset,1);
                return;
            }
            int before = hp;
            var result = life.Eat(food);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            fx.Pulse(hero.Position+Y(.18f),Mint);
            sounds.Sound(Cue.Heal);
            fx.Scatter(hero.Position+Y(.55f),C(0x83ffb9),16,.67f,1);
            Notice((Icon)food,NameOf(food) + $"   +{hp-before} HP",PaleGreen);
        }

        private void MoveHero(PlayerInput input, float dt)
        {
            bool grounded = hero.Grounded;
            hero.Step(input,dt);
            if (hero.Dodged) sounds.Sound(Cue.Dash);
            else if (hero.Jumped) sounds.Sound(Cue.Jump);
            else if (hero.Grounded && !grounded && pageTime > .4f) sounds.Sound(Cue.Land);
            else if (hero.Stepped && !hero.Dodging)
                sounds.Sound(gallery != null || level.Zone is Region.Harbor or Region.Vault or Region.Tideforge ? Cue.Paving : Cue.Boots,.78f);
        }

        private void Play(PlayerInput input, float dt)
        {
            CheckStamps();
            RefreshWaypoint();
            if (input.LocalMap) { OpenAtlas(); return; }
            if (input.Chimes) { OpenJournal(4); return; }
            if (input.Bag || input.Inspect)
            {
                OpenJournal(input.Inspect ? 3 : 0);
                return;
            }
            if (input.Map) { OpenMap(); return; }
            if (input.Hangar && level.School) { Go(Page.Hangar); return; }
            if (input.Guide) { Go(Page.Manual); return; }

            if (input.Build) BuildMode(!building);
            if (!building)
            {
                if (input.Track) ToggleTracking();
                if (input.Technique) ChangeTechnique();
                if (input.Slot is >= 1 and <= 3) Wield((Tool)(input.Slot-1));
                if (input.Scroll != 0) Wield((Tool)(((int)tool-input.Scroll+3)%3));
            }
            bannerTime -= dt;
            worldClock += dt;
            if (!building && level.Zone == Region.Home)
            {
                if (!hasLooked)
                {
                    lookTravel += input.Look.magnitude*hero.Sensitivity;
                    hasLooked = lookTravel >= 14;
                }
                if (!hasWalked && input.Move.sqrMagnitude > .1f && (hero.Position-level.Entry).Flat().sqrMagnitude > 1)
                    hasWalked = true;
            }
            encounter?.Advance(dt);
            attackTimer = Mathf.Max(0,attackTimer-dt);
            life.Tick(dt,level.Zone == Region.Home || level.Zone == Region.Harbor);
            MoveHero(input,dt);
            encounter?.AdvanceTide(hero,dt);
            if (hero.Position.y < -7) { Down(true); return; }
            if (hero.Dodged) fx.Scatter(hero.Position+Y(.4f),Aqua,16,.56f,0);
            level.Regrow(dt,worldClock,hero.Position);
            if (building)
            {
                hero.Pose(0,true);
                BuildStep(input,dt);
                fx.SubmitHints();
                fx.Update(dt);
                return;
            }
            FindFocus();
            if (encounter != null && encounter.InReach(hero) && !input.HeldAction && !input.Action)
                site = null;
            if (input.UseFood) Eat(QuickFood);
            if (atGate && input.Action) { OpenMap(); return; }
            if (forgeDoor.HasValue && input.Action) { OpenTideChart(forgeDoor); return; }
            if (atBeacon && input.Action) { OpenBeacon(); return; }
            if (atMill && input.Action) { EnterGallery(); return; }
            if (chime != null && input.Action) { RingBell(chime); return; }
            if (keeper != null && input.Action) { BeginStory(); return; }
            if (atNavigator && input.Action) { OpenJournal(4); return; }
            if (atSchool && input.Action) { Go(Page.Hangar); return; }
            if (atMerchant && input.Action)
            {
                quantity = 1;
                picked = Item.Berry;
                Go(Page.Shop);
                return;
            }
            if (fixture != null && input.Action) { Use(fixture); return; }
            if (site != null)
            {
                var color = C(0xffe68d,207);
                float radius = site.Radius*1.14f;
                Vector3 p = site.Base + Y(.14f+Mathf.Sin(worldTime*3)*.029f);
                for (int i = 0; i < 3; i++)
                    fx.Hints.Ring(p,Vector3.up,radius,.041f,color,12,worldTime*1.5f+i*2.09f,1.52f);
            }
            if (input.Skill && life.SkillDelay <= .12f) burstBuffer = .25f;
            burstBuffer = Mathf.Max(0,burstBuffer-dt);
            if (attackTimer <= 0 && life.AttackDelay <= 0 && !hero.Dodging)
            {
                if (burstBuffer > 0 && life.SkillDelay <= 0)
                {
                    burstBuffer = 0;
                    Swing(true);
                }
                else if (site != null && (input.Action || input.HeldAction || input.Attack || input.Held)) Gather(site);
                else if (input.Attack || input.Held) Swing(false);
            }
            BattleStep(dt);
            fx.SubmitHints();
            fx.Update(dt);
        }
    }
}
