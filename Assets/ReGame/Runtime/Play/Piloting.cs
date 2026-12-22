using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private const float ReadyTime = 3;
        private Airway airway;
        private Flight run;
        private FlightRecord previousFlight;
        private int previousRank;
        private bool atSchool, cockpit;
        private float launchIn, crossingTime;

        private void PilotStyle(Finish style)
        {
            if (page != Page.Hangar || game.ChooseSail(style) != Result.Ok) return;
            hero.Dress(game.Coat,game.Sail);
            hero.Pose(0);
            profiles.Flush(Now);
            sounds.Sound(Cue.Toggle);
            Notify(T("已换上新风帆和围巾","Sail and scarf equipped"),Sea,1.7f);
        }

        private void TakeOff(SkyRoute route)
        {
            if (page != Page.Hangar || !level.School || airway != null) return;
            sounds.StopToll();
            profiles.Flush(Now);
            fx.Reset();
            level.Root.gameObject.SetActive(false);
            sky.FlightLight(route);
            cockpit = false;
            airway = new Airway(transform,paint,FlightCourse.For(route),game.Sail,game.Coat);
            RetryFlight();
        }

        private void RetryFlight()
        {
            if (airway == null) return;
            run = new Flight(airway.Course.Route);
            previousFlight = game.Record(run.Course.Route);
            previousRank = game.PilotRank;
            crossingTime = 0;
            launchIn = ReadyTime;
            airway.Reset();
            Go(Page.Flight);
            sounds.Sound(Cue.Toggle);
        }

        private void LeaveFlight()
        {
            if (airway == null) return;
            airway.Root.gameObject.SetActive(false);
            Destroy(airway.Root.gameObject);
            airway = null;
            run = null;
            level.Root.gameObject.SetActive(true);
            IslandLighting();
            Physics.SyncTransforms();
            Go(Page.Hangar);
            bannerTime = 0;
            profiles.Flush(Now);
        }

        private void FlightPose()
        {
            airway.Pose(run,eyes,hero.FieldOfView,hero.Motion,cockpit,ReadyTime-launchIn);
        }

        private void PilotInput(PlayerInput input, float dt)
        {
            if (takingPhoto) return;
            if (input.Cancel || input.Skill) { Back(); return; }
            if (page != Page.Flight)
            {
                if (input.Rotate) { RetryFlight(); return; }
                if (page == Page.FlightPause)
                {
                    if (input.Photo) { TakePhoto(); return; }
                    if (input.ChangeView) { cockpit = !cockpit; FlightPose(); }
                }
                Dispatch(ui.Read(input));
                return;
            }
            if (input.Photo)
            {
                Back();
                TakePhoto();
                return;
            }
            if (input.ChangeView)
            {
                cockpit = !cockpit;
                sounds.Sound(Cue.Toggle,.65f);
            }
            if (launchIn > 0)
            {
                int old = Mathf.CeilToInt(launchIn);
                launchIn = input.Accept || input.Jump ? 0 : Mathf.Max(0,launchIn-dt);
                if (launchIn == 0) sounds.Sound(Cue.Travel,.69f);
                else if (Mathf.CeilToInt(launchIn) < old) sounds.Sound(Cue.Toggle,.75f);
                FlightPose();
                return;
            }

            int index = run.Passed;
            bool accelerating = run.Accelerating;
            run.Advance(new Rudder(input.Move.x,input.Move.y,input.Run),dt);
            if (!accelerating && run.Accelerating) sounds.Sound(Cue.Dash,.52f,0,.91f);
            crossingTime -= dt;
            if (index != run.Passed)
            {
                crossingTime = .93f;
                if (run.Last == Crossing.Missed) sounds.Sound(Cue.Turn,.73f,0,.71f);
                else
                {
                    float pitch = SoundDesign.BellPitch(WindChimes.All[(run.Chain-1)%WindChimes.All.Count]);
                    if (run.Last == Crossing.Center) sounds.Sound(Cue.Bell,.52f,0,pitch);
                    sounds.Sound(Cue.Take,.51f,0,pitch);
                }
            }
            FlightPose();
            if (!run.Finished) return;
            if (game.Land(run) == Result.Ok) profiles.Flush(Now);
            Go(Page.FlightResults);
        }
    }
}
