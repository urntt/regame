using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private static Icon ChamberIcon(TideRoom room) => room switch
        {
            TideRoom.Sluice => Icon.Life, TideRoom.Kiln => Icon.SunBlade, TideRoom.Reef => Icon.Mana,
            TideRoom.Spindle => Icon.Dawnplate, _ => Icon.Leviathan
        };

        private string ChamberName(TideRoom room) => room switch
        {
            TideRoom.Sluice => T("涌潮水闸","The sluice"), TideRoom.Kiln => T("余烬窑","Ember kiln"),
            TideRoom.Reef => T("晶礁庭","Glass reef"), TideRoom.Spindle => T("雷鸣轮轴","Thunder spindle"),
            _ => T("深潮龙巢","Leviathan’s lair")
        };

        private string BoonTitle(TideRoom room) => room switch
        {
            TideRoom.Sluice => T("甘泉","Wellspring"), TideRoom.Kiln => T("淬火","Tempering"),
            TideRoom.Reef => T("回响","Echo"), TideRoom.Spindle => T("铁壁","Bulwark"),
            _ => T("龙息","Dragon breath")
        };

        private string BoonText(TideRoom room) => room switch
        {
            TideRoom.Sluice => T($"第三段近战命中回复 {TideRun.Healing} 点生命。",$"Heal {TideRun.Healing} HP on the third melee hit."),
            TideRoom.Kiln => T($"造成的伤害提高 {TideRun.Temper}%。",$"Deal {TideRun.Temper}% more damage."),
            TideRoom.Reef => T($"武技少消耗 {TideRun.ReefDiscount} 魔力，冷却缩至 {TideRun.ReefCooldown:0.00} 秒。",
                $"Arts cost {TideRun.ReefDiscount} less MP and recharge in {TideRun.ReefCooldown:0.00} s."),
            TideRoom.Spindle => T($"在护甲之外额外减伤 {TideRun.Ward}%。",$"Take {TideRun.Ward}% less damage before armor."),
            _ => T($"首胜永久解锁直线贯穿武技，按 {Hot(Bind.Technique)} 切换。",$"First clear unlocks a piercing art. {Hot(Bind.Technique)} switches arts.")
        };

        private string Challenge(TideRoom room) => room switch
        {
            TideRoom.Sluice => T("水流横纵交替冲刷三条水道。站在两块蓝色符板上，分别等到它们变成金色。",
                "Water sweeps across three lanes, then changes direction. Stand on each blue seal until it turns gold."),
            TideRoom.Kiln => T("喷口会追踪你的位置。看到地上的红圈时，迅速离开中心和四周的喷口。窑中无需点亮符板。",
                "Vents lock onto your position. Move clear of the center and its four neighbors when the rings appear. No seals here."),
            TideRoom.Reef => T("潮水交替淹没中心和外环。看准红圈的位置，冲刺到安全区，再追击远处的晶灯灵。",
                "The tide alternates between the center and the rim. Sprint out of the marked area and hunt the Glimmers."),
            TideRoom.Spindle => T("十字雷区每次转过一段角度。站上两块蓝色符板，等它们变成金色。小心两名守卫的冲锋。",
                "The cross turns after each strike. Stand on each blue seal until it turns gold. Watch for the two charging guardians."),
            _ => T("绕开正面吐息。回流时贴近头部，三重涡旋时横移到空隙。海龙生命减半后会唤醒熔岩喷口。",
                "Sidestep the breath. Move close for Backwash and between the arms of Maelstrom. Vents awaken at half health.")
        };

        private void TideDestination(float x, float y)
        {
            ui.Para(x,y+260,337,88,T("两次分路，收集祝福，挑战黄铜海龙。首胜解锁贯穿武技「龙息」。建议携带鸣风装备和药剂。",
                "Choose two blessings and fight the Brass Leviathan to unlock Dragon breath. Bring wind gear and tonics."),17,Pearl);
            if (!game.VaultCleared)
            {
                ui.Para(x,y+373,334,74,T("先通关一次星坠神殿。","Clear Starfall Vault to open this route."),17,Sunset);
                return;
            }
            int best = 0, count = 0;
            for (int i = 0; i < TideRun.Routes; i++)
            {
                int time = game.TideBest(i);
                if (time == 0) continue;
                count++;
                if (time < best || best == 0) best = time;
            }
            ui.Left(x,y+359,178,35,T("征服路线   ","Routes   ")+$"{count} / {TideRun.Routes}",17,Sea,true);
            ui.Right(x+141,y+359,197,35,T("最快   ","Best   ")+VaultTime(best),17,Honey,true);
            ui.Left(x,y+414,339,43,level.Forge != null ? T("你已在这里","You are here") :
                T($"进入后按 {Hot(Bind.Atlas)} 查看路线和机关",$"Press {Hot(Bind.Atlas)} inside for routes and hazards."),16,Pale,true);
        }

        private void TideChart()
        {
            var trip = game.Tide;
            bool choose = trip.Stage == TideStage.Choose;
            bool single = !choose || trip.Depth == TideRun.Blessings;
            const float w = 1016, h = 662;
            float x = ui.X-w*.5f, y = ui.Y-h*.5f;
            Dim();
            ui.Sheet(x,y,w,h);
            string info = !choose ? T($"当前房间   ·   {Hot(Bind.Atlas)} 返回战斗",$"In this chamber   /   {Hot(Bind.Atlas)} to resume") :
                single ? T($"前往龙巢   ·   按 {Hot(Bind.Use)} 进入",$"Final passage   /   {Hot(Bind.Use)} to enter") :
                T($"1、2 选择路线   ·   {Hot(Bind.Use)} 进入   ·   祝福保留到本次挑战结束",$"1–2   Choose    /    {Hot(Bind.Use)}   Enter    /    Blessings last for this run");
            Heading(x,y,w,NameOf(Region.Tideforge),info,Icon.Leviathan);
            CloseButton(x+w-69,y+26);
            for (int i = 0; i < 3; i++)
            {
                float cx = x+32+i*319;
                bool filled = i < trip.Depth;
                var room = i == 0 ? trip.First : i == 1 ? trip.Second : TideRoom.Nest;
                string text = room.HasValue ? ChamberName(room.Value) : i == trip.Depth ? ChamberName(chartRoom) : T("未选择","Undecided");
                var tint = filled ? Sea : i == trip.Depth ? Honey : Faint;
                ui.Fill(cx,y+108,309,46,i == trip.Depth ? Active : Glass,5);
                ui.Left(cx+16,y+108,273,46,$"0{i+1}    {text}",18,tint,true);
                if (filled) ui.IconAt(Icon.Check,cx+276,y+131,24,Sea);
            }

            void Card(float left, TideRoom room, bool right)
            {
                bool chosen = chartRoom == room;
                ui.Fill(left,y+175,466,361,chosen ? C(0x144252) : Glass,9);
                ui.Border(left,y+175,466,361,chosen ? Honey : Divider,chosen ? 2 : 1,9);
                ui.IconAt(ChamberIcon(room),left+58,y+233,69);
                ui.Left(left+113,y+193,309,42,ChamberName(room),24,Ivory,true);
                string foes = room == TideRoom.Nest ? NameOf(Beast.Leviathan) :
                    T($"守卫  {TideRun.Roster(room).Count}    ·    符板  ",$"Foes  {TideRun.Roster(room).Count}    /    Seals  ") +
                    (TideRun.HasSeals(room) ? TideRun.Seals : 0);
                ui.Left(left+113,y+237,306,29,foes,16,Muted);
                ui.Para(left+25,y+281,414,99,Challenge(room),17,Pearl);
                ui.Fill(left+25,y+381,414,1,Divider);
                ui.Left(left+26,y+387,142,42,BoonTitle(room),17,Honey,true);
                float inset = room == TideRoom.Nest && En ? 167 : 145;
                ui.Para(left+inset,y+394,443-inset,59,BoonText(room),16,Ivory);
                string enter = single ? T("进入龙巢","Enter the lair") :
                    right ? T("2   从右门进入","2   Take right gate") : T("1   从左门进入","1   Take left gate");
                ui.Button(left+24,y+462,418,49,choose ? enter : T("返回战斗","Return to battle"),
                    choose ? new ActionKey(ActionId.ChooseRoom,(int)room) : ActionId.Back,chosen);
            }

            Card(x+32,single ? chartRoom : trip.Option(false),false);
            if (single) TideRecords(x+518,y+175);
            else Card(x+518,trip.Option(true),true);
            ui.Left(x+34,y+553,493,42,T("挑战用时   ","Run time   ")+VaultTime(trip.Time),17,Pale,true);
            ui.Right(x+441,y+553,538,42,T($"只统计战斗时间   ·   {Hot(Bind.Map)} 离开挑战",$"Only battles are timed    /    {Hot(Bind.Map)} to travel away"),16,Muted);
            ui.Mid(x+27,y+601,w-54,37,T("离开或战败会失去本次祝福，保留获得的物品。","Leaving or falling ends your blessings. All loot is kept."),16,Pearl);
        }

        private void TideRecords(float x, float y)
        {
            var trip = game.Tide;
            ui.Fill(x,y,466,361,Glass,9);
            ui.Left(x+24,y+13,299,45,T("路线纪录","Route records"),22,Pale,true);
            ui.Right(x+235,y+16,207,43,T("通关   ","Clears   ")+game.Defeated(Beast.Leviathan),17,Sea,true);
            for (int i = 0; i < TideRun.Routes; i++)
            {
                float row = y+72+i*53;
                string pair = BoonTitle((TideRoom)(i/2))+"  +  "+BoonTitle((TideRoom)(2+i%2));
                bool selected = trip.Route == i;
                ui.Fill(x+21,row,424,47,selected ? Active : Glass,6);
                ui.Left(x+35,row,255,47,pair,17,selected ? Honey : Ivory,true);
                ui.Right(x+269,row,160,47,VaultTime(game.TideBest(i)),17,selected ? Honey : Sea,true);
            }
            ui.Mid(x+25,y+300,416,45,T("按祝福组合分别计时","Best time for each pair of blessings"),16,Muted);
        }
    }
}
