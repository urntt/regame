using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string LanternHour => T("七点的灯","The Lantern Hour");
        private string ClockPlace(ClockSite site) => site switch
        {
            ClockSite.Tower => T("钟楼 · 塔薇","Clock tower · Tavi"),
            ClockSite.Camp => T("营地 · 阿朔","Camp · Ash"),
            _ => T("矿车终点 · 啾时","Quarry · Tock")
        };

        private string KeeperName(ClockSite site) => site switch
        {
            ClockSite.Tower => T("钟匠  ·  塔薇","Tavi the clockmaker"),
            ClockSite.Camp => T("护林员  ·  阿朔","Ash the ranger"),
            _ => T("机械鸮  ·  啾时","Tock the brass owl")
        };

        private string KeeperProgress(ClockSite site)
        {
            if (!game.Repaired(site)) return game.Turns(site) == 0 ? T("报时镜","Time mirror") : T("修理中","In repair");
            if (site == ClockSite.Tower && game.RepairedClocks == PrismBoard.Count)
                return game.Harbor == HarborLight.Waiting ? T("等待敲钟","Ring the bell") : T("灯会","Festival");
            return T("已点亮","Restored");
        }

        private void KeeperLabels()
        {
            if (!prefs.Hints || encounter?.Fighting == true) return;
            foreach (var k in level.Keepers)
            {
                if (keeper == k || waypoint?.Keeper == k) continue;
                var p = eyes.WorldToViewportPoint(k.Root.position+Y(2.66f));
                if (p.z < .1f || p.z > 19 || p.x < .087f || p.x > .913f || p.y < .173f || p.y > .788f ||
                    !Sight.Visible(eyes.transform.position,k.Target,k.Root)) continue;
                float x = p.x*ui.W, y = (1-p.y)*ui.H;
                bool done = game.Repaired(k.Site);
                ui.Fill(x-106,y-28,212,36,ShadeColor,16);
                ui.IconAt(Icon.Clock,x-85,y-10,26);
                ui.Mid(x-67,y-28,160,36,KeeperName(k.Site),16,done ? Sea : Honey,true);
                ui.Diamond(x,y+15,5,done ? Sea : Honey);
            }
        }

        private string KeeperLine()
        {
            if (storyDetail)
                return CurrentClock switch
                {
                    ClockSite.Tower => T("爸爸第一次让我拉钟绳时，我还够不着。他就把我举起来。\n钟一响，满港的灯，竟全是为我亮的。",
                        "I couldn’t reach the rope the first time Dad let me ring the bell. He lifted me up. Every light in the harbor came on, just for me."),
                    ClockSite.Camp => T("以前我总等到七点才收帐篷。钟声一到，云鳐就成群游过树顶。\n你有空也留一会儿吧。",
                        "I used to leave the tent up till seven. Right on the chime, a whole school of rays would skim the canopy. Stay for a while, if you like."),
                    _ => T("啾。每次晚班船进港，我都数一遍甲板上的人。\n去时十六个，回时十七个。多的是一只坐在船长帽子里的小猫。",
                        "Hoot. I count the crew of the last ship. Sixteen out, seventeen home. The extra one is a kitten in the captain’s hat.")
                };
            if (CurrentClock == ClockSite.Tower && game.RepairedClocks == PrismBoard.Count)
            {
                if (game.Harbor == HarborLight.Lanterns)
                    return T("你听，七声。港口的灯都亮了。这次是你把整座城点亮的。要再拉一次钟绳吗？",
                        "Seven clear notes. Look at the children’s lanterns! You lit the whole town this time. Shall we pull the rope again?");
                return game.Harbor == HarborLight.Waiting ?
                    T("三面镜子的光都到了。来，把手放在钟绳上。你来敲响这迟到的一分钟，我来数灯。",
                        "All three beams are here. Put your hands on the rope. You ring in the missing minute, I’ll count the lights.") :
                    T("想念那晚的灯火吗？我把钟绳留在老地方了。随时可以再点亮一次。",
                        "Miss the lights? I left the bell rope just where you like it. We can bring that night back whenever we want.");
            }
            if (game.Repaired(CurrentClock))
            {
                if (game.RepairedClocks == PrismBoard.Count && game.Harbor == HarborLight.Waiting)
                    return T("镜子里有三道光了！快去晚霞港的钟楼，塔薇在等你亲手敲钟。",
                        "Three lights in the glass! Go to the clock tower in Emberport. Tavi has saved the first chime for you.");
                if (game.Harbor != HarborLight.Waiting) return CurrentClock == ClockSite.Quarry ?
                    T("七下。记录在案。第八下是我，啾。","Seven bells. Logged. Number eight was me. Hoot.") :
                    T("听见了，连山谷里都有回声。谢谢你把七点钟还给我们。","We heard it all the way down the valley. Thanks for giving us seven o’clock back.");
                return CurrentClock switch
                {
                    ClockSite.Tower => T("好亮！林地里还有两位老朋友守着镜子。\n营地的阿朔和轨道尽头的啾时，都能认出这道光。",
                        "Brilliant! My friends keep the other mirrors in the Wilds. Ash at the camp and Tock at the end of the rail will know that beam."),
                    ClockSite.Camp => T("我已经能从这里看见港口了。\n顺着铁轨就能找到啾时，它是矿井里唯一不怕黑的家伙。",
                        "I can see the harbor from here. Follow the tracks to Tock. The only one down in those mines who’s never afraid of the dark."),
                    _ => T("光束已发送。收件人，钟楼的塔薇。附言，啾时今天也没有睡着。",
                        "Light dispatched. Recipient, Tavi at the tower. Postscript, Tock didn’t fall asleep today either.")
                };
            }
            return CurrentClock switch
            {
                ClockSite.Tower => T("六点五十九分。自从星雨打乱了三面报时镜，指针就停在这里。\n七点的灯会，还欠大家一分钟呢。",
                    "Six fifty-nine. The star shower knocked our three time mirrors out of line. The clock stopped here, one minute short of the lantern festival."),
                ClockSite.Camp => T("往常这会儿，篝火的噼啪声里还夹着港口的钟声。\n搭把手，把镜子里的光引过每一颗星。",
                    "Hear the fire crackling? By now we should hear the harbor bell. Help me steer this beam through every star in the mirror."),
                _ => T("啾，啾。报时故障。光虽到了出口，却落下一颗星。\n别怕把光折回来，同一块镜子可以用两次。",
                    "Hoot, hoot. Clock error. The beam reached the exit but missed a star. Send the light back on itself. A mirror can be used twice.")
            };
        }

        private void Story()
        {
            bool done = game.Repaired(CurrentClock);
            bool ready = CurrentClock == ClockSite.Tower && game.RepairedClocks == PrismBoard.Count;
            bool night = ready && level.FestivalActive;
            float x = ui.X-500, y = ui.H-257;
            ui.FromTop(0,0,ui.W,184,Fade(Depth,.72f));
            ui.FromBottom(0,ui.H-387,ui.W,387,Depth);
            ui.FromBottom(0,ui.H-335,ui.W,335,Fade(Depth,.78f));
            ui.IconAt(Icon.Clock,63,60,53);
            ui.Left(104,24,375,44,LanternHour,28,Pale,true,true);
            ui.Left(106,67,346,25,T("报时镜","Time mirrors")+$"    {game.RepairedClocks} / {PrismBoard.Count}",17,Ivory,true,true);
            ui.Diamond(x+5,y+24,7,Honey);
            ui.Left(x+26,y,928,48,KeeperName(CurrentClock),25,Honey,true,true);
            ui.Fill(x,y+53,1000,1,Edge);
            ui.Para(x+4,y+71,994,88,KeeperLine(),22,Snow);
            float b = y+171;
            if (ready)
            {
                ui.Button(x,b,230,53,game.Harbor == HarborLight.Waiting ?
                    T("敲响七点的钟","Ring the bell") : T("重看灯会","Relive the festival"),ActionId.RingClock,true,Icon.Lantern);
                ui.Button(x+244,b,181,53,T("练习转镜","Practice"),ActionId.OpenPrism,false,Icon.Clock);
                if (night) ui.Button(x+439,b,185,53,T("恢复黄昏","Back to dusk"),ActionId.EndFestival);
            }
            else
                ui.Button(x,b,260,53,done ? T("练习转镜","Practice") :
                    game.Turns(CurrentClock) == 0 ? T("修理报时镜","Fix time mirror") :
                    T("接着修理","Continue repair"),ActionId.OpenPrism,true,Icon.Clock);
            ui.Button(x+638,b,211,53,storyDetail ? T("说回报时镜","About the clock") :
                T("听听往事","Tell me a story"),ActionId.Listen,false,Icon.Book);
            ui.Button(x+863,b,137,53,T("告别","Leave"),ActionId.Back);
            float list = ui.W-330;
            ui.Fill(list-11,25,309,183,ShadeColor,11);
            ui.Left(list+7,35,259,29,T("拜访其他守镜人","Visit another keeper"),17,Honey,true);
            int row = 0;
            for (int i = 0; i < PrismBoard.Count; i++)
            {
                var site = (ClockSite)i;
                if (site == CurrentClock) continue;
                float top = 71+63*row++;
                var region = PrismBoard.For(site).Region;
                bool travel = region != level.Zone;
                bool hot = ui.Area(list,top,286,57,new ActionKey(ActionId.SeekKeeper,i));
                ui.Fill(list,top,286,57,hot ? Hover : Glass,7);
                ui.IconAt(game.Repaired(site) ? Icon.Check : Icon.Clock,list+27,top+28,29,game.Repaired(site) ? Sea : Pale);
                ui.Left(list+53,top+1,205,29,ClockPlace(site),17,Ivory,true);
                string hint = travel ? T("前往","Fly to ")+NameOf(region) : T("标出位置","Mark on map");
                ui.Left(list+53,top+28,210,25,hint,14,Sea);
                ui.IconAt(travel ? Icon.Map : Icon.Waypoint,list+262,top+29,27,travel ? Color.white : Pale);
            }
        }

        private void FestivalMenu()
        {
            ui.FromBottom(0,ui.H-195,ui.W,195,Fade(Depth,.89f));
            ui.Left(44,ui.H-99,344,49,LanternHour,28,Pale,true,true);
            ui.Left(46,ui.H-54,417,30,T($"晚霞港    /    {Hot(Bind.Assist)} 隐藏界面",$"Emberport    /    {Hot(Bind.Assist)}   Hide interface"),16,Pearl,true,true);
            float x = ui.W-742, y = ui.H-87;
            ui.Button(x,y,239,52,T($"{Hot(Bind.View)}    切换视角",$"{Hot(Bind.View)}    Next view")+$"   {festivalAngle+1}/{LanternFestival.Views}",ActionId.Angle);
            ui.Button(x+253,y,253,52,T("空格    留影","Space    Take photo"),ActionId.Portrait,true);
            ui.Button(x+520,y,181,52,T("回到钟楼","To the tower"),ActionId.Back);
        }
    }
}
