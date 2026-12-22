using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private readonly Dictionary<Region,IslandChart> charts = new Dictionary<Region,IslandChart>();
        private IslandChart chart;
        private ChartPoint waypoint;

        private void ReleaseCharts()
        {
            foreach (var entry in charts.Values) entry.Release();
            charts.Clear();
            waypoint = null;
            chart = null;
        }

        private IslandChart CurrentChart()
        {
            if (!charts.TryGetValue(level.Zone,out var result))
            {
                result = new IslandChart(level);
                charts.Add(level.Zone,result);
            }
            return result;
        }

        private void PrepareChart()
        {
            if (level.Forge != null) return;
            if (game == null || page != Page.Atlas &&
                (page != Page.Play || building || encounter?.Fighting == true)) return;
            var target = CurrentChart();
            if (target.Terrain) return;
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            double budget = page == Page.Atlas ? .0037 : .00087;
            target.Prepare(start+(long)(budget*System.Diagnostics.Stopwatch.Frequency));
#if REGAME_QA
            if (reviewing && reviewScene == "atlas") MeasureChart(start,target);
#endif
        }

        private void OpenAtlas()
        {
            if (level.Forge != null) { OpenTideChart(forgeDoor); return; }
            chart = CurrentChart();
            Go(Page.Atlas);
        }

        private void AtlasInput(PlayerInput input)
        {
            if (input.Cancel || input.Skill || input.LocalMap) { Back(); return; }
            if (input.Map) { OpenMap(); return; }
            if (input.Track) { SetMark(null); return; }
            if (input.Slot > 0 && input.Slot <= chart.Layers.Count)
            {
                chart.Select(chart.Layers[input.Slot-1]);
                ui.ResetInput();
                sounds.Sound(Cue.Toggle,.61f);
                return;
            }
            var action = ui.Read(input);
            if (input.Attack && AtlasBounds.Contains(ui.Pointer))
            {
                if (!chart.Terrain) return;
                Vector2 point = AtlasFraction;
                var mark = chart.Nearby(point,PinRadius/AtlasSize);
                if (mark != null)
                {
                    if (mark.Available) SetMark(mark);
                    else Notify(T("此处暂时无法采集","Depleted. Try a different site."),Sunset,1.5f);
                }
                else if (chart.Grid.Locate(point,out Vector3 ground))
                    SetMark(new ChartPoint(Landmark.Ground,ground+Y(.72f)));
                else Notify(T("请选择岛上的位置","Choose a point on the island."),Sunset,1.5f);
                return;
            }
            if (action.Id == ActionId.MapLayer) ui.ResetInput();
            Dispatch(action);
        }

        private void SetMark(ChartPoint mark)
        {
            if (waypoint == null && mark == null) return;
            if (mark != null && !mark.Available) return;
            waypoint = mark;
            alertTime = 0;
            sounds.Sound(Cue.Toggle,.82f);
        }

        private void RefreshWaypoint()
        {
            if (waypoint == null || waypoint.Available) return;
            waypoint = null;
        }
    }
}
