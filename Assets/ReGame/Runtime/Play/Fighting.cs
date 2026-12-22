using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private Life life;
        private int hp => life.Health;
        private float mana => life.Mana;
        private float eatTimer => life.EatDelay;
        private float redFlash, whiteFlash, hitStop, burstBuffer;
        private System.Random rolls = new System.Random();
        private Encounter encounter;
        private int wave;
        private bool fell, personalBest;

        private void Engage()
        {
            wave = 0;
            personalBest = false;
            life?.ClearRiposte();
            whiteFlash = redFlash = hitStop = burstBuffer = 0;
            encounter = level.Zone is Region.Wilds or Region.Vault or Region.Tideforge ?
                new Encounter(level,fx,Hurt,sounds.Threat,game?.Tide) : null;
        }

        private void Swing(bool burst)
        {
            bool inReach = !burst && encounter?.InReach(hero) == true;
            int before = hp;
            Result state = life.Swing(burst,rolls.Next(100),out Strike attack,inReach);
            if (state != Result.Ok)
            {
                if (burst && state == Result.LowMana) Notify(Reason(state),Ice,1.24f);
                return;
            }
            if (burst || inReach) Wield(Tool.Sword);
            hero.Strike(burst,attack.Stage);
            Cue sound = burst ? game.Technique == Technique.DragonBreath ? Cue.Lance : Cue.Burst : Cue.Swing;
            sounds.Sound(sound,1,0,burst ? 1 : .96f+attack.Stage*.053f);
            Vector3 origin = hero.Position+Y(1.15f);
            if (burst && game.Technique == Technique.DragonBreath)
            {
                burstBuffer = 0;
                var axis = hero.Facing;
                float length = Physics.Raycast(origin,axis,out var wall,Combat.LanceReach,Hero.SceneryMask,
                    QueryTriggerInteraction.Ignore) ? wall.distance : Combat.LanceReach;
                fx.Breath(origin,axis,length);
                fx.Scatter(origin+axis*length,Gold,19,1.38f);
                hero.Kick(.4f);
            }
            else if (burst)
            {
                burstBuffer = 0;
                fx.Pulse(hero.Position+Y(.19f),Aqua,Combat.BurstRadius,.53f);
                fx.Pulse(origin,C(0x5de5ff),Combat.BurstRadius*.85f,.38f);
                fx.Scatter(origin,Aqua,30,1.96f,6);
                hero.Kick(.36f);
            }
            else if (hero.Third || encounter != null)
            {
                var color = attack.Riposte ? Gold : game.Blade >= 2 ? Aqua : Cream;
                fx.Slash(origin,hero.Facing,color,attack.Stage,2.16f+attack.Stage*.23f);
                if (attack.Riposte)
                {
                    sounds.Sound(Cue.Burst,.56f,0,1.24f);
                    fx.Slash(origin+Y(.16f),hero.Facing,Aqua,attack.Stage == 2 ? 1 : 2,2.94f);
                }
            }
            if (encounter == null) return;
            if (hp > before) Notice(Icon.Life,"+"+(hp-before)+" HP",PaleGreen);
            bool checkpoint = false;
            for (int slot = 0; slot < encounter.Enemies.Count; slot++)
            {
                var e = encounter.Enemies[slot];
                if (!e.CanHit(hero,burst,game.Technique)) continue;
                life.Engage();
                int amount = attack.Damage;
                if (amount >= e.Health)
                {
                    int wins = game.Defeated(Beast.Warden);
                    VaultFinish finish = e.Kind == Beast.Warden ? encounter.Finish : default;
                    var trip = encounter.Tide;
                    int previous = trip == null ? game.BestTime(finish.Eclipse) : game.TideBest(trip.Route);
                    Result reward = trip == null ?
                        game.Loot(e.Kind,out Item item,out int count,out int coins,finish) :
                        game.TideLoot(trip,trip.Room,slot,out item,out count,out coins);
                    if (reward != Result.Ok)
                    {
                        // No loot may be lost to a full stack. Allow the player to leave and free space.
                        amount = e.Health-1;
                        Notify(Reason(reward),Sunset);
                    }
                    else
                    {
                        Notice((Icon)item,NameOf(item)+"   +"+count,Ivory);
                        sounds.Sound(Cue.Vanish,.84f);
                        Notice(Icon.Coin,"+"+coins,Honey);
                        ShowDiscoveries(item,count);
                        if (e.Kind == Beast.Warden && wins < 3)
                        {
                            Relic relic = Adventure.DropForClear(wins+1);
                            Notice((Icon)((int)Icon.Falcon+(int)relic-1),NameOf(relic),Plum);
                        }
                        fx.Scatter(e.Center,e.Essence,32,1.67f);
                        fx.Pulse(e.Position+Y(.13f),Gold,e.Spec.Radius+1.76f);
                        checkpoint |= RefreshStats() || e.Kind is Beast.Guard or Beast.Warden or Beast.Leviathan;
                        if (e.Kind == Beast.Warden)
                            personalBest = previous == 0 || finish.Time < previous;
                        if (e.Kind == Beast.Leviathan)
                            personalBest = previous == 0 || trip.Time < previous;
                        if (e.Kind == Beast.Guard && !encounter.Vault && game.Defeated(Beast.Guard) == 1)
                            Notify(T($"星坠神殿已开启   ·   按 {Hot(Bind.Map)} 启航",$"Starfall Vault unlocked   ·   {Hot(Bind.Map)} to travel"),Honey,5);
                    }
                }
                int lost = e.Damage(amount);
                if (lost <= 0) continue;
                sounds.Sound(attack.Critical ? Cue.Critical : Cue.Impact);
                Vector3 point = e.Center + (hero.Head-e.Center).normalized*e.Spec.Radius;
                bool strong = attack.Critical || burst || attack.Riposte;
                fx.Scatter(point,attack.Critical || attack.Riposte ? Gold : e.Essence,strong ? 19 : 11,1.03f);
                string text = (attack.Riposte ? T("反击  ","Riposte  ") : "")+lost+(attack.Critical ? "!" : "");
                fx.Number(point+Y(.38f),text,attack.Critical || attack.Riposte ? Honey :
                    burst ? Sea : Snow,strong ? 33 : 24);
                whiteFlash = .23f;
                hitStop = strong ? .059f : .029f;
                hero.Kick(strong ? .38f : .154f);
            }
            if (checkpoint) profiles.Flush(Now);
        }

        private void Hurt(int power)
        {
            int loss = life.Hit(power,hero.Dodging,out bool armed);
            if (armed)
            {
                sounds.Sound(Cue.Parry);
                fx.Pulse(hero.Position+Y(.135f),Aqua,2.67f,.37f);
                fx.Number(hero.Head+hero.Facing*2.41f,T("闪避成功","Dodged"),Sea,19);
                return;
            }
            if (loss <= 0) return;
            sounds.Sound(Cue.Hurt);
            fx.Number(hero.Head+hero.Facing*2.64f-Y(.35f),"-"+loss,Sunset,24);
            redFlash = .42f;
            hero.Kick(.64f);
        }

        private void BattleStep(float dt)
        {
            redFlash = Mathf.Max(0,redFlash-dt);
            whiteFlash = Mathf.Max(0,whiteFlash-dt);
            if (encounter == null) return;
            if (hitStop > 0)
            {
                hitStop -= dt;
                dt *= .20f;
            }
            encounter.Tick(hero,worldClock,dt);
            if (encounter.Fighting) life.Engage();
            if (!life.Alive) { Down(false); return; }
            if (encounter.Tide != null) { TideStep(); return; }
            if (!encounter.Vault) return;
            if (wave != encounter.Wave)
            {
                wave = encounter.Wave;
                if (wave < 3) Notify(T($"神殿试炼    {wave} / 2",$"Vault defenders    {wave} / 2"),Honey,1.63f);
            }
            if (encounter.Won) Go(Page.Victory);
        }

        private void Down(bool fall)
        {
            fell = fall;
            game.EndTide();
            profiles.Flush(Now);
            Go(Page.Down);
        }

        private void Respawn(bool retry)
        {
            life.Restore();
            Travel(retry ? level.Zone : Region.Home,retry && level.Eclipse);
            Go(Page.Play);
        }
    }
}
