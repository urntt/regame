using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void FlightBreak()
        {
            Dim(.32f);
            const float w = 419;
            float x = ui.X-w/2, y = ui.Y-212;
            ui.Sheet(x,y,w,424);
            ui.Mid(x+24,y+26,w-48,46,T("飞行暂停","Flight paused"),28,Ivory,true);
            ui.Mid(x+38,y+76,w-76,38,CourseName(run.Course.Route)+$"    ·    {run.Hits} / {run.Course.Length}",18,Honey,true);
            ui.Button(x+41,y+138,w-82,46,T("继续飞行    ·    Esc","Resume    /    Esc"),ActionId.Back,true,Icon.Wings);
            ui.Button(x+41,y+196,w-82,46,T($"重新起飞    ·    {Hot(Bind.Rotate)}",$"Try again    /    {Hot(Bind.Rotate)}"),ActionId.RetryFlight);
            ui.Button(x+41,y+254,w-82,46,T("保存照片    ·    F2","Save photo    /    F2"),ActionId.FlightPhoto);
            ui.Button(x+41,y+312,w-82,46,T("放弃并返航","Abandon flight"),ActionId.Land);
            ui.Mid(x+15,y+370,w-30,33,T($"{Hot(Bind.View)} 切换视角。未飞完全程不会登记成绩。",$"{Hot(Bind.View)} changes view. Only finished flights count."),15,Muted);
        }

        private void FlightReport()
        {
            Dim(.45f);
            const float w = 674, h = 610;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            var record = game.Record(run.Course.Route);
            var color = AwardColor(run.Award);
            ui.Mid(x+26,y+21,w-52,39,CourseName(run.Course.Route),22,Pearl,true);
            for (int i = 0; i < 3; i++)
                ui.IconAt(Icon.Star,ui.X+(i-1)*66,y+(i == 1 ? 92 : 107),i == 1 ? 63 : 41,
                    i < (int)run.Award ? color : Divider);
            ui.Mid(x+24,y+135,w-48,47,MedalName(run.Award),30,color,true);
            ui.Rule(ui.X,y+192,215,Edge);
            void Value(float dy, string label, string value, Color tint)
            {
                ui.Left(x+85,y+dy,238,36,label,17,Pearl);
                ui.Right(x+308,y+dy,279,36,value,19,tint,true);
            }
            Value(205,T("穿过光环","Hoops"),$"{run.Hits} / {run.Course.Length}",Ivory);
            Value(242,T("圆心  /  最长连击","Bullseyes  /  Best chain"),$"{run.Centers}   /   {run.Longest}",Ivory);
            Value(279,T("用时  +  漏环加时","Time  +  Miss penalty"),VaultTime(run.Time)+
                $"   +   {run.Misses*FlightCourse.MissCost*.01f:0.0} s",run.Misses == 0 ? Ivory : Sunset);
            bool personal = run.Award > Medal.None && (previousFlight.Best == 0 || run.Total < previousFlight.Best);
            Value(316,T("最终成绩","Final time"),(personal ? T("新纪录   ","New best   ") : "")+VaultTime(run.Total),Honey);
            Value(353,T("最佳有效成绩","Personal best"),VaultTime(record.Best),Pearl);
            ui.Fill(x+50,y+410,w-100,60,Glass,8);
            string summary = T("飞行之星","Flight stars")+$"    {game.PilotRank} / {FlightCourse.MaxRank}";
            string colors = "";
            foreach (var style in Rules.Finishes)
            {
                int cost = FlightCourse.RequiredRank(style);
                if (previousRank < cost && game.PilotRank >= cost)
                    colors += (colors.Length == 0 ? "" : "  ·  ")+NameOf(style);
            }
            if (colors.Length > 0) summary = T("解锁风帆和围巾    ","Sail and scarf unlocked    ")+colors;
            if (run.Award == Medal.None)
                summary = T($"穿过 {run.Course.BronzeHits} 个光环即可获得铜牌，不限时间。",
                    $"Fly through {run.Course.BronzeHits} hoops for bronze. No time limit.");
            ui.Mid(x+64,y+410,w-128,60,summary,18,Sea,true);
            ui.Button(x+52,y+504,272,53,T($"再飞一次    ·    {Hot(Bind.Rotate)}",$"Fly again    /    {Hot(Bind.Rotate)}"),ActionId.RetryFlight,true,Icon.Wings);
            ui.Button(x+347,y+504,272,53,T("返回码头    ·    Esc","Return to quay    /    Esc"),ActionId.Land);
        }
    }
}
