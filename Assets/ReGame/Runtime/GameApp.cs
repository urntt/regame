using System;
using System.Collections.Generic;
using System.IO;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    /// <summary>Composition root. Gameplay and menu actions share the same entry points in a review player.</summary>
    [DisallowMultipleComponent]
    public sealed partial class GameApp : MonoBehaviour
    {
        private const int TargetFrameRate = Preferences.DefaultCap;
        private const float MaximumStep = .05f;
        private Palette paint;
        private Camera eyes;
        private Hero hero;
        private Atmosphere sky;
        private Soundscape sounds;
        private Level level;
        private readonly Dictionary<Region,Level> islands = new Dictionary<Region,Level>();
        [SerializeField,HideInInspector] private string interfaceCharacters = "";
        private Interface ui;
        private Profiles profiles;
        private Preferences prefs;
        private Adventure game => profiles.Current;
        private Page page, parentPage, quitOrigin;
        private bool reviewing, allowQuit;
        private ResumeInput resumeInput;
        private float worldTime, pageTime;
        private float bannerTime, alertTime;
        private string alert;
        private Color alertColor;
        private Tool tool;
        private long Now
        {
            get
            {
#if REGAME_QA
                if (reviewEpoch > 0) return reviewEpoch+reviewTicks/60;
#endif
                return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            }
        }

        private void Awake()
        {
            useGUILayout = false;
            Application.targetFrameRate = TargetFrameRate;
            QualitySettings.vSyncCount = 0;
            paint = new Palette();
            eyes = Node(transform, "Eyes").gameObject.AddComponent<Camera>();
            eyes.tag = "MainCamera";
            eyes.gameObject.AddComponent<AudioListener>();
            sky = new Atmosphere(transform, eyes, paint);
            hero = new Hero(transform, eyes, paint);
            string directory = Path.Combine(Application.persistentDataPath, "Islands");
#if REGAME_QA
            StartReview();
            if (reviewing) directory = ReviewDirectory();
#endif
            ui = new Interface();
            profiles = new Profiles(directory);
            prefs = new Preferences(reviewing,ui.Han);
            prefs.Apply(hero, sky);
            sounds = new Soundscape(transform);
            fx = new Effects(transform,eyes,paint);
            Travel(Region.Home);
            Go(Page.Title);
            Application.wantsToQuit += CanQuit;
        }

        private void Travel(Region zone, bool eclipse = false)
        {
            if (eclipse && (zone != Region.Vault || game?.EclipseOpen != true)) return;
            if (zone == Region.Tideforge && game?.VaultCleared != true) return;
            game?.EndTide();
            forgeDoor = null;
            if (level?.FestivalActive == true) sounds.StopToll();
            site = null;
            chime = null;
            keeper = null;
            atGate = atMerchant = atPier = atNavigator = atBeacon = atSchool = atMill = false;
            preview?.Erase();
            preview = targeted = fixture = station = null;
            building = false;
            EndBlueprint();
            attackTimer = 0;
            fx.Reset();
            encounter?.ReleaseActors();
            if (level != null)
            {
                level.Follow(hero,worldTime,0,false);
                level.Root.gameObject.SetActive(false);
            }
            if (game == null)
            {
                // A closed slot must never supply scenery, colliders or cooldowns to another slot.
                ReleaseCharts();
                foreach (var island in islands.Values) Destroy(island.Root.gameObject);
                islands.Clear();
            }
            if (!islands.TryGetValue(zone,out level))
            {
                level = new Level(transform,zone,paint);
                islands.Add(zone,level);
            }
            level.Arrive(game,worldClock,eclipse);
            waypoint = null;
            IslandLighting();
            hero.Warp(level.Entry,0,zone == Region.Harbor ? -4 : 6);
            if (game != null)
            {
                game.Visit(zone);
                if (zone == Region.Tideforge) game.BeginTide();
            }
            Engage();
            if (game != null)
            {
                sounds.Sound(Cue.Travel,.82f);
                RefreshStats();
                profiles.Flush(Now);
            }
            bannerTime = 3.2f;
        }

        private void Enter(int slot)
        {
            if (!profiles.Open(slot, Now, out int earnings))
            {
                Go(Page.Slots);
                Notify(T("无法读取这座岛，已保留原件","Cannot load this island. Original files preserved."),Sunset);
                return;
            }
            life = new Life(game);
            ResetSession();
            tool = Tool.Sword;
            hero.Third = false;
            hero.Dress(game.Coat,game.Sail);
            hero.Equip(tool,game.Blade);
            Travel(Region.Home);
            Go(Page.Play);
            if (profiles.State[slot] == LoadState.Recovered)
                Notify(T("已从备份恢复，损坏的存档已保留","Recovered from backup. Previous file preserved."),Honey,7);
            else if (earnings > 0)
                Notify(T($"离开期间，助手已产出 {earnings} 份材料",$"Your helpers produced {earnings} items while away."),Sea,5);
        }

        private void Go(Page next)
        {
            if (page != next && next != Page.Title)
            {
                if (next == Page.Victory || next == Page.FlightResults && run.Award != Medal.None) sounds.Sound(Cue.Win);
                else if (next == Page.Down) sounds.Sound(Cue.Down);
                else if (next != Page.Play && next != Page.Flight) sounds.Sound(Cue.Turn,.72f);
            }
            if (building && next is not (Page.Play or Page.Manual)) BuildMode(false);
            if (page == Page.Manual && next != Page.Manual) ReleaseTable();
            if (page == Page.Atlas && next != Page.Atlas) chart.Close();
            if (page == Page.Map && next != Page.Map) stampZone = null;
            if (gallery != null && next is not (Page.Gallery or Page.Exhibit)) ReleaseGallery();
            if (page == Page.Storage && next != Page.Storage) packing = null;
            if (page == Page.Fitting && next != Page.Fitting) ReleaseFitting();
            if (next == Page.Atlas) chart.Open(level,encounter,hero.Position,waypoint);
            if (page != next) alertTime = 0;
            confirmSaleUntil = 0;
            confirmRepairUntil = 0;
            pageTime = 0;
            if (page == Page.Options) { prefs.Store(); draggingOption = ActionId.None; }
            if (next == Page.Options && page is not (Page.Controls or Page.Quit) || next == Page.Manual && page != Page.Quit)
                parentPage = page;
            if (next == Page.Quit) quitOrigin = page;
            page = next;
            bool playing = page == Page.Play;
            bool looking = playing || page is Page.Photo or Page.Flight or Page.Gallery;
            hero.Display(game != null && airway == null && fitting == null && !InStory && page != Page.Exhibit);
            if (game == null) TitlePose();
            else if (airway != null) FlightPose();
            else if (fitting != null) fitting.Pose(eyes,worldTime,hero.Motion);
            else if (gallery != null) GalleryPose();
            else if (next == Page.Overlook) BeaconPose();
            else if (InStory) StoryPose();
            else hero.Pose(0,building);
            Cursor.lockState = !looking || reviewing ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = !looking || reviewing;
            if (playing || page == Page.Gallery) resumeInput.Arm();
            ui.ResetInput();
        }

        private void TitlePose()
        {
            float t = worldTime * .084f;
            eyes.fieldOfView = 48;
            eyes.transform.position = V(-7.5f + 1.64f * Mathf.Cos(t), 7.65f + .39f * Mathf.Sin(t), -15);
            eyes.transform.LookAt(V(4.14f,5.81f,13));
        }

        private void Notify(string message, Color color = default, float seconds = 2.5f)
        {
            if (color == Sunset) sounds.Sound(Cue.Denied);
            alert = message;
            alertColor = color == default ? Ivory : color;
            alertTime = seconds;
        }

        private void Back()
        {
            switch (page)
            {
                case Page.Play:
                    if (building) { BuildMode(false); return; }
                    profiles.Flush(Now);
                    Go(Page.Pause);
                    break;
                case Page.Photo: EndPhotos(); break;
                case Page.Flight: Go(Page.FlightPause); profiles.Flush(Now); break;
                case Page.FlightPause: Go(Page.Flight); break;
                case Page.FlightResults: LeaveFlight(); break;
                case Page.Overlook: Go(Page.Beacon); break;
                case Page.Prism:
                    if (!clockPractice) profiles.Flush(Now);
                    Go(Page.Story);
                    break;
                case Page.Festival: Go(Page.Story); break;
                case Page.Fitting: Go(fittingOrigin); break;
                case Page.Exhibit: Go(Page.Gallery); break;
                case Page.Gallery: Go(Page.Play); break;
                case Page.Controls: CloseBindings(); break;
                case Page.Title: Go(Page.Quit); break;
                case Page.Quit: Go(quitOrigin); break;
                case Page.Options:
                case Page.Manual:
                    Go(parentPage);
                    break;
                case Page.Slots: Go(Page.Title); break;
                case Page.Archive: Go(Page.Slots); break;
                case Page.Victory:
                case Page.Down: Respawn(false); break;
                default: Go(Page.Play); break;
            }
        }

        private void Dispatch(ActionKey action)
        {
            if (action.Id != ActionId.None) sounds.Sound(Cue.Tap,.71f);
            if (action.Id is not (ActionId.None or ActionId.Sell)) confirmSaleUntil = 0;
            switch (action.Id)
            {
                case ActionId.None: return;
                case ActionId.Begin:
                    if (profiles.Recent >= 0) Enter(profiles.Recent);
                    else if (profiles.FirstEmpty >= 0) Enter(profiles.FirstEmpty);
                    else Go(Page.Slots);
                    break;
                case ActionId.Slots: Go(Page.Slots); break;
                case ActionId.EnterSlot: Enter(action.Value); break;
                case ActionId.Archive:
                    profiles.SlotToArchive = action.Value;
                    Go(Page.Archive);
                    break;
                case ActionId.ConfirmArchive:
                    bool moved = profiles.Archive(profiles.SlotToArchive);
                    Go(Page.Slots);
                    if (moved) Notify(T("已归档，可在空位开始新旅程","Island archived. The slot is now free."),Sea);
                    else Notify(T("无法移动档案，请检查存储权限","Archive failed. Check your storage permissions."),Sunset);
                    break;
                case ActionId.Options: Go(Page.Options); break;
                case ActionId.Controls: Go(Page.Controls); break;
                case ActionId.Manual: OpenManual(); break;
                case ActionId.Resume: Go(Page.Play); break;
                case ActionId.RetrySave:
                    if (page == Page.Pause && profiles.Flush(Now)) Notify(T("进度已保存","Progress saved"),Sea);
                    break;
                case ActionId.SaveCopy:
                    if (page != Page.Pause || !profiles.Failed) break;
                    if (profiles.SaveCopy(action.Value,Now))
                        Notify(T($"已另存。接下来使用岛屿 0{profiles.Active+1}。",
                            $"Saved a copy. Now playing on island 0{profiles.Active+1}."),Sea,5);
                    else Notify(T("该空位不可用，原存档未被覆盖。","Slot unavailable. The original save is intact."),Sunset,5);
                    break;
                case ActionId.Camera: BeginPhotos(); break;
                case ActionId.Fitting: OpenFitting(); break;
                case ActionId.ChooseRoom: BeginChamber((TideRoom)action.Value); break;
                case ActionId.ChangeArt: ChangeTechnique(); break;
                case ActionId.TryBlade:
                case ActionId.TryCoat:
                case ActionId.TryRelic:
                case ActionId.ResetSet:
                case ActionId.ApplySet: ChangeSet(action); break;
                case ActionId.Portrait: TakePhoto(); break;
                case ActionId.Listen: storyDetail = !storyDetail; break;
                case ActionId.SeekKeeper: SeekKeeper((ClockSite)action.Value); break;
                case ActionId.OpenPrism: OpenPrism(); break;
                case ActionId.TurnMirror:
                case ActionId.RestoreDials:
                case ActionId.ClockHint: AdjustPrism(action); break;
                case ActionId.RingClock: RingClock(true); break;
                case ActionId.EndFestival: RingClock(false); break;
                case ActionId.Angle: NextFestivalView(); break;
                case ActionId.TakeOff: TakeOff((SkyRoute)action.Value); break;
                case ActionId.PilotStyle: PilotStyle((Finish)action.Value); break;
                case ActionId.RetryFlight: RetryFlight(); break;
                case ActionId.Land: LeaveFlight(); break;
                case ActionId.FlightPhoto: TakePhoto(); break;
                case ActionId.ReturnToTitle:
                    if (!profiles.Close(Now)) break;
                    Travel(Region.Home);
                    alertTime = 0;
                    Go(Page.Title);
                    break;
                case ActionId.Back: Back(); break;
                case ActionId.Quit: Go(Page.Quit); break;
                case ActionId.ConfirmQuit:
                    bool acceptedLoss = profiles.Failed && action.Value == 1;
                    if (!profiles.Flush(Now) && !acceptedLoss) break;
                    allowQuit = true;
                    Application.Quit();
                    break;
                case ActionId.Home: Travel(Region.Home); Go(Page.Play); break;
                case ActionId.Respawn: Respawn(false); break;
                case ActionId.Retry: Respawn(true); break;
                case ActionId.Destination: destination = (Region)action.Value; break;
                case ActionId.Difficulty: chartEclipse = action.Value == 1 && game.EclipseOpen; break;
                case ActionId.Travel: Fly(); break;
                case ActionId.Atlas: OpenAtlas(); break;
                case ActionId.GlobalMap: OpenMap(); break;
                case ActionId.MapLayer: chart.Select((ChartLayer)action.Value); break;
                case ActionId.FollowMark: SetMark(chart.Rows[action.Value].point); break;
                case ActionId.ClearMark: SetMark(null); break;
                case ActionId.Journal: OpenJournal(action.Value); break;
                case ActionId.Tab: journalTab = action.Value; break;
                case ActionId.SelectStamp: readingStamp = (Stamp)action.Value; break;
                case ActionId.StampGuide: FollowStamp(); break;
                case ActionId.FindMill: StampRoute(Region.Home,Landmark.Mill); break;
                case ActionId.BrowseExhibit: InspectExhibit(action.Value); break;
                case ActionId.Track: reading = (Goal)action.Value; break;
                case ActionId.Pin: ToggleTracking(); break;
                case ActionId.SelectOrder: SelectOrder(action.Value); break;
                case ActionId.Fulfill: SendOrder(); break;
                case ActionId.SelectSignal: SelectSignal((Finish)action.Value); break;
                case ActionId.Admire: Go(Page.Overlook); break;
                case ActionId.SelectChime:
                    readingBell = (Chime)action.Value;
                    if (game.HasChime(readingBell)) PlayNote(readingBell);
                    break;
                case ActionId.GuideChime: GuideSong(); break;
                case ActionId.Ray: Companion(); break;
                case ActionId.Song: if (game.SongComplete) sounds.Sound(Cue.Melody); break;
                case ActionId.Item: picked = (Item)action.Value; break;
                case ActionId.Gear: Equip((Gear)(action.Value/10),action.Value%10); break;
                case ActionId.Relic: Wear((Relic)action.Value); break;
                case ActionId.Eat: Eat((Item)action.Value); break;
                case ActionId.Recipe: recipe = (Recipe)action.Value; break;
                case ActionId.Craft: Craft(); break;
                case ActionId.Batch: SelectBatch(action.Value); break;
                case ActionId.Packing: PreviewPacking((ChestMode)action.Value); break;
                case ActionId.Pack: SortStorage(); break;
                case ActionId.Quantity: quantity = action.Value; break;
                case ActionId.Transfer: Exchange(action.Value,true); break;
                case ActionId.Buy: Exchange(1,false); break;
                case ActionId.Sell: Exchange(0,false); break;
                case ActionId.Collect: Operate(false); break;
                case ActionId.Upgrade: Operate(true); break;
                case ActionId.RestAt: RestAt(action.Value); break;
                case ActionId.CollectAll: ReceiveAll(); break;
                default:
                    if (action.Id >= ActionId.Language && action.Id <= ActionId.Window)
                    {
                        if (action.Id == ActionId.Language)
                        {
                            notices.Clear();
                            alertTime = 0;
                        }
                        prefs.Change(action);
                        prefs.Apply(hero,sky);
                    }
                    break;
            }
        }

        private void Update()
        {
            float dt = Mathf.Min(MaximumStep,Time.unscaledDeltaTime);
            worldTime += dt;
            pageTime += dt;
            alertTime -= dt;
            AgeNotices(dt);
            if (table != null) table.Pose(eyes,ui.H,hero.Motion);
            else if (fitting != null) fitting.Pose(eyes,worldTime,hero.Motion);
            else if (gallery != null) GalleryPose();
            else if (airway == null) UpdateIsland(dt);
            sounds.Tick(dt,level,hero,page,prefs.Music,encounter?.Fighting == true,level.Zone == Region.Home && sky.Night ||
                level.FestivalActive && airway == null,
                run?.Accelerating == true);
            if (reviewing) return;
            profiles.Tick(Now);
            Step(PlayerInput.Read(prefs.Keyboard,Listening),dt);
        }

        private void UpdateIsland(float dt)
        {
            PrepareChart();
            level.Step(worldTime);
            if (level.FestivalActive && level.Festival.Burst && page is Page.Play or Page.Festival)
                sounds.Sound(Cue.Firework,page == Page.Festival ? .48f : .27f,level.Festival.Pan);
            if (page == Page.Overlook) BeaconPose();
            if (InStory) StoryPose();
            if (game != null) level.Follow(hero,worldTime,dt,game.RayFollowing && !building && !InStory &&
                encounter?.Fighting != true && page is not (Page.Down or Page.Victory));
            if (game != null && (level.Zone == Region.Home || level.FestivalActive))
            {
                if (level.Zone == Region.Home) sky.Daylight(SkyTime);
                level.UpdateLamps(eyes.transform.position);
            }
            foreach (var house in level.Houses) house.Animate(worldTime,dt);
            if (game == null) TitlePose();
        }

        private void Step(PlayerInput input, float dt)
        {
            if (prefs.InvertY && page is Page.Play or Page.Photo or Page.Gallery) input.Look.y = -input.Look.y;
            if (page == Page.Controls) { BindingInput(input); return; }
            if (page == Page.Manual) { ManualInput(input,dt); return; }
            if (page == Page.TideChart) { TideInput(input); return; }
            if (page == Page.Atlas) { AtlasInput(input); return; }
            if (gallery != null) { GalleryInput(input,dt); return; }
            if (InStory) { StoryInput(input); return; }
            if (page == Page.Fitting) { FittingInput(input,dt); return; }
            if (page == Page.Map && input.LocalMap) { OpenAtlas(); return; }
            if (airway != null && page != Page.Quit) { PilotInput(input,dt); return; }
            if (page == Page.Photo) { PhotoStep(input,dt); return; }
            if (page == Page.Overlook)
            {
                if (takingPhoto) return;
                if (input.Jump) { TakePhoto(); return; }
            }
            if (input.Guide && page == Page.Pause && !profiles.Failed) { OpenManual(); return; }
            if (input.Photo && page is Page.Play or Page.Pause) { BeginPhotos(); return; }
            if (input.Cancel) { Back(); return; }
            if (page != Page.Play)
            {
                if (page == Page.Journal && journalTab == 1 && input.Technique) { ChangeTechnique(); return; }
                if (page == Page.Hangar)
                {
                    if (input.Hangar || input.Action) { Back(); return; }
                    if (input.Slot >= 1 && input.Slot <= FlightCourse.Count)
                    {
                        TakeOff((SkyRoute)(input.Slot-1));
                        return;
                    }
                }
                if (input.Track && page is Page.Craft or Page.Workshop or Page.Beacon) { ToggleTracking(); return; }
                if (input.Chimes && page == Page.Journal)
                {
                    if (journalTab == 4) Back();
                    else OpenJournal(4);
                    return;
                }
                if (input.Action && (page is Page.Craft or Page.Storage or Page.Workshop or Page.Shop or Page.Rest or Page.Relay ||
                    page is Page.Beacon or Page.Overlook || page == Page.Journal && atNavigator))
                { Back(); return; }
                if ((input.Map && page == Page.Map) || ((input.Bag || input.Inspect) && page == Page.Journal)) { Back(); return; }
                if (page == Page.Journal && input.Slot is >= 1 and <= 6) journalTab = input.Slot-1;
                if (page == Page.Map && input.Slot is >= 1 and <= 5) destination = (Region)(input.Slot-1);
                if (input.Skill && page != Page.Title) { Back(); return; }
                var selection = ui.Read(input);
                if (page == Page.Options && DragSetting(input)) return;
                Dispatch(selection);
                return;
            }
            resumeInput.Filter(ref input);
            Play(input,dt);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || ui == null) return;
            if (takingPhoto && (gallery != null || page is Page.Photo or Page.Overlook or Page.FlightPause or Page.Fitting or Page.Festival)) return;
#if REGAME_QA
            long paintStart = System.Diagnostics.Stopwatch.GetTimestamp();
#endif
            ui.Begin();
            ui.Prime(interfaceCharacters,En,game == null);
            switch (page)
            {
                case Page.Title: Title(); break;
                case Page.Pause: PauseMenu(); break;
                case Page.Photo: Viewfinder(); break;
                case Page.Down:
                case Page.Victory: ResultScreen(); break;
                case Page.Slots: Slots(); break;
                case Page.Archive:
                case Page.Quit: Confirm(); break;
                case Page.Options: Options(); break;
                case Page.Controls: Controls(); break;
                case Page.Manual: Manual(); break;
                case Page.Journal: Journal(); break;
                case Page.Map: Map(); break;
                case Page.Atlas: Atlas(); break;
                case Page.TideChart: TideChart(); break;
                case Page.Fitting: if (!hideFitting) FittingMenu(); break;
                case Page.Gallery:
                case Page.Exhibit: if (!hideGallery) GalleryMenu(); break;
                case Page.Craft: Forge(); break;
                case Page.Workshop: HelperMenu(); break;
                case Page.Rest: RestMenu(); break;
                case Page.Relay: RelayMenu(); break;
                case Page.Beacon: Logbook(); break;
                case Page.Overlook: Overlook(); break;
                case Page.Story: Story(); break;
                case Page.Prism: Prism(); break;
                case Page.Festival: if (!hideFestival) FestivalMenu(); break;
                case Page.Hangar: Hangar(); break;
                case Page.Flight: FlightHud(); break;
                case Page.FlightPause: FlightBreak(); break;
                case Page.FlightResults: FlightReport(); break;
                case Page.Storage:
                case Page.Shop: Trading(); break;
                case Page.Play: Hud(); break;
            }
            if (alertTime > 0 && (!profiles.Failed || page == Page.Pause))
                Message(alert,alertColor,page != Page.Play ? ui.H-49 : encounter?.Trap.Charging == true ? ui.H-288 : ui.H*.71f,Mathf.Clamp01(alertTime*4));
            if (profiles.Failed && page is not (Page.Pause or Page.Quit))
                Message(T("未能保存。进度仍在内存中，请到暂停菜单重试或另存。",
                    "Unsaved progress. Open the pause menu to retry or save a copy."),
                    Sunset,ui.H-67,1);
#if REGAME_QA
            lastUiMs = (System.Diagnostics.Stopwatch.GetTimestamp()-paintStart)*1000d/System.Diagnostics.Stopwatch.Frequency;
#endif
        }

        private void Message(string text, Color color, float y, float alpha)
        {
            float w = Mathf.Min(ui.W-80,ui.Width(text,18,true)+57);
            ui.Alpha = alpha;
            ui.Fill(ui.X-w/2,y,w,42,ShadeColor,21);
            ui.Mid(ui.X-w/2+10,y,w-20,42,text,18,color,true);
            ui.Alpha = 1;
        }

        private bool CanQuit()
        {
            if (allowQuit || reviewing || profiles == null) return true;
            if (page == Page.Options) prefs.Store();
            if (profiles.Flush(Now)) return true;
            if (page == Page.Photo) EndPhotos(true);
            if (page == Page.Flight) Go(Page.FlightPause);
            if (page is Page.Fitting or Page.Manual) Back();
            if (gallery != null) Go(Page.Play);
            if (page != Page.Quit) Go(Page.Quit);
            return false;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (reviewing || hasFocus || profiles == null) return;
            PauseForFocusLoss();
        }

        private void PauseForFocusLoss()
        {
            if (page == Page.Controls && PendingBinding) CancelBinding();
            draggingOption = ActionId.None;
            if (table?.Fight?.CanStart == false) drillPaused = true;
            if (game == null) return;
            if (page == Page.Photo)
            {
                EndPhotos(true);
                profiles.Flush(Now);
            }
            else if (page == Page.Gallery)
            {
                InspectExhibit((int)(nearStamp ?? readingStamp));
                profiles.Flush(Now);
            }
            else if (page is Page.Play or Page.Flight)
            {
                if (building) BuildMode(false);
                Back();
            }
            else profiles.Flush(Now);
        }

        private void OnDestroy()
        {
            Application.wantsToQuit -= CanQuit;
            ReleaseCharts();
            album?.Dispose();
            ui?.Dispose();
            sounds?.Dispose();
            paint?.Dispose();
        }
    }
}
