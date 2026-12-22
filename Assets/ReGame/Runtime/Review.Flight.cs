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
        private IEnumerator FlightReview()
        {
            yield return Sail(Region.Harbor);
            Ticks(40);
            Walk(V(0,0,-5));
            Walk(V(-8.31f,0,.53f));
            Walk(V(-16,0,1.7f));
            LookAt(level.SchoolTarget);
            yield return Snap("school");
            Walk(V(-22.48f,0,2.21f));
            LookAt(level.SchoolTarget);
            Require(atSchool && !atGate && !atPier,"target the wing rack");
            yield return Snap("rack");
            Vector3 start = hero.Position;
            float yaw = hero.Yaw;
            bool third = hero.Third;
            int coins = game.Coins;
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Hangar,"flight school by the pier");
            yield return Snap("hangar");
            Dispatch(ActionId.Language);
            yield return Snap("hangar-en");
            Dispatch(ActionId.Language);
            Require(!ui.PositionOf(new ActionKey(ActionId.PilotStyle,1),out _),"locked scarf has no click target");
            Simulate(new PlayerInput { Hangar = true });
            Ticks(3);
            Simulate(new PlayerInput { Hangar = true });
            Require(page == Page.Hangar,"open by shortcut");
            yield return Click(ActionId.TakeOff);
            CheckRoute(page == Page.Flight && !level.Root.gameObject.activeSelf,"leave port");
            Ticks(24);
            Require(launchIn > 0 && run.Time == 0,"countdown keeps the clock at zero");
            yield return Snap("departure");
            Ticks(260);
            Require(run.Time > 0,"countdown starts flight");
            Simulate(new PlayerInput { ChangeView = true });
            Require(cockpit,"enter cockpit");
            yield return Snap("cockpit");
            float progress = run.Depth;
            PauseForFocusLoss();
            Ticks(150,new PlayerInput { Move = Vector2.right, Run = true });
            Require(page == Page.FlightPause && run.Depth == progress,"focus loss suspends flight");
            yield return Snap("pause");
            yield return Click(ActionId.Land);
            Require(airway == null && level.Root.gameObject.activeSelf && game.PilotRank == 0 &&
                start == hero.Position && yaw == hero.Yaw && third == hero.Third,"abandon without recording or moving");
            Simulate(new PlayerInput { Slot = 1 });
            Simulate(new PlayerInput { Accept = true });
            Ticks(1800);
            Require(run.Misses > 0 && launchIn == 0,"miss and fly on");
            for (int i = 0; i < 150 && crossingTime < .1f; i++) Simulate(default);
            yield return Snap("miss");
            Ticks(3300);
            CheckRoute(page == Page.FlightResults,"unranked arrival");
            Require(run.Recorded && run.Award == Medal.None && game.PilotRank == 0,"no free medals");
            yield return Snap("practice");
            var original = airway;
            Simulate(new PlayerInput { Rotate = true });
            Require(airway == original && run.Time == 0 && !run.Recorded,"restart in the same airspace");
            yield return PilotCourse(SkyRoute.Sunrise);
            Require(game.PilotRank == 3,"first course reward");
            yield return Click(ActionId.Land);
            yield return Click(new ActionKey(ActionId.PilotStyle,(int)Finish.Orchard));
            yield return Snap("unlock");
            Simulate(new PlayerInput { Slot = 2 });
            yield return PilotCourse(SkyRoute.Gorge);
            Require(game.PilotRank == 6 && game.Coins == coins,"both courses grant cosmetic rewards only");
            Simulate(new PlayerInput { Cancel = true });
            yield return Click(new ActionKey(ActionId.PilotStyle,(int)Finish.Twilight));
            yield return Snap("colors");
            Simulate(new PlayerInput { Action = true });
            Require(page == Page.Play && start == hero.Position && third == hero.Third &&
                yaw == hero.Yaw && atSchool,"walk away from the rack");
            Ticks(5);
            Simulate(new PlayerInput { ChangeView = true });
            Ticks(22);
            yield return Snap("scarf");
            int time = game.Record(SkyRoute.Gorge).Best;
            Simulate(new PlayerInput { Cancel = true });
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Require(game.PilotRank == 6 && game.Sail == Finish.Twilight && game.Record(SkyRoute.Gorge).Best == time,
                "pilot records and scarf restored from disk");
            Ticks(60);
            Simulate(new PlayerInput { ChangeView = true });
            Ticks(33,new PlayerInput { Move = Vector2.up });
            yield return Snap("return");
        }

        private IEnumerator PilotCourse(SkyRoute route)
        {
            CheckRoute(page == Page.Flight && run.Course.Route == route,"enter "+route);
            static float Axis(float d) => Mathf.Abs(d) < .67f ? 0 : Mathf.Sign(d);
            Simulate(new PlayerInput { Jump = true });
            int image = 0;
            for (int i = 0; i < 60*120 && !run.Finished; i++)
            {
                var h = run.Course.Hoops[run.Passed];
                Vector2 move = new Vector2(Axis(h.X-run.X-.17f*run.Side),Axis(h.Y-run.Y-.18f*run.Climb));
                Simulate(new PlayerInput { Move = move.normalized, Run = true });
                if (i%360 == 0) yield return null;
                if (i is 152 or 469 or 713 or 1179 or 1748 or 2408 or 2850 or 3430)
                {
                    string alias = route+"-"+(++image);
                    yield return Snap(alias);
                    if (i is 469 or 713 or 1179 or 1748 or 2408)
                    {
                        int before = run.Time;
                        Simulate(new PlayerInput { Photo = true });
                        for (int j = 0; j < 60 && takingPhoto; j++) yield return null;
                        CheckRoute(!takingPhoto && page == Page.FlightPause && run.Time == before,"photograph in flight");
                        album.Scan();
                        Require(album.Image && album.Region == Region.Harbor,"in-flight photograph");
                        File.Copy(Path.Combine(PhotoDirectory,album.FileName),Path.Combine(reviewFolder,alias+"-photo.png"),true);
                        album.Dispose();
                        Simulate(new PlayerInput { Cancel = true });
                    }
                }
            }
            CheckRoute(run.Finished && page == Page.FlightResults,"finish "+route);
            Require(run.Award == Medal.Gold && run.Recorded && game.Record(route).Best == run.Total,
                $"{route} gold in {run.Total} with {run.Centers} inner hoops");
            yield return Snap(route+"-gold");
            if (route == SkyRoute.Gorge)
            {
                Dispatch(ActionId.Language);
                yield return Snap("report-en");
                Dispatch(ActionId.Language);
            }
        }
    }
}
#endif
