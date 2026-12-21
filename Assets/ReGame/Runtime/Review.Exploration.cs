#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator VisitChime(Chime id)
        {
            var stand = level.Find(id);
            CheckRoute(stand != null,"chime location " + id);
            Walk(stand.Target,2.52f);
            CheckRoute(chime == stand,$"focus {id} at {stand.Target} from {hero.Position}");
            yield return Snap("bell-"+id);
            int count = game.ChimeCount;
            Simulate(new PlayerInput { Action = true });
            CheckRoute(game.HasChime(id) && game.ChimeCount == count+1,"ring " + id);
            Ticks(6);
            Simulate(new PlayerInput { Action = true });
            Require(game.ChimeCount == count+1 && !profiles.Failed,"save and replay " + id);
            Ticks(22);
        }

        private IEnumerator ChimeTrip()
        {
            rolls = new System.Random(844);
            hero.Third = false;
            Walk(level.Entry+Y(1));
            Ticks(1,new PlayerInput { Chimes = true });
            Require(page == Page.Journal && journalTab == 4 && !game.SongComplete,"open wind chime journal");
            yield return Click(new ActionKey(ActionId.SelectChime,(int)Chime.Bluff));
            yield return Snap("songbook");
            yield return Click(ActionId.GuideChime);
            Require(guidingSong && wantedBell == Chime.Bluff,"mark a different clue");
            yield return VisitChime(Chime.Bluff);
            Require(wantedBell == Chime.Mill,"choose an unplayed chime on same island");
            Walk(level.Land.Point(1.2f,9));
            yield return VisitChime(Chime.Mill);
            Walk(level.Land.Point(2,10));
            yield return VisitChime(Chime.Grove);
            yield return Sail(Region.Harbor);
            Ticks(208);
            yield return Snap("two-stalls");
            Walk(level.NavigatorTarget,2.32f);
            Require(atNavigator && !atMerchant,"distinguish navigator and merchant");
            yield return Snap("mira");
            Simulate(new PlayerInput { Action = true });
            Require(page == Page.Journal && journalTab == 4 && !ui.PositionOf(ActionId.Ray,out _),"incomplete song");
            yield return Snap("port-clues");
            CheckRoute(!ui.PositionOf(ActionId.Ray,out _),"no early companion");
            Back();
            Ticks(4);
            Walk(V(0,1,-6));
            Walk(V(-6,1.4f,1.6f));
            Walk(V(-28,1.5f,1.6f));
            yield return VisitChime(Chime.Pier);
            Walk(V(-22,1.5f,1.6f));
            Walk(V(-6,1.4f,1.6f));
            Walk(V(-3,1.6f,5.2f));
            yield return VisitChime(Chime.Clock);
            yield return Sail(Region.Wilds);
            yield return VisitChime(Chime.Camp);
            Walk(V(0,0,-35));
            Walk(V(15,0,-32));
            yield return VisitChime(Chime.Quarry);
            Walk(V(0,0,-30));
            Walk(V(0,0,11));
            Walk(V(0,0,19));
            yield return VisitChime(Chime.Ruins);
            Require(!game.HasRay && game.SongComplete && SongRegion == Region.Harbor,"find all eight on foot");
            yield return Sail(Region.Harbor);
            Walk(level.NavigatorTarget,2.48f);
            Simulate(new PlayerInput { Action = true });
            yield return Snap("homecoming");
            yield return Click(ActionId.Song);
            yield return Click(ActionId.Ray);
            Require(page == Page.Play && game.HasRay && game.RayFollowing && !guidingSong,"welcome Pip");
            yield return Sail(Region.Home);
            Ticks(350);
            yield return new WaitForSecondsRealtime(2.3f);
            yield return Snap("pip-near");
            Ticks(1,new PlayerInput { ChangeView = true });
            yield return new WaitForSecondsRealtime(.65f);
            yield return Snap("pip-third");
            Ticks(1,new PlayerInput { Chimes = true });
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            yield return Snap("song-en");
            yield return Click(ActionId.Ray);
            Require(game.HasRay && !game.RayFollowing,"rest companion");
            Ticks(3);
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Ticks(5);
            Require(game.SongComplete && game.HasRay && !game.RayFollowing,"restore statuses");
            Ticks(1,new PlayerInput { Chimes = true });
            yield return Click(ActionId.Ray);
            Require(game.RayFollowing,"call companion back");
        }
    }
}
#endif
