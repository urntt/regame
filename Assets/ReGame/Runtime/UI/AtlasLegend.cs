using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string LayerName(ChartLayer layer) => layer switch
        {
            ChartLayer.Resources => T("采集","Gather"),
            ChartLayer.Homestead => T("工坊","Home"),
            ChartLayer.Bells => T("风铃","Chimes"),
            ChartLayer.Enemies => T("敌人","Enemies"),
            _ => T("地标","Places")
        };

        private string PointName(ChartPoint point) => point.Kind switch
        {
            Landmark.Gate => T("风门","Waygate"),
            Landmark.Mill => GalleryTitle,
            Landmark.Beacon => BeaconName,
            Landmark.Market => T("罗茜的杂货铺","Rosie’s shop"),
            Landmark.Navigator => T("领航员弥拉","Mira the navigator"),
            Landmark.School => Courier,
            Landmark.Quay => T("飞艇码头","Airship pier"),
            Landmark.Clock or Landmark.Camp or Landmark.Mine => ClockPlace(point.Keeper.Site),
            Landmark.Ruins => T("北方遗迹","Stonewatch ruins"),
            Landmark.Altar => T("神殿祭坛","Starfall altar"),
            Landmark.Resource => NameOf(point.Site.Kind),
            Landmark.Facility => NameOf(point.Facility.Kind),
            Landmark.Bell => BellName(point.Bell.Id),
            Landmark.Enemy => NameOf(point.Enemy.Kind),
            _ => T("自定路标","Custom marker")
        };

        private static Icon PointIcon(ChartPoint point) => point.Kind switch
        {
            Landmark.Gate => Icon.Map, Landmark.Mill => Icon.Mill, Landmark.Beacon => Icon.Lighthouse,
            Landmark.Market => Icon.Coin, Landmark.Navigator => Icon.Ray, Landmark.School => Icon.Wings,
            Landmark.Quay => Icon.Harbor, Landmark.Clock => Icon.Clock, Landmark.Camp => Icon.Wilds,
            Landmark.Mine => Icon.Pick, Landmark.Ruins => Icon.Eclipse, Landmark.Altar => Icon.Vault,
            Landmark.Resource => (Icon)point.Site.Kind,
            Landmark.Facility => PartIcon(point.Facility.Kind),
            Landmark.Bell => Icon.Chime,
            Landmark.Enemy => point.Enemy.Kind is Beast.Guard or Beast.Warden ? Icon.Eclipse : Icon.Sword,
            _ => Icon.Waypoint
        };

        private Color PinColor(ChartPoint point) => point.Kind switch
        {
            Landmark.Ground => Honey,
            Landmark.Bell => game.HasChime(point.Bell.Id) ? Sea : Plum,
            Landmark.Enemy => Sunset,
            Landmark.Resource => point.Available ? PaleGreen : Faint,
            Landmark.Facility => Honey,
            _ => Ice
        };

        private int Metres(ChartPoint point) => Mathf.CeilToInt((hero.Head-point.Target).magnitude);

        private string PointDetail(ChartPoint point)
        {
            if (point.Keeper != null) return KeeperProgress(point.Keeper.Site);
            if (point.Kind == Landmark.Bell)
                return game.HasChime(point.Bell.Id) ? T("已鸣响","Played") : T("未鸣响","Unplayed");
            if (point.Kind == Landmark.Resource && !point.Available)
            {
                int wait = Mathf.CeilToInt(point.Site.Deadline-worldClock);
                return wait > 0 ? T($"约 {wait} 秒后恢复",$"Regrows in ~{wait} s") : T("暂不可用","Unavailable");
            }
            if (point.Kind == Landmark.Facility && Rules.Helper(point.Facility.Kind) &&
                game.Lookup(point.Facility.Id) is Structure helper)
                return $"Lv. {helper.Rank}  ·  {helper.Stored} / {Rules.Capacity(helper.Rank)}";
            return null;
        }

        private void WaypointQuest()
        {
            float x = ui.W-355;
            float y = level.Zone == Region.Vault ? 119 : 27;
            int d = Metres(waypoint);
            ui.Fill(x-2,y-9,335,83,ShadeColor,9);
            ui.Fill(x-2,y+2,3,61,Honey,2);
            ui.IconAt(PointIcon(waypoint),x+26,y+17,29);
            ui.Left(x+49,y,180,33,PointName(waypoint),19,Honey,true);
            ui.Key(x+255,y+16,Hot(Bind.Track));
            ui.Right(x+274,y,46,32,T("清除","Clear"),14,Pearl);
            ui.Left(x+19,y+35,83,28,d > 3 ? $"{d} m" : T("已到达","Nearby"),16,Sea,true);
            ui.Right(x+106,y+35,210,28,PointDetail(waypoint) ?? T($"{Hot(Bind.Atlas)}  本岛地图",$"{Hot(Bind.Atlas)}   Island map"),16,Pearl);
            if (d > 3) Marker(waypoint.Target,Honey,PointIcon(waypoint));
        }
    }
}
