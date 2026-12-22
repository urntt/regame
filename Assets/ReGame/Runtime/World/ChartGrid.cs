using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal enum SurfaceKind { Sky, Island, Deck, Headland }

    /// <summary>North is positive world Z and points up on paper. All atlas coordinates are fractions from top left.</summary>
    internal sealed class ChartGrid
    {
        private readonly Island land;
        private readonly Bounds jetty, wharf;
        private readonly Vector3 delta, span;
        private readonly float spanSquared;
        private readonly Vector2 center;
        public readonly float Width;

        public ChartGrid(Level level)
        {
            land = level.Land;
            float outer = land.Radius*1.224f;
            float north = outer;
            if (land.Zone == Region.Home)
            {
                north = Mathf.Max(north,Island.BeaconPoint.z+BeaconArt.HeadlandRadius+4.74f);
                delta = Island.BridgeHead;
                span = LightStation.Span.Flat();
                spanSquared = span.sqrMagnitude;
            }
            if (land.Zone == Region.Harbor)
            {
                jetty = level.Jetty.bounds;
                wharf = level.Wharf.bounds;
            }
            center = new Vector2(0,(north-outer)*.5f);
            Width = north+outer;
        }

        public Vector2 Project(Vector3 world) =>
            new Vector2(.5f+(world.x-center.x)/Width,.5f-(world.z-center.y)/Width);

        public Vector3 Ground(Vector2 point) =>
            V(center.x+(point.x-.5f)*Width,0,center.y+(.5f-point.y)*Width);

        public bool Locate(Vector2 point, out Vector3 world)
        {
            world = Ground(point);
            var kind = Surface(world.x,world.z,out float elevation,out _);
            world.y = elevation;
            return kind != SurfaceKind.Sky;
        }

        private static bool OnDeck(Bounds deck, float x, float z)
        {
            return Mathf.Abs(x-deck.center.x) <= deck.extents.x && Mathf.Abs(z-deck.center.z) <= deck.extents.z;
        }

        public SurfaceKind Surface(float x, float z, out float elevation, out float edge)
        {
            edge = land.Rim(Mathf.Atan2(x,z))-Mathf.Sqrt(x*x+z*z);
            elevation = 0;
            if (land.Zone == Region.Home)
            {
                var offset = V(x,0,z)-delta;
                float along = Vector3.Dot(offset,span)/spanSquared;
                if (along >= 0 && along <= 1 && (offset-span*along).sqrMagnitude <=
                    BeaconArt.DeckWidth*BeaconArt.DeckWidth*.25f)
                {
                    elevation = along*LightStation.Span.y;
                    return SurfaceKind.Deck;
                }
                float rim = BeaconArt.HeadlandRadius-(V(x,0,z)-Island.BeaconPoint.Flat()).magnitude;
                edge = Mathf.Max(rim,edge);
                if (rim >= 0)
                {
                    elevation = Island.BeaconPoint.y;
                    return SurfaceKind.Headland;
                }
            }
            if (land.Zone == Region.Harbor && (OnDeck(jetty,x,z) || OnDeck(wharf,x,z)))
            {
                elevation = jetty.max.y;
                return SurfaceKind.Deck;
            }
            if (edge < 0) return SurfaceKind.Sky;
            elevation = land.Height(x,z);
            return SurfaceKind.Island;
        }
    }
}
