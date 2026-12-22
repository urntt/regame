#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private int drawingFrames;
        private double maxDrawing;

        private void MeasureChart(long start, IslandChart target)
        {
            long expense = System.Diagnostics.Stopwatch.GetTimestamp()-start;
            maxDrawing = System.Math.Max(maxDrawing,1000.0*expense/System.Diagnostics.Stopwatch.Frequency);
            drawingFrames++;
            if (!target.Terrain) return;
            Debug.Log($"ReGame: prepared {level.Zone} in {drawingFrames} frames. Max slice {maxDrawing:0.00} ms");
            drawingFrames = 0;
            maxDrawing = 0;
        }

        private IEnumerator WaitForChart()
        {
            for (int i = 0; i < 250 && !chart.Terrain; i++) yield return null;
            CheckRoute(chart.Terrain,"finish drawing the local map");
        }

        private void TouchPaper(Vector2 uv, bool click)
        {
            var at = (AtlasBounds.position+uv*AtlasSize)*ui.Scale;
            Simulate(new PlayerInput { Pointer = new Vector2(at.x,Screen.height-at.y), Attack = click });
        }

        private void LocalMapKey()
        {
            Page before = page;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            Simulate(new PlayerInput { LocalMap = true });
            watch.Stop();
            if (before == Page.Play)
                Debug.Log($"ReGame: atlas {level.Zone} in {watch.Elapsed.TotalMilliseconds:0.00} ms");
            CheckRoute(page == (before == Page.Atlas ? Page.Play : Page.Atlas),"toggle map");
        }

        private IEnumerator AtlasReview()
        {
            hero.Third = false;
            hero.Warp(level.Entry);
            Ticks(35);
            Simulate(new PlayerInput { Build = true });
            Simulate(new PlayerInput { Track = true });
            CheckRoute(tracking.HasValue,"pin a building");
            int revision = game.Revision;
            LocalMapKey();
            CheckRoute(!building && tracking.HasValue,"open map while planning");
            yield return WaitForChart();
            yield return Snap("home");
            var saved = chart.Terrain;
            TouchPaper(new Vector2(.083f,.862f),true);
            Require(waypoint == null,"cannot pin empty sky");
            TouchPaper(chart.Grid.Project(V(6,0,-8)),true);
            CheckRoute(waypoint?.Kind == Landmark.Ground,"land mark");
            yield return Snap("pin");
            LocalMapKey();
            Ticks(3);
            Require(waypoint != null && tracking.HasValue,"keep underlying plan");
            Simulate(new PlayerInput { Track = true });
            Require(waypoint == null && tracking.HasValue && game.Revision == revision,"T restores building plan");
            LocalMapKey();
            Require(chart.Terrain == saved,"reuse terrain on reopen");
            yield return Click(new ActionKey(ActionId.MapLayer,(int)ChartLayer.Resources));
            int wood = chart.Rows.FindIndex(pair => pair.point.Site.Kind == Item.Wood);
            CheckRoute(wood >= 0,"find wood in map list");
            yield return Click(new ActionKey(ActionId.FollowMark,wood));
            CheckRoute(waypoint?.Site == level.Nearest(Item.Wood,hero.Head),"mark nearest timber");
            var node = waypoint.Site;
            yield return Snap("resources");
            LocalMapKey();
            Ticks(3);
            yield return Snap("tracked");
            VisitSite(node.Base.x,node.Base.z,node.Kind);
            Require(waypoint == null && tracking.HasValue,"depleted resource restores prior destination");
            LocalMapKey();
            Simulate(new PlayerInput { Slot = 2 });
            TouchPaper(chart.Grid.Project(node.Base),true);
            Require(waypoint == null,"do not follow depleted site");
            yield return Snap("cooldown");
            Simulate(new PlayerInput { Slot = 3 });
            yield return Snap("empty");
            LocalMapKey();
            Ticks(4);
            Simulate(new PlayerInput { Track = true });

            // A separate spatial fixture to exercise player-built facilities.
            Supply();
            game.Gather(Item.Berry);
            game.Gather(Item.Berry);
            FacePlot(-2,0);
            Assemble(Piece.Bench,-2,0,2);
            FacePlot(3,0);
            Assemble(Piece.Gardener,3,0,2);
            CheckRoute(level.Find(Piece.Gardener) != null,"create a helper before mapping the home");
            LocalMapKey();
            yield return Click(new ActionKey(ActionId.MapLayer,(int)ChartLayer.Homestead));
            TouchPaper(chart.Grid.Project(level.Find(Piece.Gardener).Position),true);
            Require(waypoint?.Facility?.Kind == Piece.Gardener,"pin a helper");
            var live = game.Lookup(waypoint.Facility.Id).Value;
            Require(PointDetail(waypoint).StartsWith($"Lv. {live.Rank} ",System.StringComparison.Ordinal),
                "show the installed helper rank");
            yield return Snap("home-built");
            yield return Click(ActionId.ClearMark);
            Require(waypoint == null,"clear a helper pin");
            TouchPaper(chart.Grid.Project(level.Find(Piece.Gardener).Position),true);
            Require(waypoint?.Facility?.Kind == Piece.Gardener,"select the helper again");
            LocalMapKey();
            Ticks(4);
            FacePlot(3,0);
            Ticks(43,new PlayerInput { HeldSalvage = true });
            yield return null;
            Ticks(3);
            Require(!game.Exists(Piece.Gardener) && waypoint == null,"discard marker on dismantle");
            LocalMapKey();
            yield return Click(ActionId.GlobalMap);
            Require(page == Page.Map,"go to travel chart");
            yield return Snap("chart");
            yield return Click(ActionId.Atlas);
            Simulate(new PlayerInput { Slot = 4 });
            yield return Click(ActionId.FollowMark);
            Require(waypoint?.Bell != null,"select bell");
            yield return Snap("bells");
            LocalMapKey();
            yield return Sail(Region.Harbor);
            Require(waypoint == null,"discard local marker after sailing");
            Ticks(3);
            LocalMapKey();
            yield return WaitForChart();
            TouchPaper(chart.Grid.Project(level.SchoolTarget),true);
            Require(waypoint?.Kind == Landmark.School,"mark glider on pier");
            yield return Snap("quay");
            Simulate(new PlayerInput { Map = true });
            yield return Click(new ActionKey(ActionId.Destination,(int)Region.Wilds));
            yield return Click(ActionId.Travel);
            Ticks(10);
            LocalMapKey();
            yield return WaitForChart();
            yield return Snap("wilds");
            TouchPaper(chart.Grid.Project(level.Ruins),true);
            Require(waypoint?.Kind == Landmark.Ruins,"locate the northern arch");
            yield return Click(new ActionKey(ActionId.MapLayer,(int)ChartLayer.Enemies));
            yield return Snap("threats");
            yield return Click(new ActionKey(ActionId.MapLayer,(int)ChartLayer.Resources));
            var ore = level.Sites.Find(s => s.Kind == Item.Iron && (s.Base.Flat()-V(-6,0,-30)).sqrMagnitude < .03f);
            TouchPaper(chart.Grid.Project(ore.Base),true);
            Require(waypoint?.Site == ore,"pick specific iron vein");
            Dispatch(ActionId.Language);
            yield return Snap("ore-en");
            Dispatch(ActionId.Language);
            LocalMapKey();
            Ticks(5);
            VisitSite(ore.Base.x,ore.Base.z,Item.Iron);
            Require(waypoint == null && game.Bag(Item.Iron) > 0,"reach and mine the selected site");
            game.Loot(Beast.Guard,out _,out _,out _);
            yield return Sail(Region.Vault);
            Ticks(4);
            LocalMapKey();
            yield return WaitForChart();
            yield return Snap("temple");
            LocalMapKey();
            Simulate(new PlayerInput { Cancel = true });
            yield return Click(ActionId.ReturnToTitle);
            yield return null;
            Require(charts.Count == 0 && waypoint == null && !saved,"drop cached charts with the closed slot");
        }
    }
}
#endif
