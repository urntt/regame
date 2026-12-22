using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private Region destination;
        private bool chartEclipse;

        private static string VaultTime(int time) => time <= 0 ? "—" : $"{time/6000:00}:{time/100%60:00}.{time%100:00}";

        private void OpenMap()
        {
            chartEclipse = false;
            destination = guidingSong ? SongRegion : ActivePlan is SupplyPlan plan ? SupplyRegion(plan) : Suggested(game.CurrentGoal);
            if (destination == level.Zone) destination = level.Zone == Region.Home ? Region.Harbor : Region.Home;
            Go(Page.Map);
        }

        private bool CanTravel(Region zone) => zone != level.Zone && !Locked(zone);

        private bool Locked(Region zone) => zone == Region.Vault && !game.VaultOpen ||
            zone == Region.Tideforge && !game.VaultCleared;

        private void Fly()
        {
            if (!CanTravel(destination)) return;
            Travel(destination,destination == Region.Vault && chartEclipse);
            if (stampZone == destination) PlaceStampMarker(stampLandmark);
            Go(Page.Play);
        }

        private string Description(Region region) => region switch
        {
            Region.Home => T("风车下的私人小岛。采集木石、建造工坊，为下一段旅程做好准备。",
                "Your private island under the windmill. Gather supplies, build your workshop and prepare for the next trip."),
            Region.Harbor => T("商船停靠的港湾。到广场旁的摊位，用多余的战利品换取金币或材料。",
                "A port of call in the evening sky. Trade surplus loot for coins and supplies at the market."),
            Region.Wilds => T("橙红的矿脉散落在林间。往北走，深入晶簇与遗迹，寻找守卫神殿的巨像。",
                "Look for orange ore in the forest. Follow the trail north through crystal clusters to the stone guardian."),
            _ => T("星光照彻古老的祭坛。战胜守望者，可以获得星核与饰品。建议携带赤铁装备和药剂。",
                "An altar in the starlight. Defeat the Warden for a star heart and a relic. Bring iron gear and tonics.")
        };

        private static Icon Emblem(Region zone) => zone == Region.Tideforge ? Icon.Leviathan : (Icon)((int)Icon.Home+(int)zone);

        private void Map()
        {
            Dim();
            const float w = 1030, h = 639;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("群岛航图","Sky chart"),T($"数字键 1–5 选择目的地    ·    {Hot(Bind.Map)} 收起",$"1–5   Choose a destination     /     {Hot(Bind.Map)}   Close"),Icon.Map);
            float chartX = x+27, chartY = y+111;
            ui.Fill(chartX,chartY,590,495,C(0x0d3446),9);
            ui.FromTop(chartX+2,chartY+2,586,490,C(0x205563,155));
            ui.Border(chartX,chartY,590,495,Divider,1,9);
            for (int i = 0; i < 28; i++)
            {
                float px = chartX+22+(i*183.5f)%550, py = chartY+20+(i*113.1f)%441;
                ui.IconAt(Icon.Star,px,py,5+i%3*4,Fade(Ivory,.19f+.1f*Mathf.Sin(worldTime+i)));
            }
            ui.IconAt(Icon.Compass,chartX+56,chartY+58,64,Fade(Pale,.58f));
            Vector2 At(int index) => new Vector2(chartX,chartY) + (index switch
            {
                0 => new Vector2(88,321), 1 => new Vector2(161,120),
                2 => new Vector2(302,289), 3 => new Vector2(372,87), _ => new Vector2(500,296)
            });
            void Route(int a, int b)
            {
                var start = At(a);
                var end = At(b);
                bool current = (int)destination == a || (int)destination == b;
                for (int i = 0; i <= 19; i++)
                {
                    float t = i/20f;
                    Vector2 p = Vector2.Lerp(start,end,t);
                    Vector2 q = Vector2.Lerp(start,end,t+.026f);
                    ui.Line(p.x,p.y,q.x,q.y,current ? Edge : Divider,2);
                }
            }
            Route(0,1); Route(1,2); Route(0,2); Route(1,3); Route(2,3); Route(3,4);
            for (int i = 0; i < 5; i++)
            {
                var place = (Region)i;
                Vector2 p = At(i);
                bool locked = Locked(place);
                bool hot = ui.Area(p.x-78,p.y-60,156,155,new ActionKey(ActionId.Destination,i));
                bool chosen = place == destination;
                float radius = chosen ? 56 : 47;
                Color tint = chosen ? Honey : hot ? Ivory : locked ? Faint : Sea;
                ui.Fill(p.x-radius,p.y-radius,radius*2,radius*2,hot ? Active : Navy,radius);
                ui.Border(p.x-radius,p.y-radius,radius*2,radius*2,tint,chosen ? 3 : 1,radius);
                ui.IconAt(Emblem(place),p.x,p.y,chosen ? 68 : 56,locked ? Faint : Color.white);
                ui.Key(p.x-42,p.y-34,(i+1).ToString(),25,25,chosen);
                if (locked) ui.IconAt(Icon.Lock,p.x+37,p.y-37,24,Muted);
                ui.Mid(p.x-83,p.y+59,166,33,NameOf(place),17,tint,true,true);
                if (level.Zone == place) ui.Mid(p.x-81,p.y+90,162,24,T("当前位置","You are here"),15,Sea);
            }
            float col = x+648;
            bool here = destination == level.Zone;
            bool canGo = CanTravel(destination);
            ui.Left(col,y+126,316,36,T("目的地","Destination"),16,Sea);
            ui.Left(col,y+167,317,50,NameOf(destination),30,Ivory,true);
            ui.Fill(col,y+239,339,1,Divider);
            bool difficulty = destination == Region.Vault && game.EclipseOpen && !here;
            if (!difficulty && destination != Region.Tideforge) ui.Para(col,y+264,330,158,Description(destination),19,Pearl);
            if (destination == Region.Tideforge) TideDestination(col,y);
            else if (difficulty) VaultOptions(col,y);
            else if (here) ui.Left(col,y+425,337,46,T("你已在这里","You are here"),17,Pale);
            else if (!canGo) ui.Para(col,y+413,334,70,T("先在鸣晶林地击败遗迹守卫。","Defeat Stonewatch in the Wilds to open this route."),17,Sunset);
            else ui.Left(col,y+425,337,46,game.Visited(destination) ? T("曾经到访","Visited") : T("尚未探索","Unexplored"),17,Sea);
            ui.Button(col,y+491,338,53,canGo ? T("启航","Set sail") : here ? T("已抵达","Current island") :
                T("尚未开启","Locked"),ActionId.Travel,true,Icon.None,canGo);
            ui.Mid(col,y+557,338,38,game.Tide?.Active == true ?
                T("离开将结束本次挑战","Leaving ends this run.") :
                T("出发前自动保存岛屿进度","Your island saves when you travel."),15,game.Tide?.Active == true ? Sunset : Muted);
            ui.Button(x+w-297,y+27,207,39,T($"本岛地图    ·    {Hot(Bind.Atlas)}",$"Island map    /    {Hot(Bind.Atlas)}"),ActionId.Atlas,false,Icon.Compass);
            CloseButton(x+w-69,y+26);
        }

        private void VaultOptions(float col, float y)
        {
            ui.Button(col,y+258,160,45,T("普通","Normal"),new ActionKey(ActionId.Difficulty,0),!chartEclipse);
            ui.Button(col+170,y+258,168,45,T("星蚀试炼","Eclipse"),new ActionKey(ActionId.Difficulty,1),chartEclipse,Icon.Eclipse);
            string info = chartEclipse
                ? T("精英守卫，日冕与裂光。每次胜利获得两枚星核，首次获蚀日指环。建议携带鸣风刃与风痕铠。","Face Stonewatch and solar attacks. Two hearts per clear, plus a ring on your first. Bring Windcutter and the Gale mantle.")
                : T("打退两波守卫，再挑战星冕守望者。每次获得一枚星核，前三次通关还可获得饰品。","Clear two waves and defeat the Warden for a star heart. Earn a relic on each of your first three clears.");
            ui.Para(col,y+320,338,103,info,17,Pearl);
            ui.Left(col,y+429,143,40,T("通关   ","Clears   ")+game.Clears(chartEclipse),17,Sea,true);
            ui.Right(col+138,y+429,199,40,T("最快   ","Best   ")+VaultTime(game.BestTime(chartEclipse)),17,Honey,true);
        }

        private void Manual()
        {
            const float w = 1036, h = 682;
            float x = ui.X-w/2, y = ui.Y-h/2;
            Dim();
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("旅行手册","Field guide"),T($"按 {Hot(Bind.Journey)} 看目标提示，按 6 翻到旅行印章册。",$"Press {Hot(Bind.Journey)} for journey tips, then 6 for your passport."),Icon.Book);
            int index = 0;
            void Tip(string key, string title)
            {
                float px = x+33+index/9*497, py = y+113+index%9*49;
                ui.Fill(px,py,472,43,Glass,5);
                ui.Key(px+56,py+21,key,89,29);
                ui.Left(px+119,py,345,43,title,17,Pearl,true);
                index++;
            }
            Tip(MoveKeys,T("移动   ·   按住 Shift 冲刺","Move   ·   Hold Shift to run"));
            Tip(T("鼠标","Mouse"),T("转动视角，瞄准白色准星","Look and aim with the crosshair"));
            Tip("Space",T("跳跃","Jump"));
            Tip($"{Hot(Bind.View)}   /   F5",T("切换第一、第三人称","Switch first / third person"));
            Tip(T("左键","LMB"),T("按住攻击或采集，自动切换工具","Hold to attack or auto-gather"));
            Tip(T($"右键 / {Hot(Bind.Technique)}",$"RMB / {Hot(Bind.Technique)}"),T("释放武技   ·   解锁后切换龙息","Cast   ·   Switch arts after Tideforge"));
            Tip($"{Hot(Bind.Dodge)} / Ctrl",T("闪避来袭，成功后可用左键反击","Dodge a hit and riposte with LMB"));
            Tip(Hot(Bind.Food),T("吃红莓或喝药剂","Use a berry or tonic"));
            Tip(Hot(Bind.Use),T("交互   ·   按住采集","Interact   ·   Hold to gather"));
            Tip(T("1–3 / 滚轮","1–3 / Scroll"),T("切换佩剑、斧头与矿镐","Select sword, axe or pick"));
            Tip($"Tab / {Hot(Bind.Inventory)}",T("背包、装备、技能与收集","Inventory, gear and skills"));
            Tip($"{Hot(Bind.Journey)}    /    {Hot(Bind.Chimes)}",T("查看旅程目标   ·   风铃线索","Journey tips   ·   Wind chime clues"));
            Tip($"{Hot(Bind.Map)} / {Hot(Bind.Atlas)} / {Hot(Bind.Style)}",T("航图传送   ·   本岛地图   ·   港口起飞","Travel   ·   Island map   ·   Fly at port"));
            Tip($"{Hot(Bind.Build)}   /   {Hot(Bind.Tools)}",T("风栖岛建造   ·   切换家居栏","Build on Windrest   ·   Change toolbar"));
            Tip($"1–9 / {Hot(Bind.Rotate)}",T("选择构件   ·   旋转构件","Select part   ·   Rotate"));
            Tip(T($"左键 / {Hot(Bind.Remove)}",$"LMB / {Hot(Bind.Remove)}"),T($"放置   ·   长按 {Hot(Bind.Remove)} 拆除并回收",$"Place   ·   Hold {Hot(Bind.Remove)} to dismantle"));
            Tip("Esc",T("关闭界面、取消建造或暂停","Close, cancel building or pause"));
            Tip(Hot(Bind.Track),T("在建造、制作或升级时追踪材料","Track building, crafting or upgrade costs"));
            ui.Fill(x+33,y+566,w-66,1,Divider);
            ui.Para(x+43,y+592,w-86,70,T($"建造时按 {Hot(Bind.Assist)} 打开小屋图纸，{Hot(Bind.Style)} 选配色，{Hot(Bind.Use)} 给构件上色。F2 拍照，取景时按 {Hot(Bind.Album)} 查看相册。坠落或战败保留物品与成长。游戏定期保存，也会在暂停、旅行和重要操作后保存。",
                $"While building, {Hot(Bind.Assist)} opens a cabin plan, {Hot(Bind.Style)} changes finishes and {Hot(Bind.Use)} repaints. F2 opens photo mode, then {Hot(Bind.Album)} opens the album. Falling or losing a fight keeps your items. Your island saves automatically, on pause and when traveling."),17,Muted);
            CloseButton(x+w-69,y+26);
        }
    }
}
