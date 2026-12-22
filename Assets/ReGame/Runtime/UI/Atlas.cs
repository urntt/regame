using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private const float AtlasSize = 584;
        private const float AtlasWidth = 1132;
        private const float AtlasHeight = 734;
        private Rect AtlasBounds => new Rect(ui.X-AtlasWidth/2+33,ui.Y-AtlasHeight/2+115,AtlasSize,AtlasSize);
        private Vector2 AtlasFraction => (ui.Pointer-AtlasBounds.position)/AtlasSize;
        private float PinRadius => chart.Layer switch
        {
            ChartLayer.Resources => 10.6f,
            ChartLayer.Homestead => 12,
            _ => 18
        };

        private void Atlas()
        {
            Dim();
            float x = ui.X-AtlasWidth/2, y = ui.Y-AtlasHeight/2;
            ui.Sheet(x,y,AtlasWidth,AtlasHeight);
            Heading(x,y,AtlasWidth,T("本岛地图    ·    ","Island map    /    ")+NameOf(level.Zone),
                T($"点击地图或列表设置临时路标。按 {Hot(Bind.Track)} 清除，按 {Hot(Bind.Atlas)} 收起。",
                    $"Click the map or a row to pin a waypoint. {Hot(Bind.Track)} clears it. {Hot(Bind.Atlas)} closes the map."),Icon.Compass);
            Rect bounds = AtlasBounds;
            if (chart.Terrain)
            {
                ui.Image(bounds.x,bounds.y,bounds.width,bounds.height,chart.Terrain,Color.white,9);
                DrawChartBase(bounds);
                DrawChartPins(bounds);
            }
            else
            {
                ui.Fill(bounds.x,bounds.y,bounds.width,bounds.height,Glass,9);
                ui.IconAt(Emblem(level.Zone),bounds.center.x,bounds.center.y-41,91);
                ui.Bar(bounds.center.x-131,bounds.center.y+29,262,6,chart.Progress,Sea);
                ui.Mid(bounds.x,bounds.center.y+56,bounds.width,33,T("正在绘制地图","Drawing island map"),17,Pearl);
            }
            ui.Border(bounds.x,bounds.y,AtlasSize,AtlasSize,Edge,1,9);
            AtlasSide(x+643,bounds.y);
            ui.Button(x+AtlasWidth-301,y+25,210,41,T($"群岛航图    ·    {Hot(Bind.Map)}",$"Sky chart    /    {Hot(Bind.Map)}"),ActionId.GlobalMap,false,Icon.Map);
            CloseButton(x+AtlasWidth-69,y+26);
        }

        private void AtlasSide(float x, float y)
        {
            const float w = 455;
            float span = (w+7)/chart.Layers.Count;
            for (int i = 0; i < chart.Layers.Count; i++)
            {
                var layer = chart.Layers[i];
                ui.Button(x+i*span,y,span-7,43,$"{i+1}    {LayerName(layer)}",new ActionKey(ActionId.MapLayer,(int)layer),
                    chart.Layer == layer);
            }
            string note = chart.Layer switch
            {
                ChartLayer.Resources => T("优先标记最近的可采点。灰色表示正在恢复。",
                    "Rows pin the nearest available site. Grey sites are regrowing."),
                ChartLayer.Homestead => T("选择设施查看位置。助手的数字表示产出与容量。",
                    "Locate a facility. Helpers show stored items and capacity."),
                ChartLayer.Bells => T($"查看每座风铃的位置。按 {Hot(Bind.Chimes)} 阅读归航曲线索。",
                    $"Locate each chime. Press {Hot(Bind.Chimes)} while exploring for clues."),
                ChartLayer.Enemies => T("显示存活的敌人。交战时隐藏路标，留意攻击预警。",
                    "Live enemies. Watch for danger as pins hide in combat."),
                _ => T("北方朝上，白色箭头是你的位置和朝向。",
                    "North is up. The white arrow shows your position and heading.")
            };
            ui.Left(x+4,y+52,w-8,33,note,15,Muted);
            int count = chart.Rows.Count;
            if (count == 0)
            {
                ui.IconAt(chart.Layer == ChartLayer.Homestead ? Icon.Bench : Icon.Compass,x+w/2,y+184,72,Muted);
                string text = chart.Layer switch
                {
                    ChartLayer.Enemies => T("附近没有敌人","No enemies nearby"),
                    ChartLayer.Homestead => T($"按 {Hot(Bind.Build)} 建造第一件工坊设施",$"Press {Hot(Bind.Build)} to build your first facility"),
                    _ => T("资源正在恢复","Sites are regrowing")
                };
                ui.Mid(x+10,y+234,w-20,39,text,18,Pearl);
            }
            float row = Mathf.Min(54,334f/Mathf.Max(1,count));
            for (int i = 0; i < count; i++)
            {
                var (point,amount) = chart.Rows[i];
                float top = y+96+row*i;
                float h = row-6;
                bool pinned = point.Matches(waypoint);
                bool hot = ui.Area(x,top,w,h,new ActionKey(ActionId.FollowMark,i));
                ui.Fill(x,top,w,h,pinned ? Active : hot ? Hover : Glass,7);
                ui.Border(x,top,w,h,pinned || hot ? Honey : Divider,1,7);
                ui.IconAt(PointIcon(point),x+29,top+h*.5f,29);
                ui.Left(x+55,top,172,h,PointName(point),17,pinned ? Honey : Ivory,true);
                string details = PointDetail(point);
                if (amount > 1 && details == null)
                    details = T($"{amount} 处",$"{amount} sites");
                ui.Right(x+221,top,110,h,details,15,PinColor(point),true);
                ui.Right(x+335,top,75,h,$"{Metres(point)} m",16,Pearl,true);
                ui.IconAt(Icon.Waypoint,x+w-23,top+h*.5f,21,pinned ? Honey : Faint);
            }
            if (chart.Layer == ChartLayer.Landmarks && count <= 4)
                IslandNote(x,y+322,w);
            ui.Fill(x,y+438,w,1,Divider);
            ui.IconAt(Icon.Waypoint,x+19,y+475,30,Honey);
            ui.Left(x+44,y+453,w-191,44,waypoint != null ? PointName(waypoint)+$"   ·   {Metres(waypoint)} m" :
                T("尚未设置临时路标","No local waypoint"),18,waypoint != null ? Honey : Muted,true);
            ui.Button(x+w-127,y+454,127,40,T($"清除    ·    {Hot(Bind.Track)}",$"Clear    /    {Hot(Bind.Track)}"),ActionId.ClearMark,
                enabled:waypoint != null);
            ui.Left(x+7,y+498,w-15,31,T("离岛时路标自动清除。原有追踪会保留。",
                "Leaving clears this marker. Previous tracking is kept."),15,Muted);
            ui.Button(x,y+539,w,45,T($"继续探索    ·    {Hot(Bind.Atlas)}",$"Keep exploring    /    {Hot(Bind.Atlas)}"),ActionId.Back,true);
        }

        private void IslandNote(float x, float y, float w)
        {
            (Icon icon, string note) = level.Zone switch
            {
                Region.Home when game.Beacon == BeaconStage.Lit =>
                    (Icon.Lighthouse,T($"靠近灯塔旁的航运簿按 {Hot(Bind.Use)}。选择「远眺灯塔」，就能把海岛全景放进相册。",
                        $"Press {Hot(Bind.Use)} at the logbook by the lighthouse. Choose the overlook to save a panorama.")),
                Region.Home =>
                    (Icon.Lighthouse,T("西北吊桥通向旧灯塔。击败星冕守望者后，在那里翻开航运簿开始修复。",
                        "Cross the northwest bridge to the lighthouse. Read the logbook after defeating the Warden.")),
                Region.Wilds =>
                    (Icon.Pick,T("沿铁轨向东寻找矿脉。想挑战北方的遗迹守卫，先回家锻造一套赤铁装备。",
                        "Follow the tracks east to the mines. Forge iron gear before facing Stonewatch in the north.")),
                _ when encounter.Won =>
                    (Icon.Heart,T($"按 {Hot(Bind.Map)} 回到风栖岛。星核可以投入家园，也可以用来锻造装备。",
                        $"Press {Hot(Bind.Map)} to sail home. Spend your star hearts on your island or forge new gear.")),
                _ when level.Eclipse =>
                    (Icon.Eclipse,T("日冕亮起时靠近守望者。裂光蓄力时，在金色扇形之间寻找空隙。",
                        "Move close to the Warden to escape the corona. Slip between the rays of the sunburst.")),
                _ => (Icon.Vault,T("向中央祭坛前进，击退两波敌人。守望者出招时，闪避后立即挥剑反击。",
                        "Approach the altar and clear two waves. Dodge through the Warden’s attack, then strike."))
            };
            ui.Fill(x,y,w,98,Glass,8);
            ui.IconAt(icon,x+47,y+49,60);
            ui.Text(x+92,y+6,w-110,86,note,16,Pearl,wrap:true);
        }
    }
}
