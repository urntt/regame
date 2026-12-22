#if REGAME_QA
using System.Collections;
using System.IO;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator VisitKeeper(ClockSite id, bool mark = false)
        {
            if (mark)
            {
                yield return Click(new ActionKey(ActionId.SeekKeeper,(int)id));
                CheckRoute(page == Page.Play && waypoint?.Keeper?.Site == id,"follow the next keeper");
            }
            Ticks(4);
            if (id == ClockSite.Quarry)
            {
                Walk(V(0,1,-35));
                Walk(V(15,1,-32));
                Walk(V(23,1,-27));
            }
            if (id == ClockSite.Tower && hero.Position.z < 0)
            {
                Walk(V(0,1,-6));
                Walk(V(4,1,-2));
                Walk(V(3.74f,1,4.11f));
                Walk(V(1,1,7.87f));
            }
            var k = level.Keepers.Find(a => a.Site == id);
            Walk(k.Target,2.47f);
            CheckRoute(keeper == k && chime == null,$"sight {id} from {hero.Position} to {k.Target}");
            yield return Snap("focus-"+id);
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Story && waypoint == null,"open dialogue "+id);
            yield return Snap("meet-"+id);
        }

        private IEnumerator TurnByHint()
        {
            for (int i = 0; i < Board.Mirrors && !beam.Complete; i++)
            {
                if (i == 0) yield return Click(ActionId.ClockHint);
                else Simulate(new PlayerInput { Blueprint = true });
                CheckRoute(Board.Mirror(mirrorHint),"hint marks a mirror");
                yield return Click(new ActionKey(ActionId.TurnMirror,mirrorHint));
            }
            Require(beam.Complete && game.Repaired(CurrentClock),"repaired "+CurrentClock);
            yield return Snap("solved-"+CurrentClock);
            yield return Click(ActionId.Back);
            Require(page == Page.Story && !profiles.Failed,"return to the keeper");
        }

        private IEnumerator LanternReview()
        {
            hero.Third = false;
            yield return Sail(Region.Wilds);
            Ticks(200);
            LocalMapKey();
            yield return WaitForChart();
            int index = chart.Rows.FindIndex(row => row.point.Keeper?.Site == ClockSite.Camp);
            CheckRoute(index >= 0,"keeper shown on chart");
            yield return Click(new ActionKey(ActionId.FollowMark,index));
            yield return Snap("map");
            LocalMapKey();
            yield return VisitKeeper(ClockSite.Camp);
            yield return Click(ActionId.OpenPrism);
            yield return Snap("camp");
            Simulate(new PlayerInput { Nav = 1 });
            Simulate(new PlayerInput { Accept = true });
            Require(mirrorTurns == 1,"select and turn the first mirror with arrows");
            Simulate(new PlayerInput { Rotate = true });
            Require(mirrorTurns == 0,"reset incomplete layout");
            Simulate(new PlayerInput { Blueprint = true });
            yield return Snap("hint");
            yield return Click(new ActionKey(ActionId.TurnMirror,mirrorHint));
            int partial = mirrorTurns;
            var start = hero.Position;
            float paused = worldClock;
            PauseForFocusLoss();
            Ticks(200,new PlayerInput { Move = Vector2.up, Held = true });
            Require(hero.Position == start && worldClock == paused && !beam.Complete && !clockPractice,
                "preserve player and world during puzzle");
            Back();
            Back();
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            yield return Sail(Region.Wilds);
            yield return VisitKeeper(ClockSite.Camp);
            yield return Click(ActionId.OpenPrism);
            Require(mirrorTurns != 0 && mirrorTurns == partial,"restore progress on a partial layout");
            Simulate(new PlayerInput { Action = true });
            yield return VisitKeeper(ClockSite.Quarry,true);
            yield return Click(ActionId.Listen);
            yield return Snap("kitten");
            yield return Click(ActionId.OpenPrism);
            yield return Snap("quarry");
            Require(beam.Stop == BeamStop.MissingStars,"crossing alone does not light the mirror");
            yield return TurnByHint();
            int revision = game.Revision;
            yield return Click(ActionId.OpenPrism);
            CheckRoute(clockPractice && !beam.Complete,"practice separate from island");
            yield return TurnByHint();
            Require(revision == game.Revision,"practice has no permanent effects");
            yield return VisitKeeper(ClockSite.Tower,true);
            Require(!ui.PositionOf(ActionId.RingClock,out _),"no early festival");
            yield return Click(ActionId.OpenPrism);
            yield return Snap("tower");
            yield return TurnByHint();
            yield return VisitKeeper(ClockSite.Camp,true);
            Dispatch(ActionId.Language);
            yield return Snap("camp-story-en");
            yield return Click(ActionId.OpenPrism);
            yield return Snap("camp-en");
            yield return TurnByHint();
            yield return Snap("invitation");
            Dispatch(ActionId.Language);
            yield return VisitKeeper(ClockSite.Tower,true);
            yield return Click(ActionId.Listen);
            yield return Snap("memory");
            yield return Click(ActionId.RingClock);
            Require(level.FestivalActive && game.Harbor == HarborLight.Lanterns &&
                page == Page.Festival && !profiles.Failed,"light the port");
            yield return new WaitForSecondsRealtime(.7f);
            yield return Snap("festival");
            for (int i = 0; i < LanternFestival.Views; i++)
            {
                Require(festivalAngle == i,"angle "+i);
                Simulate(new PlayerInput { Jump = true });
                for (int j = 0; j < 60 && takingPhoto; j++) yield return null;
                CheckRoute(!takingPhoto && page == Page.Festival,"return to festival from shutter");
                album.Scan();
                CheckRoute(album.Image && album.Region == Region.Harbor,"save festival photo");
                File.Copy(Path.Combine(PhotoDirectory,album.FileName),Path.Combine(reviewFolder,$"lights-{i}.png"),true);
                album.Dispose();
                alertTime = 0;
                Simulate(new PlayerInput { ChangeView = true });
                yield return new WaitForSecondsRealtime(.79f);
            }
            Simulate(new PlayerInput { Hide = true });
            yield return Snap("night");
            Back();
            yield return Snap("tavi");
            yield return Click(ActionId.EndFestival);
            Require(!level.FestivalActive && game.Harbor == HarborLight.Sunset,"restore sunset");
            yield return Snap("returned");
            yield return Click(ActionId.RingClock);
            Back();
            Back();
            Ticks(15);
            Require(page == Page.Play && keeper?.Site == ClockSite.Tower,"restore camera and body");
            yield return Snap("clockmaker");
            OpenJournal(1);
            yield return Click(ActionId.Fitting);
            Back();
            Back();
            Ticks(9);
            Require(Shader.GetGlobalVector("_WindSky").w > 3,"keep night after fitting");
            Simulate(new PlayerInput { Hangar = true });
            yield return Click(ActionId.TakeOff);
            Back();
            yield return Click(ActionId.Land);
            Back();
            Require(Shader.GetGlobalVector("_WindSky").w > 3,"keep night after flight");
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Slots);
            yield return Click(new ActionKey(ActionId.EnterSlot,1));
            yield return Sail(Region.Harbor);
            Require(!level.FestivalActive && game.RepairedClocks == 0 && game.Harbor == HarborLight.Waiting,
                "an unrelated slot has no progress or active lights");
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Slots);
            yield return Click(new ActionKey(ActionId.EnterSlot,0));
            yield return Sail(Region.Harbor);
            Require(level.FestivalActive && game.Harbor == HarborLight.Lanterns && game.RepairedClocks == 3,
                "reopen a lit port");
            Ticks(205);
            yield return Snap("market");
        }
    }
}
#endif
