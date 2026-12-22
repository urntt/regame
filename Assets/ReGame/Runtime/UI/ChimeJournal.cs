using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string SongProgress => game.ChimeCount+" / "+WindChimes.All.Count;
        private string BellName(Chime id) => id switch
        {
            Chime.Mill => T("风车的和弦","Sails in tune"),
            Chime.Grove => T("林梢细语","Leaves whisper"),
            Chime.Bluff => T("南风起时","The south wind"),
            Chime.Pier => T("远航汽笛","Cast off"),
            Chime.Clock => T("整点之前","Before the hour"),
            Chime.Camp => T("篝火余温","Warm embers"),
            Chime.Quarry => T("矿车小调","Miners’ song"),
            _ => T("石拱回音","A stone echo")
        };

        private string BellClue(Chime id) => id switch
        {
            Chime.Mill => T("顺着小路往北，到风门前朝右转。风车旁的木栅栏后面有个小小的琴架。",
                "Go north along the path and turn right at the waygate. Look past the fence by the windmill."),
            Chime.Grove => T("从风门往西南走。穿过家园西边的树丛，听一听最靠近山坡的那一排树。",
                "Head southwest from the gate through the trees. Listen by the slope west of the building plots."),
            Chime.Bluff => T("刚到岛上时，你背后也有一条路。往南走到能看见云海的坡顶。",
                "Turn around at the island landing. Head south up the low ridge above the sea of clouds."),
            Chime.Pier => T("从喷泉往西走，走到木栈桥尽头，再看右手边。飞船起航时，风铃会跟着颤动。",
                "Walk west from the fountain to the end of the pier. Look right, towards the bow of the airship."),
            Chime.Clock => T("穿过小镇广场，抬头找钟楼。风铃的声音藏在钟楼左侧的报时声里。",
                "Cross the square heading north. The clock tower hides a quieter voice on its left."),
            Chime.Camp => T("进入林地往左走，找守林人的帐篷。从火堆再往西南走几步。",
                "Turn left when you reach the Wilds. Go a few steps southwest of the fire at the ranger’s tent."),
            Chime.Quarry => T("沿着铁轨走过矿车。快到矿场木架的时候，留意轨道拐弯的地方。",
                "Follow the railway past the ore cart. Watch the bend just before the tall timber frame."),
            _ => T("穿过林地北面的石拱门，在右侧石柱后面寻找。附近的守卫会追击，记得带上装备。",
                "Cross the stone arch north of the forest. Look behind the right pillar. Take gear for the guardian.")
        };

        private string MiraMessage()
        {
            if (game.HasRay) return game.RayFollowing ?
                T("小满会跟着你飞。停留片刻，它会游到身边。战斗和建造时它会躲进云里。",
                    "Stop for a moment and Pip will glide up beside you. Your little ray stays clear during fights and construction.") :
                T("小满正在云海里休息。随时可以在这里把它唤回来。",
                    "Pip is resting among the clouds. Call your companion back here whenever you like.");
            if (game.SongComplete) return atNavigator ?
                T("“听见了吗？云鳐顺着旋律回来了。最小的那只叫小满，它好像想跟你走。”",
                    "“Hear that? The rays followed the song home. That little one is Pip. I think he wants to come with you.”") :
                T("八段回音合成了归航曲。去晚霞港蓝绿色顶篷前找领航员弥拉，和她一起迎接云鳐。",
                    "The eight notes form a homecoming song. Meet Mira by the teal canopy in Emberport to welcome the rays back.");
            return T("“星雨那晚，云鳐和船队走散了。帮我敲响三座岛上的八座风铃吧。它们认得回家的旋律。”",
                "“The sky storm scattered our rays. Ring eight wind chimes across the islands. They know the way home by ear.”");
        }

        private void SongPage(float x, float y)
        {
            float col = x+372;
            for (int i = 0; i < WindChimes.All.Count; i++)
            {
                var id = (Chime)i;
                float row = y+i*58;
                bool hot = ui.Area(x,row,350,52,new ActionKey(ActionId.SelectChime,i));
                bool done = game.HasChime(id);
                ui.Fill(x,row,350,52,hot ? Hover : readingBell == id ? Active : Glass,6);
                if (readingBell == id) ui.Border(x,row,350,52,Edge,1,6);
                ui.IconAt(done ? Icon.Check : Icon.Chime,x+25,row+26,done ? 18 : 28,done ? Sea : Pale);
                ui.Left(x+50,row,166,52,BellName(id),17,done ? Sea : Ivory,true);
                ui.Right(x+219,row,110,52,NameOf(WindChimes.Island(id)),14,Muted);
                if (guidingSong && !game.SongComplete && wantedBell == id) ui.Diamond(x+339,row+26,4,Honey);
            }
            ui.Fill(col,y,606,458,Glass,9);
            ui.IconAt(Icon.Ray,col+501,y+91,142);
            ui.Left(col+28,y+21,383,43,T("云鳐的归航曲","Song of the cloud rays"),24,Pale,true);
            ui.Left(col+29,y+67,355,30,T("领航员弥拉   ·   ","Mira, navigator   ·   ")+SongProgress,16,Sea,true);
            ui.Para(col+29,y+108,379,104,MiraMessage(),17,Pearl);
            float track = y+225;
            ui.Fill(col+30,track,547,1,Divider);
            for (int i = 0; i < WindChimes.All.Count; i++)
            {
                bool done = game.HasChime((Chime)i);
                float cx = col+57+i*70;
                float cy = track-5*(i%2 == 0 ? 1 : -1);
                ui.Diamond(cx,cy,readingBell == (Chime)i ? 9 : 6,done ? Sea : Faint);
                if (done) ui.Diamond(cx,cy,3,Ivory);
            }
            ui.Left(col+29,y+253,370,36,BellName(readingBell),20,Ivory,true);
            bool found = game.HasChime(readingBell);
            ui.Right(col+368,y+253,202,36,found ? T("已鸣响   ·   点击重听","Found   ·   Select to hear") :
                T($"靠近按 {Hot(Bind.Use)} 鸣响",$"Use {Hot(Bind.Use)} to ring"),15,found ? Sea : Honey);
            ui.Para(col+30,y+301,545,77,BellClue(readingBell),17,Pearl);
            bool welcome = game.SongComplete && !game.HasRay && atNavigator;
            if (game.SongComplete)
                ui.Button(col+30,y+382,208,50,T("聆听归航曲","Play song"),ActionId.Song,false,Icon.Chime);
            else ui.Left(col+30,y+380,229,52,T("奖励   ·   伙伴「小满」","Reward   ·   Pip the ray"),16,Honey,true);
            string button;
            if (game.HasRay) button = game.RayFollowing ? T("让小满休息","Let Pip rest") : T("唤回小满","Call Pip");
            else if (welcome) button = T("迎接小满","Welcome Pip");
            else if (guidingSong && (game.SongComplete || wantedBell == readingBell)) button = T("停止指引","Stop tracking");
            else if (game.SongComplete) button = T("去找弥拉","Find Mira");
            else button = found ? T("指引下一座","Track next chime") : T("指引这座风铃","Track this chime");
            ui.Button(col+266,y+382,309,50,button,game.HasRay || welcome ? ActionId.Ray : ActionId.GuideChime,
                true,game.HasRay || welcome ? Icon.Ray : Icon.Waypoint);
        }

        private void SongQuest()
        {
            float x = ui.W-354, y = 27;
            var where = SongRegion;
            string objective = game.SongComplete ? T("回港找领航员弥拉","Meet Mira in Emberport") : BellName(wantedBell);
            string hint = level.Zone != where ? ToIsland(where) : game.SongComplete ?
                T($"{Hot(Bind.Use)}   蓝绿色顶篷前交谈",$"{Hot(Bind.Use)}   Talk by the teal canopy") : T($"{Hot(Bind.Use)}   鸣响风铃   ·   {Hot(Bind.Chimes)}   查看线索",$"{Hot(Bind.Use)}   Ring chime   ·   {Hot(Bind.Chimes)}   Clues");
            ui.Fill(x-2,y-9,335,111,C(0x091d2e,181),9);
            ui.Fill(x-2,y+3,3,87,Sea,2);
            ui.IconAt(Icon.Chime,x+24,y+15,28);
            ui.Left(x+44,y,196,30,T("归航曲   ","Homecoming   ")+SongProgress,19,Sea,true);
            ui.Key(x+255,y+15,Hot(Bind.Track));
            ui.Right(x+277,y,43,30,T("取消","Unpin"),14,Pearl);
            ui.Left(x+18,y+34,303,29,objective,17,Ivory,true,true);
            ui.Left(x+18,y+65,303,25,hint,15,Pearl,false,true);
            if (encounter?.Fighting == true) return;
            if (level.Zone != where) Marker(level.Gate+Y(2.5f),Sea);
            else if (!game.SongComplete && level.Find(wantedBell) is ChimeStand bell &&
                Vector3.Distance(bell.Target,hero.Head) > 3.5f) Marker(bell.Target,Sea);
        }

        private void ExplorationLabels()
        {
            if (level.Navigator && !atNavigator)
            {
                Vector3 head = level.Navigator.position+Y(2.53f);
                Vector3 p = eyes.WorldToViewportPoint(head);
                if (p.z > .1f && p.x > .07f && p.x < .93f && p.y > .19f && p.y < .8f &&
                    Sight.Visible(eyes.transform.position,level.NavigatorTarget,level.Navigator))
                {
                    float x = p.x*ui.W, y = (1-p.y)*ui.H;
                    ui.Fill(x-89,y-27,178,35,ShadeColor,15);
                    ui.IconAt(Icon.Chime,x-69,y-9,25);
                    ui.Mid(x-52,y-27,133,35,T("弥拉  ·  领航员","Mira   ·   Navigator"),16,Sea,true);
                    ui.Diamond(x,y+15,5,Sea);
                }
                else if (guidingSong && game.SongComplete) Marker(head,Sea);
            }
            if (building || encounter?.Fighting == true || !prefs.Hints) return;
            foreach (var bell in level.Bells)
            {
                if (chime == bell || game.HasChime(bell.Id) || guidingSong && wantedBell == bell.Id) continue;
                var p = eyes.WorldToViewportPoint(bell.Root.position+Y(3.1f));
                if (p.z < 0 || p.z > 13 || p.x < .04f || p.x > .96f || p.y < .19f || p.y > .79f ||
                    !Sight.Visible(eyes.transform.position,bell.Target,bell.Root)) continue;
                ui.IconAt(Icon.Chime,p.x*ui.W,(1-p.y)*ui.H,35);
            }
        }
    }
}
