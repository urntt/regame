using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void FlightHud()
        {
            ui.FromTop(0,0,ui.W,162,Fade(Depth,.68f));
            ui.FromBottom(0,ui.H-112,ui.W,112,Fade(Depth,.46f));
            ui.IconAt(Icon.Wings,58,55,55,Honey);
            ui.Left(105,21,286,35,CourseName(run.Course.Route),23,Ivory,true,true);
            ui.Left(106,57,214,27,T($"穿环  {run.Hits} / {run.Course.Length}",$"Hoops  {run.Hits} / {run.Course.Length}"),18,Ivory,true,true);
            ui.Right(ui.W-305,21,269,37,run.Total == 0 ? "00:00.00" : VaultTime(run.Total),26,Ivory,true,true);
            ui.Right(ui.W-305,55,269,26,T("最佳   ","Best   ")+VaultTime(previousFlight.Best),16,Pale,true,true);
            float ratio = run.Depth/run.Course.Distance;
            ui.Bar(ui.X-203,35,406,7,ratio,Honey,ShadeColor);
            ui.Diamond(ui.X-203+406*ratio,39,6,Cream);
            ui.IconAt(Icon.Star,ui.X+221,39,23,Pale);
            ui.Mid(ui.X-169,49,338,27,T($"剩余 {Mathf.CeilToInt(run.Course.Distance-run.Depth)} 米",
                $"{Mathf.CeilToInt(run.Course.Distance-run.Depth)} m to go"),16,Ivory,true,true);
            float bottom = ui.H-67;
            ui.Fill(29,bottom-38,298,77,ShadeColor,11);
            ui.IconAt(Icon.Bolt,64,bottom,40,run.Accelerating ? Honey : Sea);
            ui.Key(124,bottom-9,"Shift",59,26);
            ui.Left(167,bottom-27,142,32,T("风力","Boost")+$"    {run.Speed:0} m/s",16,Ivory,true);
            ui.Bar(94,bottom+12,206,8,run.Charge/Flight.FullCharge,run.Accelerating ? Honey : Sea);
            if (prefs.Hints || launchIn > 0)
            {
                ui.Fill(ui.W-287,bottom-38,258,77,ShadeColor,11);
                ui.Mid(ui.W-276,bottom-34,237,34,T($"{Hot(Bind.Forward)} / {Hot(Bind.Back)}  升降     {Hot(Bind.Left)} / {Hot(Bind.Right)}  转向",$"{Hot(Bind.Forward)} / {Hot(Bind.Back)}  Height    {Hot(Bind.Left)} / {Hot(Bind.Right)}  Steer"),16,Ivory,true);
                ui.Mid(ui.W-276,bottom,237,32,T($"{Hot(Bind.View)}  视角      Esc  暂停",$"{Hot(Bind.View)}  Camera    Esc  Pause"),16,Pearl,true);
            }
            if (launchIn > 0)
            {
                float y = ui.H*.27f;
                ui.Fill(ui.X-37,y-37,74,74,ShadeColor,37);
                ui.Border(ui.X-37,y-37,74,74,Edge,2,37);
                ui.Mid(ui.X-40,y-40,80,80,Mathf.CeilToInt(launchIn).ToString(),39,Honey,true);
                ui.Mid(ui.X-225,y+43,450,37,T("空格  跳过倒数","Space   Skip countdown"),18,Ivory,true,true);
                ui.Fill(ui.X-242,bottom-22,484,44,ShadeColor,22);
                ui.Mid(ui.X-235,bottom-22,470,44,T("让准星穿过金环，按住 Shift 乘风加速",
                    "Line up the reticle with the hoop. Hold Shift to boost."),17,Ivory,true);
            }
            else if (crossingTime > 0)
            {
                ui.Alpha = Mathf.Clamp01(crossingTime*4);
                bool miss = run.Last == Crossing.Missed;
                bool bull = run.Last == Crossing.Center;
                var color = miss ? Sunset : bull ? Honey : Sea;
                float y = ui.H*.19f;
                ui.Fill(ui.X-117,y-19,234,41,ShadeColor,19);
                string result = miss ? T($"漏环   +{MissSeconds} 秒",$"Missed   +{MissSeconds} s") :
                    (bull ? T("正中圆心","Bullseye") : T("穿过光环","Through"))+T($"   ·   {run.Chain} 连击",$"   ×   {run.Chain}");
                ui.Mid(ui.X-107,y-20,214,42,result,19,color,true);
                ui.Alpha = 1;
            }
            FlightAim();
        }

        private void FlightAim()
        {
            if (run.Finished) return;
            Vector3 point = airway.Position(run);
            Vector3 target = airway.Next(run);
            Vector3 screen = eyes.WorldToViewportPoint(target);
            float gap = target.z-point.z;
            Vector3 center = eyes.WorldToViewportPoint(point+Vector3.forward*gap);
            float x = center.x*ui.W, y = (1-center.y)*ui.H;
            // Project straight ahead at gate depth, so both camera views use the same apparent hit test.
            var next = run.Course.Hoops[run.Passed];
            var onLine = next.Judge(run.X,run.Y);
            Color color = onLine == Crossing.Center ? Honey : onLine == Crossing.Through ? Sea : Ivory;
            float px = screen.x*ui.W, py = (1-screen.y)*ui.H;
            var delta = new Vector2(px-x,py-y);
            if (delta.sqrMagnitude > 38*38 && gap > 1.4f)
            {
                Vector2 toward = delta.normalized;
                var edge = new Vector2(-toward.y,toward.x);
                var nose = new Vector2(x,y)+toward*36;
                for (int sign = -1; sign <= 1; sign+=2)
                {
                    var tail = nose-toward*9+edge*sign*6;
                    ui.Line(nose.x,nose.y,tail.x,tail.y,ShadeColor,6);
                    ui.Line(nose.x,nose.y,tail.x,tail.y,Honey,3);
                }
            }
            ui.Border(x-13,y-13,26,26,ShadeColor,5,13);
            ui.Border(x-12,y-12,24,24,color,2.5f,12);
            ui.Fill(x-4,y-4,8,8,ShadeColor,4);
            ui.Fill(x-2.5f,y-2.5f,5,5,color,2.5f);
            if (gap <= 2.5f) return;
            // Keep a bearing even when a dive puts the next gate behind the sail.
            if (!cockpit && py > ui.H*.598f && delta.sqrMagnitude > 42*42 &&
                py < ui.H-28 && px > 25 && px < ui.W-25)
            {
                ui.Diamond(px,py,7,ShadeColor);
                ui.Diamond(px,py,5,Honey);
            }
            float labelY = y+52;
            ui.Fill(x-28,labelY-12,56,24,ShadeColor,12);
            ui.Mid(x-26,labelY-13,52,26,$"{Mathf.CeilToInt(gap)} m",14,color,true);
        }
    }
}
