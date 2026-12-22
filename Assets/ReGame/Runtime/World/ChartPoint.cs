using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal enum ChartLayer { Landmarks, Resources, Homestead, Bells, Enemies }
    internal enum Landmark
    {
        Ground, Gate, Mill, Beacon, Market, Navigator, School, Quay, Clock, Camp, Mine, Ruins, Altar,
        Resource, Facility, Bell, Enemy
    }

    /// <summary>References to one active island only. No chart marker is written to a profile.</summary>
    internal sealed class ChartPoint
    {
        public readonly Landmark Kind;
        public readonly Site Site;
        public readonly Building Facility;
        public readonly ChimeStand Bell;
        public readonly Enemy Enemy;
        public readonly ClockKeeper Keeper;
        private readonly Vector3 anchor;
        public Vector3 Target => Enemy != null ? Enemy.Center : anchor;
        public ChartLayer Layer => Kind switch
        {
            Landmark.Resource => ChartLayer.Resources,
            Landmark.Facility => ChartLayer.Homestead,
            Landmark.Bell => ChartLayer.Bells,
            Landmark.Enemy => ChartLayer.Enemies,
            _ => ChartLayer.Landmarks
        };

        public bool Available => Kind switch
        {
            Landmark.Resource => Site.Available,
            Landmark.Facility => Facility.Root && Facility.Root.gameObject.activeInHierarchy,
            Landmark.Enemy => Enemy.Alive,
            _ => true
        };

        public ChartPoint(Landmark kind, Vector3 point) { Kind = kind; anchor = point; }
        public ChartPoint(Site site) : this(Landmark.Resource,site.Target) => Site = site;
        public ChartPoint(Building facility) : this(Landmark.Facility,facility.Position) => Facility = facility;
        public ChartPoint(ChimeStand bell) : this(Landmark.Bell,bell.Target) => Bell = bell;
        public ChartPoint(Enemy foe) : this(Landmark.Enemy,foe.Center) => Enemy = foe;
        public ChartPoint(ClockKeeper keeper) : this(keeper.Site switch
        {
            ClockSite.Tower => Landmark.Clock, ClockSite.Camp => Landmark.Camp, _ => Landmark.Mine
        },keeper.Target) => Keeper = keeper;

        public bool Matches(ChartPoint other) => other != null && Kind == other.Kind &&
            (Enemy != null ? Enemy == other.Enemy : Facility != null ? Facility.Id == other.Facility.Id : anchor == other.anchor);

        public int Group => Kind switch
        {
            Landmark.Resource => (int)Site.Kind,
            Landmark.Facility => (int)Facility.Kind,
            Landmark.Bell => (int)Bell.Id,
            Landmark.Enemy => (int)Enemy.Kind,
            _ => (int)Kind
        };

        public static List<ChartPoint> Inspect(Level level, Encounter encounter)
        {
            var points = new List<ChartPoint>(level.Sites.Count+16)
            {
                new ChartPoint(Landmark.Gate,level.Gate+Y(1.9f))
            };
            switch (level.Zone)
            {
                case Region.Home:
                    points.Add(new ChartPoint(Landmark.Mill,level.MillBase+Y(1.75f)));
                    points.Add(new ChartPoint(Landmark.Beacon,level.Beacon.Target));
                    break;
                case Region.Harbor:
                    points.Add(new ChartPoint(Landmark.Market,level.MerchantTarget));
                    points.Add(new ChartPoint(Landmark.Navigator,level.NavigatorTarget));
                    points.Add(new ChartPoint(Landmark.School,level.SchoolTarget));
                    points.Add(new ChartPoint(Landmark.Quay,level.Boarding.position+Y(1.22f)));
                    break;
                case Region.Wilds:
                    points.Add(new ChartPoint(Landmark.Ruins,level.Ruins+Y(1.47f)));
                    break;
                case Region.Vault:
                    points.Add(new ChartPoint(Landmark.Altar,Y(1)));
                    break;
            }
            foreach (var keeper in level.Keepers) points.Add(new ChartPoint(keeper));
            foreach (var site in level.Sites)
                if (site.Available || site.Deadline > 0) points.Add(new ChartPoint(site));
            foreach (var house in level.Houses)
                if (house.Interactive && house.Kind != Piece.Door) points.Add(new ChartPoint(house));
            foreach (var bell in level.Bells) points.Add(new ChartPoint(bell));
            if (encounter != null)
                foreach (var foe in encounter.Enemies)
                    if (foe.Alive) points.Add(new ChartPoint(foe));
            return points;
        }
    }
}
