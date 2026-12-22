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
        private void GalleryFixture()
        {
            // Use an independent generated slot. The first tour always starts without a single stamp.
            var a = new Adventure(Now);
            a.Visit(Region.Wilds);
            a.Visit(Region.Harbor);
            foreach (var bell in WindChimes.All) a.Ring(bell,WindChimes.Island(bell));
            a.WelcomeRay();
            for (int i = 0; i < PrismBoard.Count; i++)
            {
                var site = (ClockSite)i;
                var board = PrismBoard.For(site);
                for (int j = 0; j < board.Mirrors && !a.Repaired(site); j++)
                    a.RotateMirror(site,board.Region,board.Trace(a.Turns(site)).Hint);
            }
            a.SetLanterns(Region.Harbor,true);
            a.Loot(Beast.Guard,out _,out _,out _);
            for (int i = 0; i < 3; i++)
                a.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(i == 2,7600));
            var p = a.Snapshot(Now);
            p.Goals = (1 << (int)Goal.Beyond)-1;
            p.HighestCoat = p.HighestBlade = Rules.MaxTier;
            p.Beacon = BeaconStage.Lit;
            p.Deliveries = Lighthouse.RequiredDeliveries(Finish.Twilight);
            for (int i = 0; i < p.Xp.Length; i++) p.Xp[i] = Rules.SkillXp(Passport.SkillTarget);
            for (int i = 0; i < p.Flights.Length; i++)
            {
                var course = FlightCourse.For((SkyRoute)i);
                int best = Mathf.CeilToInt(course.Distance/FlightCourse.BoostSpeed*100)+1;
                p.Flights[i] = new FlightRecord { Best = best, MostHits = course.Length, Medal = course.Award(course.Length,best) };
            }
            CheckRoute(p.IsValid() && new Adventure(p).Stamps == Passport.All.Count,"complete gallery fixture");
            var storage = new IslandStore(Path.Combine(reviewIslands,"Island-2"),x => JsonUtility.ToJson(x),JsonUtility.FromJson<Profile>);
            CheckRoute(storage.Load(out _) == LoadState.Empty,"fresh independent slot");
            storage.Save(p);
            profiles.Refresh();
        }

        private IEnumerator GalleryPhoto(string label)
        {
            Simulate(new PlayerInput { Photo = true });
            for (int i = 0; i < 60 && takingPhoto; i++) yield return null;
            CheckRoute(!takingPhoto && gallery != null,"shutter in gallery");
            album.Scan();
            CheckRoute(album.Image && album.Region == Region.Home,"photo in mill");
            File.Copy(Path.Combine(PhotoDirectory,album.FileName),Path.Combine(reviewFolder,label+".png"),true);
            album.Dispose();
            alertTime = 0;
        }

        private IEnumerator GalleryReview()
        {
            Ticks(52);
            hero.Third = false;
            hero.Warp(level.Entry);
            Ticks(26);
            Simulate(new PlayerInput { Inspect = true });
            Simulate(new PlayerInput { Slot = 6 });
            CheckRoute(journalTab == 5 && game.Stamps == 0,"open empty passport");
            yield return Snap("empty");
            yield return Click(new ActionKey(ActionId.SelectStamp,(int)Stamp.Skills));
            yield return Click(ActionId.StampGuide);
            Require(journalTab == 2,"link to skill panel");
            yield return Click(new ActionKey(ActionId.Tab,5));
            yield return Click(new ActionKey(ActionId.SelectStamp,(int)Stamp.Courier));
            yield return Click(ActionId.StampGuide);
            Require(page == Page.Map && destination == Region.Harbor,"ask to sail to school");
            Back();
            Require(stampZone == null && level.Zone == Region.Home,"cancel visit");
            Ticks(3);
            OpenJournal(5);
            yield return Click(new ActionKey(ActionId.SelectStamp,(int)Stamp.Festival));
            yield return Click(ActionId.StampGuide);
            yield return Click(ActionId.Travel);
            CheckRoute(waypoint?.Kind == Landmark.Clock,"arrive with clock mark");
            Ticks(40);
            OpenJournal(5);
            yield return Click(ActionId.FindMill);
            yield return Click(ActionId.Travel);
            Ticks(45);
            CheckRoute(waypoint?.Kind == Landmark.Mill && waypoint.Target == level.MillDoor,"mark entrance on return");
            Walk(V(0,0,10));
            Walk(V(7,0,11));
            Walk(level.MillDoor,2.27f);
            yield return Snap("entrance");
            CheckRoute(atMill && chime == null,"aim at mill door without selecting bell");
            Simulate(new PlayerInput { ChangeView = true });
            Ticks(26);
            CheckRoute(atMill,"third person focus");
            float yaw = hero.Yaw, pitch = hero.Pitch;
            // The entry interaction is resolved after this last outdoor movement tick.
            float before = worldClock+1f/60;
            var origin = hero.Position;
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Gallery && gallery.Count == 0 && !level.Root.gameObject.activeSelf,"enter empty gallery");
            Ticks(43);
            yield return Snap("arrival");
            Walk(gallery.Target(Stamp.Journey),2.38f);
            Require(nearStamp == Stamp.Journey,"select unearned stamp");
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Exhibit,"open empty plinth");
            yield return Snap("locked");
            var feet = hero.Position;
            yield return Click(new ActionKey(ActionId.BrowseExhibit,(int)Stamp.Chimes));
            Ticks(42,new PlayerInput { Move = Vector2.right, Held = true });
            Require(gallery.Selection == Stamp.Chimes && feet == hero.Position,"inspection prevents walking");
            Simulate(new PlayerInput { Action = true });
            PauseForFocusLoss();
            Require(page == Page.Exhibit,"free cursor on focus loss");
            Back();
            Walk(MillGallery.Exit,2.32f);
            CheckRoute(nearExit,"exit door");
            Simulate(new PlayerInput { Action = true });
            Require(page == Page.Play && gallery == null && level.Root.gameObject.activeSelf,"restore outdoor scene");
            Require(hero.Third && hero.Yaw == yaw && hero.Pitch == pitch,"restore outdoor camera");
            Require(hero.Position == origin,$"restore location {hero.Position} expected {origin}");
            Require(before == worldClock,$"restore daylight {worldClock} expected {before}");

            Back();
            yield return Click(ActionId.ReturnToTitle);
            GalleryFixture();
            Enter(1);
            Ticks(40);
            OpenJournal(3);
            yield return Snap("beyond");
            yield return Click(new ActionKey(ActionId.Tab,5));
            Require(game.Stamps == Passport.All.Count,"derive every stamp from existing records");
            yield return Snap("passport");
            Dispatch(ActionId.Language);
            yield return Click(new ActionKey(ActionId.SelectStamp,(int)Stamp.Beacon));
            yield return Snap("passport-en");
            yield return Click(ActionId.FindMill);
            Require(page == Page.Play && waypoint?.Kind == Landmark.Mill,"local mark");
            Approach(level.MillDoor,2.41f,32);
            int revision = game.Revision;
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Gallery && gallery.Count == Passport.All.Count,"filled gallery");
            Ticks(30);
            yield return Snap("library");
            Simulate(new PlayerInput { ChangeView = true });
            Ticks(30);
            yield return GalleryPhoto("tour");
            Simulate(new PlayerInput { ChangeView = true });
            hero.Pitch = -18;
            Ticks(5);
            yield return GalleryPhoto("orrery");
            Walk(V(0,0,-3.5f));
            LookAt(Y(4.1f)+V(0,0,6.4f));
            yield return GalleryPhoto("floor");
            foreach (var stamp in Passport.All)
            {
                Walk(gallery.Target(stamp),2.32f);
                CheckRoute(nearStamp == stamp,"find "+stamp);
                if (stamp == Stamp.Hearth) yield return Snap("prompt");
                Simulate(new PlayerInput { Action = true });
                CheckRoute(page == Page.Exhibit && gallery.Selection == stamp,"inspect "+stamp);
                if (stamp == Stamp.Skills) Dispatch(ActionId.Language);
                yield return Snap("piece-"+stamp);
                if (stamp == Stamp.Chimes)
                {
                    Simulate(new PlayerInput { Hide = true });
                    Ticks(5,new PlayerInput { Move = Vector2.left });
                    yield return GalleryPhoto("pip");
                    Simulate(new PlayerInput { Hide = true });
                }
                if (stamp == Stamp.Eclipse)
                {
                    Simulate(new PlayerInput { Nav = 1 });
                    Require(gallery.Selection == Stamp.Hearth,"wrap around");
                    Simulate(new PlayerInput { Scroll = 1 });
                    Require(gallery.Selection == stamp,"reverse wrap");
                }
                Back();
                Ticks(3);
            }
            var old = gallery.Root;
            Back();
            yield return null;
            Require(!old && page == Page.Play && gallery == null && !hero.Third && game.Revision == revision,
                "release room, no new rewards");
            Ticks(27);
            Simulate(new PlayerInput { Action = true });
            Require(page == Page.Gallery,"reenter from same location");
            Ticks(50);
            Simulate(new PlayerInput { Cancel = true });
            Require(page == Page.Play && !profiles.Failed,"leave via Escape");
        }
    }
}
#endif
