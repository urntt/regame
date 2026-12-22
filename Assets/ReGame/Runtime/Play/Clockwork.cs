using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private ClockKeeper keeper;
        private ClockSite CurrentClock => keeper.Site;
        private PrismBoard Board => PrismBoard.For(CurrentClock);
        private bool storyDetail, clockPractice, hideFestival;
        private int mirrorTurns, mirrorHint, lastTurn, festivalAngle;
        private float turnedAt;
        private BeamTrace beam;
        private readonly List<int> lightPath = new List<int>(64);
        private bool InStory => page is Page.Story or Page.Prism or Page.Festival;

        private void IslandLighting()
        {
            sky.Set(level.Zone,level.Eclipse,level.FestivalActive);
            if (level.Zone == Region.Home && game != null) sky.Daylight(SkyTime);
            if (level.Zone == Region.Tideforge && game?.Tide?.Stage == TideStage.Fighting)
                sky.ForgeLight(game.Tide.Room);
        }

        private void StoryPose()
        {
            if (page == Page.Festival) level.Festival.View(eyes,festivalAngle,hero.Motion);
            else keeper.Portrait(eyes,worldTime,hero.Motion);
        }

        private void BeginStory()
        {
            if (waypoint?.Keeper == keeper) waypoint = null;
            storyDetail = false;
            bannerTime = 0;
            fx.Reset();
            Go(Page.Story);
        }

        private void OpenPrism()
        {
            if (page != Page.Story) return;
            clockPractice = game.Repaired(CurrentClock);
            mirrorTurns = clockPractice ? 0 : game.Turns(CurrentClock);
            mirrorHint = lastTurn = -1;
            beam = Board.Trace(mirrorTurns,lightPath);
            storyDetail = false;
            Go(Page.Prism);
        }

        private void AdjustPrism(ActionKey key)
        {
            if (page != Page.Prism || beam.Complete) return;
            if (key.Id == ActionId.ClockHint)
            {
                mirrorHint = beam.Hint;
                sounds.Sound(Cue.Toggle,.7f);
                return;
            }
            bool reset = key.Id == ActionId.RestoreDials;
            if (!reset && !Board.Mirror(key.Value)) return;
            if (clockPractice) mirrorTurns = reset ? 0 : Board.Turn(mirrorTurns,key.Value);
            else
            {
                var result = reset ? game.ResetMirrors(CurrentClock,level.Zone) : game.RotateMirror(CurrentClock,level.Zone,key.Value);
                if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
                mirrorTurns = game.Turns(CurrentClock);
            }
            int before = beam.Stars;
            beam = Board.Trace(mirrorTurns,lightPath);
            mirrorHint = -1;
            lastTurn = reset ? -1 : key.Value;
            turnedAt = worldTime;
            if (beam.Complete)
            {
                sounds.Sound(Cue.Melody,.82f);
                if (!clockPractice) profiles.Flush(Now);
                ui.ResetInput();
            }
            else if (beam.Stars > before) sounds.Sound(Cue.Bell,.75f,0,.75f+.112f*beam.Stars);
            else sounds.Sound(Cue.Toggle,.76f,0,reset ? .75f : 1.1f);
        }

        private void SeekKeeper(ClockSite next)
        {
            if (page != Page.Story || (uint)next >= PrismBoard.Count || next == CurrentClock) return;
            var zone = PrismBoard.For(next).Region;
            if (level.Zone != zone) Travel(zone);
            foreach (var k in level.Keepers)
                if (k.Site == next) SetMark(new ChartPoint(k));
            Go(Page.Play);
        }

        private void RingClock(bool night)
        {
            if (page != Page.Story || CurrentClock != ClockSite.Tower || game.SetLanterns(level.Zone,night) != Result.Ok) return;
            level.ApplyHarbor(game,true);
            IslandLighting();
            storyDetail = hideFestival = false;
            festivalAngle = 0;
            profiles.Flush(Now);
            if (night)
            {
                Go(Page.Festival);
                sounds.Sound(Cue.Toll);
            }
            else
            {
                sounds.StopToll();
                sounds.Sound(Cue.Travel,.71f);
            }
        }

        private void NextFestivalView()
        {
            festivalAngle = (festivalAngle+1)%LanternFestival.Views;
            StoryPose();
            sounds.Sound(Cue.Toggle,.67f);
        }

        private void StoryInput(PlayerInput input)
        {
            if (takingPhoto) return;
            if (input.Cancel || input.Skill || input.Action) { Back(); return; }
            if (page == Page.Festival)
            {
                if (input.Jump || input.Photo) { TakePhoto(); return; }
                if (input.ChangeView) { NextFestivalView(); return; }
                if (input.Hide) { hideFestival = !hideFestival; ui.ResetInput(); return; }
                if (hideFestival) return;
            }
            if (page == Page.Prism && !beam.Complete)
            {
                if (input.Rotate) { AdjustPrism(ActionId.RestoreDials); return; }
                if (input.Blueprint) { AdjustPrism(ActionId.ClockHint); return; }
            }
            Dispatch(ui.Read(input));
        }
    }
}
