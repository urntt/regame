#if REGAME_QA
using System;
using System.Collections;
using System.IO;
using ReGame.Core;
using UnityEngine;
using UnityEngine.Rendering;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string reviewFolder, reviewScene, reviewPhotos, reviewIslands;
        private bool expectedStorageBlock;
        private bool reviewFailed;
        private int rendered;
        private long reviewEpoch, reviewTicks;

        // Only the resume scenario may open a previous run, and only a generated test slot in this run directory.
        private string ReviewDirectory()
        {
            Guid id = Guid.NewGuid();
            string marker = Path.Combine(reviewFolder,"journey.txt");
            if (reviewScene == "resume")
            {
                id = Guid.ParseExact(File.ReadAllText(marker),"N");
                rolls = new System.Random(523);
            }
            else if (reviewScene == "journey")
            {
                reviewEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                File.WriteAllText(marker,id.ToString("N"));
                rolls = new System.Random(8371);
            }
            reviewPhotos = Path.Combine(reviewFolder,"Photos-"+id.ToString("N"));
            reviewIslands = Path.Combine(reviewFolder,"profiles-"+id.ToString("N"));
            return reviewIslands;
        }

        private void StartReview()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-windrestReview");
            if (index < 0) return;
            reviewing = true;
            reviewFolder = Path.GetFullPath(args[index + 1]);
            int scenario = Array.IndexOf(args, "-reviewScene");
            reviewScene = scenario < 0 ? "tour" : args[scenario + 1];
            Directory.CreateDirectory(reviewFolder);
            Application.logMessageReceived += ReviewLog;
            RenderPipelineManager.endCameraRendering += CountFrame;
            Application.runInBackground = true;
            AudioListener.volume = 0;
            Application.targetFrameRate = 60;
            StartCoroutine(Review());
        }

        private void CountFrame(ScriptableRenderContext context, Camera cam)
        {
            if (cam == eyes) rendered++;
        }

        private static void Require(bool condition, string activity)
        {
            if (!condition) Debug.LogError("ReGame: FAILED " + activity);
            else Debug.Log("ReGame: passed " + activity);
        }

        private void ReviewLog(string message, string trace, LogType type)
        {
            if (!expectedStorageBlock && message.StartsWith("Cannot write island.",StringComparison.Ordinal))
                reviewFailed = true;
            if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
                reviewFailed = true;
            if (type == LogType.Exception) Application.Quit(1);
        }

        private IEnumerator Snap(string name, Action<Texture2D> inspect = null)
        {
            int last = rendered;
            for (int i = 0; i < 5; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var capture = ScreenCapture.CaptureScreenshotAsTexture();
            inspect?.Invoke(capture);
            var bytes = capture.EncodeToPNG();
            int dark = 0, bright = 0, magenta = 0;
            for (int y = 0; y < 20; y++)
            for (int x = 0; x < 20; x++)
            {
                Color pixel = capture.GetPixel(x * capture.width / 20, y * capture.height / 20);
                if (pixel.grayscale < 0.45f) dark++;
                if (pixel.grayscale > 0.12f) bright++;
                if (pixel.r > 0.94f && pixel.g < 0.08f && pixel.b > 0.94f) magenta++;
            }
            Require(rendered > last && dark > 0 && bright > 10 && magenta < 5, "render " + name);
            File.WriteAllBytes(Path.Combine(reviewFolder, name + ".png"), bytes);
            Destroy(capture);
            Debug.Log("ReGame: frame " + name);
        }

        private IEnumerator Review()
        {
            if (reviewScene is not ("tour" or "ui" or "field" or "build" or "battle" or "port" or "journey" or "resume"
                or "audio" or "plans" or "chimes" or "home" or "trial" or "photo" or "performance" or "crossings"
                or "lettering" or "storage" or "cabin" or "beacon" or "flight" or "atlas" or "workshop" or "fitting"
                or "lanterns" or "gallery" or "tideforge" or "controls" or "settings" or "manual"))
                throw new InvalidOperationException("Unknown review scene " + reviewScene);
            for (int i = 0; i < 28; i++) yield return null;
            yield return Snap("menu");
            if (reviewScene == "manual")
            {
                yield return ManualReview();
                FinishReview();
                yield break;
            }
            if (reviewScene == "settings")
            {
                yield return SettingsReview();
                FinishReview();
                yield break;
            }
            if (reviewScene == "controls")
            {
                yield return ControlsReview();
                FinishReview();
                yield break;
            }
            if (reviewScene == "cabin")
            {
                yield return CabinReview();
                FinishReview();
                yield break;
            }
            if (reviewScene == "lettering")
            {
                yield return LetteringReview();
                FinishReview();
                yield break;
            }
            if (reviewScene is "journey" or "resume")
            {
                if (reviewScene == "journey") yield return FreshStart();
                else yield return AwayAndBack();
                FinishReview();
                yield break;
            }
            if (reviewScene == "ui")
            {
                Require(ui.Han,"Chinese font fallback");
                yield return Click(ActionId.Options);
                yield return Snap("settings");
                yield return Click(new ActionKey(ActionId.Language,1));
                yield return Click(ActionId.Back);
                yield return Snap("english");
                yield return Click(ActionId.Language);
                yield return Click(ActionId.Slots);
                yield return Snap("slots");
                yield return Click(new ActionKey(ActionId.EnterSlot,0));
                Require(page == Page.Play && game != null,"create and enter slot");
                Back();
                yield return Snap("pause");
                yield return Click(ActionId.ReturnToTitle);
                Require(profiles.State[0] == LoadState.Ready,"save on return");
                yield return Click(ActionId.Slots);
                yield return Snap("saved");
                yield return Click(ActionId.Back);
                yield return Click(ActionId.Begin);
                Require(page == Page.Play && game != null,"resume slot");
            }
            else Enter(0);
            bannerTime = 0;
            hero.Third = false;
            hero.Warp(level.Entry);
            for (int i = 0; i < 60; i++) hero.Step(default, 1f / 60);
            yield return Snap("first");
            Require(hero.Grounded, "ground contact");
            var start = hero.Position;
            hero.Step(new PlayerInput { ChangeView = true }, 1f / 60);
            Require(hero.Third && Vector3.Distance(start, hero.Position) < 0.06f, "camera switch in place");
            yield return Snap("third");
            CheckMovement();
            if (reviewScene == "field") yield return FieldReview();
            if (reviewScene == "build") yield return BuildingReview();
            if (reviewScene == "plans") yield return PlansReview();
            if (reviewScene == "chimes") yield return ChimeTrip();
            if (reviewScene == "home") yield return FurnishedHome();
            if (reviewScene == "beacon") yield return LighthouseReview();
            if (reviewScene == "flight") yield return FlightReview();
            if (reviewScene == "atlas") yield return AtlasReview();
            if (reviewScene == "workshop") yield return WorkshopReview();
            if (reviewScene == "lanterns") yield return LanternReview();
            if (reviewScene == "gallery") yield return GalleryReview();
            if (reviewScene == "tideforge") yield return TideReview();
            if (reviewScene == "fitting") yield return FittingReview();
            if (reviewScene == "battle") yield return BattleReview();
            if (reviewScene == "trial") yield return TrialReview();
            if (reviewScene == "photo") yield return PhotoReview();
            if (reviewScene == "performance") yield return PerformanceReview();
            if (reviewScene == "crossings") yield return Crossings();
            if (reviewScene == "storage") yield return StorageReview();
            if (reviewScene == "port") yield return HarborReview();
            if (reviewScene == "audio") yield return SoundReview();
            if (reviewScene == "tour")
            {
                hero.Warp(V(-5,0,0), 147, 12);
                yield return Snap("grove");
                hero.Warp(V(3,0,3), 32, -12);
                yield return Snap("mill");
                worldClock = Atmosphere.DayLength*.31f;
                yield return Snap("dusk");
                worldClock = Atmosphere.DayLength*.49f;
                yield return Snap("midnight");
                hero.Warp(V(0,0,-8),0,-4);
                yield return Snap("moonrise");
            }
            FinishReview();
        }

        private void FinishReview()
        {
            RenderPipelineManager.endCameraRendering -= CountFrame;
            if (reviewFailed) Debug.LogError("ReGame: review failed.");
            else Debug.Log("ReGame: review complete.");
            Application.Quit(reviewFailed ? 1 : 0);
        }

        private IEnumerator Click(ActionKey key)
        {
            for (int i = 0; i < 3; i++) yield return null;
            bool found = ui.PositionOf(key,out var point);
            Require(found,"button " + key.Id);
            if (!found) throw new InvalidOperationException("Missing control " + key.Id);
            Step(new PlayerInput { Pointer = point, Attack = true },1f/60);
        }

        private void Ticks(int count, PlayerInput input = default)
        {
            for (int i = 0; i < count; i++) Simulate(input);
        }

        private void Simulate(PlayerInput input)
        {
            const float dt = 1f / 60;
            if (reviewEpoch > 0)
            {
                reviewTicks++;
                profiles.Tick(Now);
            }
            AgeNotices(dt);
            alertTime -= dt;
            Step(input,dt);
        }

        private void Approach(Vector3 point, float distance, float yaw = 0, bool third = false)
        {
            hero.Third = third;
            Vector3 p = point - Turn(yaw)*Vector3.forward*distance;
            var ground = level.Land.Point(p.x,p.z);
            float angle = Mathf.Atan2(ground.y+1.59f-point.y+(third ? .68f : 0),distance+(third ? 4.1f : 0))*Mathf.Rad2Deg;
            hero.Warp(ground,yaw,angle);
            Ticks(34);
        }

        private void Harvest(Item type, bool third = false)
        {
            Site target = level.Nearest(type,hero.Position);
            Require(target != null, "available " + type);
            Approach(target.Target,2.43f,0,third);
            Require(site == target, "focus " + type);
            int start = game.Bag(type);
            Ticks(135,new PlayerInput { HeldAction = true });
            Require(game.Bag(type) > start && !target.Available, "gather " + type);
        }

        private IEnumerator FieldReview()
        {
            hero.Warp(level.Entry);
            hero.Third = false;
            Ticks(32);
            yield return Snap("guide-start");
            Approach(level.Nearest(Item.Wood,hero.Position).Target,2.45f);
            Ticks(15,new PlayerInput { Held = true });
            yield return Snap("harvest");
            Harvest(Item.Wood);
            Harvest(Item.Wood,true);
            Harvest(Item.Stone,true);
            Harvest(Item.Stone);
            Require(game.CurrentGoal == Goal.Bench,"wood and stone milestone");
            yield return Snap("earned");
            Step(new PlayerInput { Bag = true },1f/60);
            yield return Snap("journal");
            yield return Click(new ActionKey(ActionId.Tab,1));
            yield return Snap("equipment");
            yield return Click(new ActionKey(ActionId.Tab,2));
            Require(NextUnlock(Item.Berry).Contains(NameOf(Piece.Gardener)),"gardener discovery at the berry collection threshold");
            yield return Snap("skills");
            yield return Click(new ActionKey(ActionId.Tab,3));
            yield return Snap("journey");
            Back();
            Ticks(5);
            Step(new PlayerInput { Guide = true },1f/60);
            yield return Snap("guide");
            Back();
            Ticks(10);
            Step(new PlayerInput { Map = true },1f/60);
            yield return Snap("chart");
            yield return Click(new ActionKey(ActionId.Destination,(int)Region.Wilds));
            yield return Click(ActionId.Travel);
            Require(level.Zone == Region.Wilds,"travel to the Wilds");
            Ticks(20);
            yield return Snap("wilds");
            hero.Third = false;
            hero.Warp(level.Entry,34,-4);
            Ticks(265);
            yield return Snap("mines");
            hero.Warp(level.Entry,-72,1);
            Ticks(28);
            yield return Snap("camp");
            hero.Warp(level.Entry);
            Ticks(12);
            Harvest(Item.Iron,true);
            Harvest(Item.Crystal);
            Require(game.Bag(Item.Crystal) >= 2, "crystal experience");
        }

        private void CheckMovement()
        {
            Vector3 start = hero.Position;
            const float dt = 1f / 60;
            for (int i = 0; i < 60; i++)
                hero.Step(new PlayerInput { Move = Vector2.up, Run = true }, dt);
            Require(hero.Position.z > start.z + 6, "sprint");
            hero.Step(new PlayerInput { Jump = true }, dt);
            for (int i = 1; i < 20; i++) hero.Step(default, dt);
            Require(hero.Position.y > start.y + 1, "jump height");
            for (int i = 0; i < 60; i++) hero.Step(default, dt);
            Require(hero.Grounded && hero.Position.y < start.y + 0.08f, "landing");
            start = hero.Position;
            hero.Step(new PlayerInput { Dodge = true, Move = Vector2.right }, dt);
            Require(hero.Dodging && hero.Stamina < 100, "dodge stamina");
            for (int i = 0; i < 15; i++) hero.Step(default, dt);
            Require(hero.Position.x > start.x + 2.3f && !hero.Dodging, "dodge motion");
            hero.Warp(V(-6,0,-1.58f));
            hero.Step(default,dt);
            Require(Vector3.Distance(eyes.transform.position, hero.Head) < 1.6f, "camera wall avoidance");
        }
    }
}
#endif
