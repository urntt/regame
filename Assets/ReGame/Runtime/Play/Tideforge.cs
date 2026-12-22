using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private TideRoom? forgeDoor;
        private TideRoom chartRoom;
        private bool trapWarning;
        private Icon TechniqueIcon => game.Technique == Technique.DragonBreath ? Icon.Breath : Icon.Burst;
        private string TechniqueName => game.Technique == Technique.DragonBreath ?
            T("龙息","Dragon breath") : T("风刃","Windburst");

        private void ChangeTechnique()
        {
            if (!game.DragonUnlocked) return;
            var wanted = game.Technique == Technique.DragonBreath ? Technique.Windburst : Technique.DragonBreath;
            if (game.SelectTechnique(wanted) != Result.Ok) return;
            burstBuffer = 0;
            profiles.Flush(Now);
            sounds.Sound(Cue.Toggle,.77f,0,wanted == Technique.DragonBreath ? .78f : 1.1f);
            string style = wanted == Technique.DragonBreath ? T("直线贯穿","Piercing line") : T("周围敌人","Nearby foes");
            Notify($"{TechniqueName}    ·    {style}    ·    {life.ManaCost} MP",Ice);
        }

        private void OpenTideChart(TideRoom? choice)
        {
            var trip = game.Tide;
            if (trip?.Active != true) return;
            chartRoom = trip.Stage == TideStage.Fighting ? trip.Room : choice ?? trip.Option(false);
            Go(Page.TideChart);
        }

        private void TideInput(PlayerInput input)
        {
            if (input.Map) { OpenMap(); return; }
            if (input.LocalMap || input.Cancel || input.Skill) { Back(); return; }
            if (game.Tide.Stage == TideStage.Choose)
            {
                if (input.Slot is 1 or 2)
                {
                    chartRoom = game.Tide.Option(input.Slot == 2);
                    sounds.Sound(Cue.Toggle,.68f);
                    return;
                }
                if (input.Action)
                {
                    BeginChamber(chartRoom);
                    return;
                }
            }
            Dispatch(ui.Read(input));
        }

        private void BeginChamber(TideRoom room)
        {
            if (page != Page.TideChart || game.Tide?.Choose(room) != Result.Ok) return;
            forgeDoor = null;
            trapWarning = false;
            level.Forge.Enter(room);
            sky.ForgeLight(room);
            fx.Reset();
            hero.Warp(level.Entry,0,-3);
            encounter.Populate();
            bannerTime = 0;
            life.ClearRiposte();
            sounds.Sound(Cue.Travel,.79f,0,.84f);
            Go(Page.Play);
            Notify(ChamberName(room),Pale,1.64f);
        }

        private void TideStep()
        {
            var trip = game.Tide;
            if (encounter.PlateLit)
            {
                sounds.Sound(Cue.Bell,.8f,0,trip.Activated == 1 ? .94f : 1.24f);
                fx.Pulse(hero.Position+Y(.18f),Aqua,TideRun.SealRadius);
                fx.Scatter(hero.Position+Y(.25f),Gold,22,1.33f);
            }
            if (encounter.MechanismFired) sounds.Sound(Cue.Quake,.62f);
            else if (encounter.Trap.Charging && !trapWarning) sounds.Sound(Cue.Warning,.53f);
            trapWarning = encounter.Trap.Charging;
            if (!encounter.ChamberFinished) return;
            life.ClearRiposte();
            profiles.Flush(Now);
            if (trip.Stage == TideStage.Won)
            {
                Go(Page.Victory);
                return;
            }
            // An arch might reappear where the final enemy fell. Return to the fork before restoring colliders.
            hero.Warp(level.Entry,0,-3);
            level.Forge.ShowDoors(trip.Depth);
            sky.ForgeLight(null);
            sounds.Sound(Cue.Upgrade);
            Notice(ChamberIcon(trip.Room),BoonTitle(trip.Room),Honey);
            Notify(T($"祝福生效   ·   按 {Hot(Bind.Atlas)} 选择下一程",$"Blessing active   ·   {Hot(Bind.Atlas)}   Next chamber"),Sea,4);
        }
    }
}
