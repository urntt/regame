using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string GalleryTitle => T("风车藏馆","Windmill gallery");

        private string StampName(Stamp stamp) => stamp switch
        {
            Stamp.Hearth => T("安家","Hearth"),
            Stamp.Helpers => T("巧手","Clockwork"),
            Stamp.Skills => T("三艺","Three crafts"),
            Stamp.Journey => T("初航","First voyage"),
            Stamp.Chimes => T("归航曲","Refrain"),
            Stamp.Festival => T("七点的灯","Lamplight"),
            Stamp.Courier => T("逐风","Tailwind"),
            Stamp.Beacon => T("引路人","Guiding star"),
            Stamp.Freight => T("满帆","Full sail"),
            Stamp.Forge => T("破晓","Daybreak"),
            Stamp.Treasures => T("三羽","Heirlooms"),
            _ => T("蚀日","Eclipse")
        };

        private static Icon StampIcon(Stamp stamp) => stamp switch
        {
            Stamp.Hearth => Icon.Home, Stamp.Helpers => Icon.Driller, Stamp.Skills => Icon.Wilds,
            Stamp.Journey => Icon.Compass, Stamp.Chimes => Icon.Ray, Stamp.Festival => Icon.Clock,
            Stamp.Courier => Icon.Wings, Stamp.Beacon => Icon.Lighthouse, Stamp.Freight => Icon.Harbor,
            Stamp.Forge => Icon.SunBlade, Stamp.Treasures => Icon.Falcon, _ => Icon.Eclipse
        };

        private string StampTask(Stamp stamp) => stamp switch
        {
            Stamp.Hearth => T("放置工作台和屋顶。","Place a workbench and a roof."),
            Stamp.Helpers => T("建造生产助手，领取一次产物。","Build a helper and collect its output."),
            Stamp.Skills => T($"伐木、采矿、战斗都达到 {Passport.SkillTarget} 级。",
                $"Reach Lv. {Passport.SkillTarget} in woodcutting, mining and combat."),
            Stamp.Journey => T("完成手记中的全部旅程目标。","Finish every milestone in your journey."),
            Stamp.Chimes => T("鸣响所有风铃，邀请云鳐小满同行。","Ring every chime and invite Pip to join you."),
            Stamp.Festival => T("修好三座报时镜，在晚霞港点灯。","Fix three time mirrors and light the lanterns."),
            Stamp.Courier => T("在每条滑翔航线上至少获得铜牌。","Earn bronze or better on both flight courses."),
            Stamp.Beacon => T("完成三次修复，点亮归航灯塔。","Finish all three repairs to light your beacon."),
            Stamp.Freight => T($"在灯塔的航运簿交付 {Lighthouse.RequiredDeliveries(Finish.Twilight)} 份货物。",
                $"Fill {Lighthouse.RequiredDeliveries(Finish.Twilight)} orders at the lighthouse."),
            Stamp.Forge => T("锻造破晓之锋和破晓圣铠。","Forge Dawnbreaker and Dawnplate."),
            Stamp.Treasures => T("集齐神殿的三枚常规饰品。","Collect all three regular vault relics."),
            _ => T("通过星蚀试炼，取得蚀日指环。","Clear Eclipse to earn the ring.")
        };

        private string StampHint(Stamp stamp) => stamp switch
        {
            Stamp.Hearth => T($"在家按 {Hot(Bind.Build)}，再按 {Hot(Bind.Assist)} 展开小屋图纸。工作台也可以先放在屋外。",
                $"At home, press {Hot(Bind.Build)} then {Hot(Bind.Assist)} for a cabin plan. Your bench also works outside."),
            Stamp.Helpers => T($"去林地开采赤铁。回家按 {Hot(Bind.Build)}，选 8 或 9。看到产物后，在助手旁按 {Hot(Bind.Use)}。",
                $"Mine iron in the Wilds. At home, use {Hot(Bind.Build)} then 8 or 9. When the bin fills, press {Hot(Bind.Use)} by your helper."),
            Stamp.Skills => T("亲手采集，和林中的生物交手。翻到第三页，看看哪项技能还需要练习。",
                "Gather by hand and hunt in the Wilds. Check the Skills tab to see where you need practice."),
            Stamp.Journey => T("想从哪一项开始都可以。在旅程页选中目标，就能看到具体做法。",
                "Pick any milestone on the Journey tab for directions. They can be done in any order."),
            Stamp.Chimes => T($"按 {Hot(Bind.Chimes)} 看线索。听完最后一声，回晚霞港，在青色摊位旁找弥拉。",
                $"{Hot(Bind.Chimes)} opens the clues. After the last note, meet Mira at the teal stall in Emberport."),
            Stamp.Festival => T("晚霞港钟楼、林地营地和采石场各有一面镜子。最后去钟楼赴约。",
                "Visit the clock tower, forest camp and quarry. Return to the tower when all three clocks are running."),
            Stamp.Courier => T($"在晚霞港按 {Hot(Bind.Style)}。穿过环心能省下时间，长直道按住 Shift 加速。",
                $"Press {Hot(Bind.Style)} in Emberport. Aim for the center of each ring and hold Shift on straight stretches."),
            Stamp.Beacon or Stamp.Freight when !game.VaultCleared => T("先击败遗迹守卫，再挑战神殿的守望者。首胜后回岛，过西北面的吊桥。",
                "Defeat Stonewatch, then the Astral Warden. After your first clear, cross the bridge northwest of home."),
            Stamp.Beacon => T($"走过家园西北的吊桥，在航运簿前按 {Hot(Bind.Use)}。最后一次修复要留一枚星核。",
                $"Cross the bridge northwest of home and press {Hot(Bind.Use)} at the logbook. Save a star heart for the last repair."),
            Stamp.Freight => T($"修好栈桥，选择任意一条货运路线。按 {Hot(Bind.Track)} 可以追踪这批货还缺哪些材料。",
                $"Restore the pier and pick any trade route. Press {Hot(Bind.Track)} in the logbook to track missing cargo."),
            Stamp.Forge => T($"在工作台逐阶升级。点选下一件装备，按 {Hot(Bind.Track)} 追踪材料。星核来自守望者。",
                $"Upgrade in order at your bench. Pick the next piece and press {Hot(Bind.Track)} for materials. The Warden drops star hearts."),
            Stamp.Treasures => T("先到林地北边击败遗迹守卫。前三次通过星坠神殿会分别获得不同的饰品。",
                "Beat Stonewatch in the north of the Wilds. Your first three vault clears each award a different relic."),
            _ => T("通关普通神殿后，在航图选星蚀试炼。看到环形预警时试试贴近首领。",
                "Clear the regular vault first, then select Eclipse on the sky chart. Try moving in when a red ring appears.")
        };

        private string StampButtonLabel => readingStamp switch
        {
            Stamp.Hearth or Stamp.Helpers or Stamp.Journey => T("查看旅程","View milestones"),
            Stamp.Skills => T("查看技能","Check skills"),
            Stamp.Chimes => T("查看风铃线索","View clues"),
            Stamp.Forge when !game.Exists(Piece.Bench) => T("建造工作台","Build a bench"),
            Stamp.Beacon or Stamp.Freight when game.VaultCleared => T("寻找归航灯塔","Find the beacon"),
            Stamp.Forge => T("寻找工作台","Find a bench"),
            Stamp.Courier => T("寻找飞行场","Find the airfield"),
            Stamp.Festival => T("寻找报时镜","Find a mirror"),
            _ when !game.VaultOpen => T("寻找遗迹守卫","Find Stonewatch"),
            _ when level.Zone == Region.Vault => T("神殿攻略","Vault tips"),
            _ => T("查看神殿航线","Chart the vault")
        };

        private void Seal(Stamp stamp, float cx, float cy, float radius, bool earned)
        {
            Color rim = earned ? Honey : Faint;
            ui.Fill(cx-radius,cy-radius,radius*2,radius*2,earned ? C(0x215c64) : C(0x0c2637),radius);
            ui.Border(cx-radius,cy-radius,radius*2,radius*2,Fade(rim,earned ? .95f : .39f),earned ? 2 : 1,radius);
            if (earned)
            {
                ui.Border(cx-radius+5,cy-radius+5,radius*2-10,radius*2-10,Fade(Honey,.47f),1,radius-5);
                ui.Diamond(cx-radius,cy,4,Honey);
                ui.Diamond(cx+radius,cy,4,Honey);
            }
            ui.IconAt(StampIcon(stamp),cx,cy,radius*1.53f,Fade(Color.white,earned ? 1 : .62f));
        }

        private void PassportPage(float x, float y)
        {
            int count = game.Stamps;
            ui.Left(x,y,277,30,T("旅行印章册","Island passport"),20,Pale,true);
            ui.Right(x+309,y,266,30,T("已收集   ","Collected   ")+$"{count} / {Passport.All.Count}",17,Sea,true);
            for (int i = 0; i < Passport.All.Count; i++)
            {
                var stamp = (Stamp)i;
                var p = game.Progress(stamp);
                float px = x+i%4*146, py = y+45+i/4*139;
                bool hot = ui.Area(px,py,136,130,new ActionKey(ActionId.SelectStamp,i));
                bool pickedStamp = stamp == readingStamp;
                ui.Fill(px,py,136,130,hot ? Hover : pickedStamp ? Active : Glass,8);
                ui.Border(px,py,136,130,pickedStamp ? Honey : Divider,pickedStamp ? 2 : 1,8);
                Seal(stamp,px+68,py+47,34,p.Earned);
                ui.Mid(px+4,py+83,128,26,StampName(stamp),16,p.Earned ? Pale : Pearl,true);
                if (p.Earned) ui.IconAt(Icon.Check,px+114,py+19,18,Sea);
                ui.Bar(px+24,py+112,88,7,(float)p.Current/p.Required,p.Earned ? Honey : Sea);
            }
            float col = x+598;
            ui.Fill(col,y,380,454,Glass,9);
            var selected = game.Progress(readingStamp);
            Seal(readingStamp,col+63,y+61,39,selected.Earned);
            ui.Left(col+127,y+21,216,44,StampName(readingStamp),24,Pale,true);
            ui.Left(col+127,y+64,221,31,selected.Earned ? T("已在风车藏馆展出","On display at the mill") :
                T("进度   ","Progress   ")+$"{selected.Current} / {selected.Required}",16,Sea,true);
            ui.Fill(col+24,y+119,332,1,Divider);
            ui.Para(col+25,y+138,331,63,StampTask(readingStamp),19,Ivory);
            ui.Para(col+25,y+211,331,109,StampHint(readingStamp),17,Pearl);
            ui.Button(col+24,y+324,332,48,StampButtonLabel,ActionId.StampGuide,true,Icon.Compass);
            ui.Button(col+24,y+383,332,48,T("去风车看展品","Visit windmill gallery"),ActionId.FindMill,false,Icon.Mill);
        }
    }
}
