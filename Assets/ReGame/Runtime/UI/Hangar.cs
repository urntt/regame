using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string Courier => T("云端信使","Sky courier");
        private static string MissSeconds => (FlightCourse.MissCost*.01f).ToString("0.0");
        private string CourseName(SkyRoute route) => route == SkyRoute.Sunrise ?
            T("朝晖空庭","Sunrise gardens") : T("赤霞峡湾","Ember gorge");
        private string MedalName(Medal grade) => grade switch
        {
            Medal.Gold => T("金牌","Gold"),
            Medal.Silver => T("银牌","Silver"),
            Medal.Bronze => T("铜牌","Bronze"),
            _ => T("练习","Practice")
        };
        private static Color AwardColor(Medal grade) => grade switch
        {
            Medal.Gold => Honey, Medal.Silver => Ice, Medal.Bronze => C(0xf5ae83), _ => Muted
        };

        private void Hangar()
        {
            Dim();
            const float w = 1076, h = 712;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,Courier,T($"迎风滑翔，瞄准金色光环。内圈能补充更多风力，漏环加时 {MissSeconds} 秒。",
                $"Glide through gold hoops. Aim for the inner ring for extra boost. Each miss adds {MissSeconds} seconds."),Icon.Wings);
            CourseCard(x+33,y+112,SkyRoute.Sunrise);
            CourseCard(x+548,y+112,SkyRoute.Gorge);
            CloseButton(x+w-69,y+26);

            ui.Fill(x+33,y+460,w-66,1,Divider);
            ui.Left(x+39,y+473,240,37,T("风帆与围巾","Sail and scarf"),22,Ivory,true);
            ui.Mid(x+261,y+473,555,37,T("每条航线取最高奖牌。铜、银、金分别计 1、2、3 星。",
                "Best medal per course counts. Bronze, silver and gold give 1, 2 and 3 stars."),15,Muted);
            ui.IconAt(Icon.Star,x+w-133,y+491,28,Honey);
            ui.Left(x+w-105,y+472,65,38,$"{game.PilotRank} / {FlightCourse.MaxRank}",19,Honey,true);
            for (int k = 0; k < Rules.Finishes.Count; k++)
            {
                Finish style = Rules.Finishes[k];
                int cost = FlightCourse.RequiredRank(style);
                bool selected = game.Sail == style;
                bool unlocked = game.PilotRank >= cost;
                float left = x+33+255*k;
                bool hot = ui.Area(left,y+521,244,61,new ActionKey(ActionId.PilotStyle,(int)style),unlocked && !selected);
                ui.Fill(left,y+521,244,61,selected ? Active : hot ? Hover : Glass,9);
                ui.Border(left,y+521,244,61,selected || hot ? Honey : Divider,selected ? 2 : 1,9);
                ui.Fill(left+16,y+537,31,31,SkySail.Cloth(style),16);
                ui.Diamond(left+31.5f,y+552,7,SkySail.Silk(style));
                ui.Left(left+63,y+521,106,61,NameOf(style),18,unlocked ? Ivory : Muted,true);
                if (selected) ui.IconAt(Icon.Check,left+213,y+552,24,Sea);
                else if (!unlocked)
                {
                    ui.IconAt(Icon.Star,left+187,y+552,20,Muted);
                    ui.Left(left+204,y+521,35,61,cost.ToString(),16,Muted,true);
                }
            }
            ui.Fill(x+33,y+610,w-66,63,Fade(Depth,.58f),8);
            void Key(float dx, string key, string label)
            {
                ui.Key(x+dx,y+642,key,67,30);
                ui.Left(x+dx+46,y+612,142,59,label,17,Pearl,true);
            }
            Key(94,$"{Hot(Bind.Forward)} / {Hot(Bind.Back)}",T("上升 / 下降","Climb / dive"));
            Key(308,$"{Hot(Bind.Left)} / {Hot(Bind.Right)}",T("左右转向","Steer"));
            Key(489,"Shift",T("按住加速","Hold to boost"));
            Key(727,Hot(Bind.View),T("切换视角","Camera"));
            Key(902,"Esc",T("暂停","Pause"));
        }

        private void CourseCard(float x, float y, SkyRoute route)
        {
            var course = FlightCourse.For(route);
            var record = game.Record(route);
            bool easy = route == SkyRoute.Sunrise;
            const float w = 495;
            ui.Fill(x,y,w,326,Glass,11);
            ui.Border(x,y,w,326,Divider,1,11);
            ui.Illustration(easy ? Icon.Sunrise : Icon.Gorge,x+16,y+17,216,121.5f);
            ui.Left(x+254,y+15,228,38,CourseName(route),23,Ivory,true);
            ui.Left(x+255,y+55,220,27,easy ? T("入门   ·   缓坡","Easy   ·   Wide turns") :
                T("进阶   ·   急弯","Advanced   ·   Sharp turns"),16,easy ? Sea : Sunset,true);
            ui.Left(x+255,y+85,217,25,T($"{course.Distance:0} 米     {course.Length} 环",
                $"{course.Distance:0} m     {course.Length} hoops"),16,Pearl);
            ui.Left(x+255,y+110,221,28,record.Medal == Medal.None ? T("暂无纪录","Unranked") :
                $"{MedalName(record.Medal)}    {VaultTime(record.Best)}",17,AwardColor(record.Medal),true);
            for (int i = 1; i <= 3; i++)
            {
                Medal grade = (Medal)i;
                int hits = i == 3 ? course.GoldHits : i == 2 ? course.SilverHits : course.BronzeHits;
                string time = i == 1 ? T("不限时","Any time") : VaultTime(i == 3 ? course.GoldTime : course.SilverTime);
                float row = y+153+(i-1)*32;
                ui.IconAt(Icon.Star,x+33,row+14,20,AwardColor(grade));
                ui.Left(x+58,row,114,28,MedalName(grade),16,AwardColor(grade),true);
                ui.Left(x+160,row,142,28,T($"至少 {hits} 环",$"{hits}+ hoops"),16,Pearl);
                ui.Left(x+308,row,125,28,time,16,Pearl);
                if (record.Medal >= grade) ui.IconAt(Icon.Check,x+459,row+14,18,Sea);
            }
            ui.Button(x+17,y+262,w-34,47,T($"起飞    ·    {(int)route+1}",$"Take off    /    {(int)route+1}"),
                new ActionKey(ActionId.TakeOff,(int)route),true,Icon.Wings);
        }
    }
}
