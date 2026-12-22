using ReGame.Core;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void DrillGuide(float y)
        {
            var demo = table.Fight;
            var phase = demo.Phase;
            const float left = 22, w = StudyWidth, width = w-48;
            float right = ui.W-22-w;
            ui.Sheet(left,y,w,498);
            ui.Sheet(right,y,w,498);
            ui.Left(left+26,y+15,width,46,T("闪避与反击","Dodge and riposte"),22,Honey,true);
            void Hint(int index, string key, string title, string note, bool active)
            {
                float top = y+74+index*135;
                ui.Fill(left+18,top,w-36,123,active ? Active : Glass,8);
                if (active) ui.Border(left+18,top,w-36,123,Honey,1,8);
                ui.Key(left+75,top+31,key,86,29,active);
                ui.Left(left+135,top+11,167,40,title,18,active ? Pale : Ivory,true);
                ui.Para(left+34,top+60,w-68,59,note,16,active ? Snow : Pearl);
            }
            Hint(0,Hot(Bind.Use),T("开始","Start"),T("苔团兽蓄力时，小圈会向外扩张。","Watch the inner ring grow as the mossling charges."),
                demo.CanStart);
            Hint(1,Hot(Bind.Dodge)+" / Ctrl",T("闪避","Dodge"),T("进度进入金色区时，按一次闪避。","Dodge once as the bar reaches the gold section."),
                phase is DrillPhase.Approach or DrillPhase.Charge);
            Hint(2,T("左键","LMB"),T("反击","Riposte"),T($"躲开后 {Combat.RiposteWindow:0.#} 秒内点击模型。",
                $"After the dodge, click the model within {Combat.RiposteWindow:0.#} seconds."),phase == DrillPhase.Counter);

            right += 24;
            ui.Left(right,y+14,width,46,T("练习记录","Training"),22,Honey,true);
            ui.Left(right,y+66,width,32,T("成功反击","Ripostes"),17,Muted);
            ui.Right(right+150,y+65,width-150,34,demo.Counters.ToString(),21,Sea,true);
            ui.Fill(right,y+115,width,1,Divider);
            string report = phase switch
            {
                DrillPhase.Early => T("闪避太早","Too early"),
                DrillPhase.Hit => T("被命中了","Hit"),
                DrillPhase.Counter => T("闪避成功","Dodged"),
                DrillPhase.Expired => T("反击超时","Window closed"),
                DrillPhase.Success => T($"反击伤害   {demo.Damage}",$"Riposte   {demo.Damage} damage"),
                DrillPhase.Ready => T("时机练习","Timing practice"),
                _ => T("观察红圈","Watch the ring")
            };
            bool missed = phase is DrillPhase.Hit or DrillPhase.Early or DrillPhase.Expired;
            ui.Left(right,y+131,width,47,drillPaused ? T("已暂停","Paused") : report,21,missed ? Sunset : Sea,true);
            string advice = phase switch
            {
                DrillPhase.Early => T("躲开的动作结束后才受到攻击。等两个圈即将重合时再按。",
                    "Your dodge ended before the hit. Wait until the two rings almost meet."),
                DrillPhase.Hit => T($"这次没能避开冲击。看准金色区，提前按 {Hot(Bind.Dodge)} 或左 Ctrl。",
                    $"Press {Hot(Bind.Dodge)} or left Ctrl in the gold zone, just before the hit."),
                DrillPhase.Counter => T("现在点击模型反击。实战中要确保敌人在剑能打到的范围内。",
                    "Click the model now. In battle, keep your target within sword reach."),
                DrillPhase.Expired => T("刚才成功避开了。下一次看到金光就点一下旅人。",
                    "You got the dodge. Next time, click the traveler when you see gold."),
                DrillPhase.Success => T($"触发了 {Combat.RiposteBonus}% 额外伤害。实战中也可以一边移动一边闪避。",
                    $"You dealt {Combat.RiposteBonus}% extra damage. In battle you can also dodge while moving."),
                _ => T("这里专练按键时机。实战中也可以走出预警区，或用闪避穿过攻击。",
                    "This drill tests timing. In battle you can also leave the warning zone or dodge through the attack.")
            };
            ui.Para(right,y+188,width,116,advice,17,Ivory);
            ui.Fill(right,y+315,width,1,Divider);
            ui.Para(right,y+339,width,71,T("练习按当前装备计算伤害，关闭暴击。不会消耗角色生命与体力。",
                "Practice uses your gear, with no critical hits or cost to health and stamina."),15,Muted);
            string start = drillPaused ? T("继续练习","Resume") : phase == DrillPhase.Ready ?
                T("开始练习","Practice") : T("再试一次","Try again");
            if (drillPaused || demo.CanStart || phase == DrillPhase.Counter)
            {
                if (phase == DrillPhase.Counter && !drillPaused) start = T("反击","Riposte");
                ui.Button(right,y+425,width,46,start+"    /    "+Hot(Bind.Use),ActionId.StudyAction,true);
            }
            else ui.Mid(right,y+425,width,46,T("注意蓄力","Watch the charge"),17,Muted,true);

            bool dodge = phase == DrillPhase.Charge && demo.Charge >= demo.Window;
            string label = phase switch
            {
                DrillPhase.Approach => T("准备","Get ready"),
                DrillPhase.Charge when dodge => T($"按 {Hot(Bind.Dodge)} 闪避",$"Dodge   /   {Hot(Bind.Dodge)}"),
                DrillPhase.Charge => T("快了，继续等","Wait for gold"),
                DrillPhase.Counter => T("左键点击模型反击","Click the model to riposte"),
                DrillPhase.Success => T("漂亮的反击！","Clean riposte!"),
                _ => T($"{Hot(Bind.Use)}  练习     ·     F1  返回",$"{Hot(Bind.Use)}  Practice    /    F1  Back")
            };
            if (drillPaused) label = T($"{Hot(Bind.Use)}   继续",$"{Hot(Bind.Use)}   Resume");
            ui.Mid(ui.X-250,ui.H-128,500,52,label,23,dodge ? Honey : Ivory,true,true);
            const float span = 424;
            float x = ui.X-span/2, topBar = ui.H-62;
            ui.Fill(x-4,topBar-4,span+8,21,Depth,6);
            if (phase == DrillPhase.Counter)
            {
                ui.Bar(x,topBar,span,13,demo.Remaining/Combat.RiposteWindow,Sea);
                return;
            }
            float edge = x+demo.Window*span;
            ui.Fill(x,topBar,span,13,Glass);
            ui.Fill(edge,topBar,span*(1-demo.Window),13,Fade(Honey,.87f));
            ui.Fill(x,topBar,demo.Charge*span,13,dodge ? Honey : Sunset);
            ui.Fill(x+span*demo.Charge-2,topBar-6,4,25,Snow,2);
        }
    }
}
