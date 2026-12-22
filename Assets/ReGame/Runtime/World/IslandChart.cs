using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    internal sealed class IslandChart
    {
        public readonly ChartGrid Grid;
        public Texture2D Terrain { get; private set; }
        private ReliefChart drawing;
        private readonly Island island;
        public float Progress => Terrain ? 1 : drawing?.Progress ?? 0;
        public readonly List<ChartLayer> Layers = new List<ChartLayer>();
        public readonly List<ChartPoint> Pins = new List<ChartPoint>();
        public readonly List<(ChartPoint point,int count)> Rows = new List<(ChartPoint,int)>();
        public ChartLayer Layer { get; private set; }
        private List<ChartPoint> all;
        private Vector3 player;

        public IslandChart(Level level)
        {
            Grid = new ChartGrid(level);
            island = level.Land;
        }

        public void Prepare(long until)
        {
            if (Terrain) return;
            drawing ??= new ReliefChart();
            Terrain = drawing.Draw(island,Grid,until);
            if (Terrain) drawing = null;
        }

        public void Open(Level level, Encounter encounter, Vector3 origin, ChartPoint pin)
        {
            player = origin;
            all = ChartPoint.Inspect(level,encounter);
            Layers.Clear();
            void Add(ChartLayer layer, bool visible)
            {
                if (visible) Layers.Add(layer);
            }
            Add(ChartLayer.Landmarks,true);
            Add(ChartLayer.Resources,level.Sites.Count > 0);
            Add(ChartLayer.Homestead,level.Zone == Region.Home);
            Add(ChartLayer.Bells,level.Bells.Count > 0);
            Add(ChartLayer.Enemies,encounter != null);
            Select(pin?.Layer ?? ChartLayer.Landmarks);
        }

        public void Select(ChartLayer layer)
        {
            if (!Layers.Contains(layer)) return;
            Layer = layer;
            Pins.Clear();
            Rows.Clear();
            foreach (var point in all)
            {
                if (point.Layer != layer) continue;
                Pins.Add(point);
                if (!point.Available) continue;
                int row = Rows.FindIndex(entry => entry.point.Group == point.Group);
                if (row < 0) Rows.Add((point,1));
                else
                {
                    var previous = Rows[row];
                    float near = (previous.point.Target-player).sqrMagnitude;
                    Rows[row] = ((point.Target-player).sqrMagnitude < near ? point : previous.point,previous.count+1);
                }
            }
            if (layer != ChartLayer.Landmarks) Rows.Sort((a,b) => a.point.Group.CompareTo(b.point.Group));
        }

        public ChartPoint Nearby(Vector2 fraction, float radius)
        {
            ChartPoint found = null;
            float closest = radius*radius;
            foreach (var point in Pins)
            {
                float delta = (Grid.Project(point.Target)-fraction).sqrMagnitude;
                if (delta >= closest) continue;
                closest = delta;
                found = point;
            }
            return found;
        }

        public void Close()
        {
            all = null;
            Pins.Clear();
            Rows.Clear();
        }

        public void Release()
        {
            Close();
            if (Terrain) Object.Destroy(Terrain);
            drawing = null;
        }
    }
}
