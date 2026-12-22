using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string BeamReport() => beam.Stop switch
        {
            BeamStop.MissingStars => T("光到出口了，还有星晶没亮。","At the exit. Light every star too."),
            BeamStop.Wall => T("齿轮挡住了光束。","A gear is blocking the beam."),
            BeamStop.Edge => T("把光引向右侧的菱形出口。","Aim for the diamond on the right."),
            _ => T("光束已送往晚霞港。","Signal sent to Emberport.")
        };

        private void Prism()
        {
            ui.Fill(0,0,ui.W,ui.H,Fade(Depth,.77f));
            float x = ui.X-596, y = ui.Y-344;
            float square = 546f/Board.Size;
            float left = x+79, top = y+75;
            ui.Sheet(x,y,1192,688);
            ui.Fill(x+21,y+21,664,646,C(0x051923),9);
            ui.Border(x+21,y+21,664,646,Edge,1,9);
            ui.FromTop(x+22,y+22,662,502,C(0x263b5b,146));
            ui.Rule(x+353,y+45,183,Edge);
            ui.Rule(x+353,y+643,183,Edge);
            ui.Fill(left-4,top-4,554,554,Navy,9);
            ui.Border(left-4,top-4,554,554,Fade(Honey,.53f),1,9);
            Vector2 At(int col, int row) => new Vector2(left+(col+.5f)*square,top+(row+.5f)*square);
            Vector2 Tile(int i) => At(i%Board.Size,i/Board.Size);
            for (int i = 0; i < Board.Length; i++)
            {
                var point = Tile(i);
                float xx = point.x-square*.5f, yy = point.y-square*.5f;
                char tile = Board.Tile(i,mirrorTurns);
                bool mirror = Board.Mirror(i);
                bool hot = mirror && ui.Area(xx,yy,square,square,new ActionKey(ActionId.TurnMirror,i),!beam.Complete);
                Color ink = hot ? Active : beam.Lit(i) ? C(0x203c4b) : C(0x112e40);
                ui.Fill(xx+1,yy+1,square-2,square-2,ink,6);
                if (tile == '#')
                {
                    ui.Fill(xx+4,yy+4,square-8,square-8,Navy,6);
                    ui.IconAt(Icon.Gear,point.x,point.y,square*.68f,Faint);
                }
                else if (tile == '.') ui.Diamond(point.x,point.y,2.8f,Divider);
                if (!mirror) continue;
                float d = square*.846f;
                Color rim = i == mirrorHint || hot ? Honey : beam.Lit(i) ? C(0xcda267) : Faint;
                ui.Fill(point.x-d/2,point.y-d/2,d,d,Navy,d*.5f);
                ui.Border(point.x-d/2,point.y-d/2,d,d,rim,1.75f,d*.5f);
                ui.Border(point.x-d/2+5,point.y-d/2+5,d-10,d-10,Fade(rim,.4f),1,d*.5f);
                for (int k = 0; k < 4; k++)
                {
                    float a = k*Mathf.PI*.5f;
                    ui.Diamond(point.x+Mathf.Cos(a)*d*.474f,point.y+Mathf.Sin(a)*d*.474f,3.4f,rim);
                }
                if (i == mirrorHint || hot)
                {
                    ui.Border(xx+3,yy+3,square-6,square-6,rim,i == mirrorHint ? 3.5f : 1.6f,6);
                    if (i == mirrorHint)
                        ui.IconAt(Icon.Star,xx+12,yy+13,17+4*Mathf.Sin(worldTime*5),Pale);
                }
            }

            Vector2 entry = new Vector2(left-29,At(0,Board.SourceRow).y);
            Vector2 goal = new Vector2(left+575,At(0,Board.TargetRow).y);
            bool reached = beam.Stop is BeamStop.MissingStars or BeamStop.Complete;
            Vector2 end = reached ? goal : Vector2.Lerp(Tile(lightPath[^1]),At(beam.X,beam.Y),.478f);
            Color glow = beam.Complete ? Sea : Honey;
            var prev = entry;
            for (int step = 0; step <= lightPath.Count; step++)
            {
                Vector2 point = step == lightPath.Count ? end : Tile(lightPath[step]);
                ui.Line(prev.x,prev.y,point.x,point.y,Fade(glow,.14f),16);
                ui.Line(prev.x,prev.y,point.x,point.y,glow,5);
                ui.Fill(point.x-2.5f,point.y-2.5f,5,5,glow,2.5f);
                ui.Fill(point.x-1,point.y-1,2,2,Snow);
                ui.Line(prev.x,prev.y,point.x,point.y,Snow,1.9f);
                if ((step+2)%5 == Mathf.FloorToInt(worldTime*3)%5)
                {
                    var spark = Vector2.Lerp(prev,point,Mathf.Repeat(worldTime*3,1));
                    ui.Diamond(spark.x,spark.y,5,Snow);
                }
                prev = point;
            }
            ui.IconAt(Icon.Star,entry.x,entry.y,39,Honey);
            ui.Diamond(goal.x,goal.y,14,reached ? glow : Faint);
            ui.Diamond(goal.x,goal.y,10,beam.Complete ? Snow : Navy);
            ui.Diamond(goal.x,goal.y,5,reached ? glow : Faint);
            if (!reached) ui.Diamond(end.x,end.y,5,Sunset);
            // Mirrors sit on top of the light. Both diagonals remain visible under the pointer.
            for (int i = 0; i < Board.Length; i++)
            {
                char tile = Board.Tile(i,mirrorTurns);
                if (!Board.Mirror(i) && tile != '*') continue;
                var p = Tile(i);
                if (tile == '*')
                {
                    ui.Diamond(p.x,p.y,square*.201f,beam.Lit(i) ? glow : Faint);
                    ui.Diamond(p.x,p.y,square*.168f,Navy);
                    ui.IconAt(Icon.Star,p.x,p.y,square*.369f,beam.Lit(i) ? Snow : Faint);
                    continue;
                }
                float angle = tile == '/' ? -.7853982f : .7853982f;
                if (i == lastTurn && !beam.Complete)
                    angle -= Mathf.PI*.5f*Mathf.SmoothStep(1,0,(worldTime-turnedAt)/.174f);
                Vector2 delta = new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*square*.345f;
                var a = p-delta;
                var b = p+delta;
                ui.Line(a.x,a.y,b.x,b.y,Navy,14);
                ui.Line(a.x,a.y,b.x,b.y,i == mirrorHint ? Honey : Sea,9);
                ui.Line(a.x,a.y,b.x,b.y,Snow,3);
                ui.Diamond(a.x,a.y,5.5f,Honey);
                ui.Diamond(b.x,b.y,5.5f,Honey);
            }

            float right = x+726;
            const float w = 425;
            ui.Left(right,y+39,w,33,clockPractice ? T("自由练习","Practice") : LanternHour,18,Honey,true);
            ui.Left(right,y+83,w,55,ClockPlace(CurrentClock),31,Ivory,true);
            ui.Fill(right,y+153,w,1,Divider);
            ui.IconAt(Icon.Star,right+17,y+198,35,Honey);
            ui.Left(right+46,y+177,w-147,42,T("星晶","Stars"),21,Ivory,true);
            ui.Right(right+w-99,y+177,99,42,$"{beam.Stars} / {Board.Stars}",23,glow,true);
            for (int i = 0; i < Board.Stars; i++)
            {
                float part = (w+7)/Board.Stars;
                ui.Fill(right+i*part,y+229,part-7,6,i < beam.Stars ? glow : Divider,3);
            }
            if (beam.Complete)
            {
                ui.IconAt(Icon.Clock,right+w/2,y+322,103);
                ui.Mid(right,y+390,w,46,T("报时镜已点亮","Time mirror restored"),26,Sea,true);
                string progress = clockPractice ? T("本次练习不会改变岛上的记录。","Your island record stays intact.") :
                    T("已修复","Repaired")+$"    {game.RepairedClocks} / {PrismBoard.Count}";
                ui.Mid(right,y+449,w,32,progress,19,Pearl);
                ui.Button(right,y+558,w,58,T("继续对话","Continue"),ActionId.Back,true,Icon.Check);
                return;
            }
            ui.Para(right,y+266,w,121,T("点击圆形镜片，改变光束方向。让光穿过所有星晶，最后抵达右侧的菱形出口。光束可以交叉。",
                "Click a round mirror to rotate it. Pass through every star and reach the diamond on the right. Beams may cross."),20,Pearl);
            bool hint = mirrorHint >= 0;
            ui.Fill(right,y+397,w,58,hint ? Active : Glass,8);
            ui.Mid(right+9,y+397,w-18,58,hint ? T("试着转动金框里的镜片。","Turn the mirror in the gold frame.") :
                BeamReport(),18,hint ? Ivory : Pale,true);
            ui.Button(right,y+487,207,49,T($"{Hot(Bind.Assist)}    提示",$"{Hot(Bind.Assist)}    Hint"),ActionId.ClockHint,true);
            ui.Button(right+218,y+487,207,49,T($"{Hot(Bind.Rotate)}    复位",$"{Hot(Bind.Rotate)}    Reset"),ActionId.RestoreDials);
            ui.Button(right,y+550,w,48,clockPractice ? T("结束练习","End practice") :
                T("返回对话  ·  保留进度","Return   ·   Keep progress"),ActionId.Back);
            ui.Mid(right,y+615,w,31,T("方向键切换    /    回车旋转    /    Esc 返回",
                "Arrows   Select    /    Enter   Turn    /    Esc   Back"),15,Muted);
        }
    }
}
