using System;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void Title()
        {
            float w = ui.W, h = ui.H;
            ui.FromLeft(0,0,Mathf.Max(740,w*.66f),h,C(0x061728,234),true);
            ui.FromBottom(0,h-158,w,158,C(0x061622,130));
            float cx = Mathf.Min(w*.254f,460);
            float cy = h*.45f;
            ui.IconAt(Icon.Crest,cx,cy-207,148,Pale);
            if (!En)
            {
                ui.Text(cx-265,cy-159,530,112,"风栖群岛",94,Ivory,TextAnchor.MiddleCenter,true,true,FontFace.Title);
                ui.Text(cx-202,cy-49,404,34,"W  I  N  D  R  E  S  T",22,Honey,TextAnchor.MiddleCenter,false,true,FontFace.Roman);
            }
            else
            {
                ui.Text(cx-276,cy-148,552,107,"Windrest",96,Ivory,TextAnchor.MiddleCenter,true,true,FontFace.Roman);
                ui.Text(cx-240,cy-44,480,30,"T H E   S K Y   I S L E S",18,Honey,TextAnchor.MiddleCenter,false,true,FontFace.Roman);
            }
            ui.Rule(cx,cy+12,208,Edge);
            bool resume = profiles.Recent >= 0;
            TitleAction(cx,cy+50,resume ? T("继续旅程","Continue") : T("启程","Start journey"),ActionId.Begin,true);
            TitleAction(cx,cy+118,T("我的岛屿","My islands"),ActionId.Slots,false);
            TitleAction(cx,cy+174,T("设置","Settings"),ActionId.Options,false);
            TitleAction(cx,cy+230,T("离开游戏","Quit game"),ActionId.Quit,false);

            ui.Left(34,h-52,300,30,"ReGame   /   " + Application.version,14,Pearl,false,true);
            if (ui.Han)
            {
                bool hot = ui.Area(w-170,h-62,140,44,ActionId.Language);
                ui.Fill(w-170,h-62,140,44,hot ? Active : ShadeColor,22);
                ui.IconAt(Icon.Compass,w-144,h-40,23,hot ? Honey : Ivory);
                ui.Mid(w-125,h-62,85,44,En ? "简体中文" : "English",16,hot ? Honey : Ivory,true);
            }
        }

        private void TitleAction(float cx, float y, string text, ActionId id, bool main)
        {
            float width = 304, height = main ? 58 : 50, x = cx-width/2;
            bool hot = ui.Area(x,y,width,height,id);
            if (main)
            {
                ui.Fill(x,y+4,width,height,Fade(Depth,.42f),8);
                ui.Fill(x,y,width,height,hot ? Pale : Honey,8);
                ui.Border(x+4,y+4,width-8,height-8,C(0xc57d39,149),1,5);
                ui.Diamond(x+25,y+height*.5f,4,C(0xaa652f));
                ui.Diamond(x+width-25,y+height*.5f,4,C(0xaa652f));
                if (hot) ui.Border(x-4,y-4,width+8,height+8,Ivory,1,10);
            }
            else if (hot)
            {
                ui.FromRight(x,y,width*.5f,height,Fade(Sea,.19f));
                ui.FromLeft(cx,y,width*.5f,height,Fade(Sea,.19f));
                ui.IconAt(Icon.Star,cx-115,y+height*.5f,18,Honey);
                ui.IconAt(Icon.Star,cx+115,y+height*.5f,18,Honey);
            }
            ui.Mid(x+32,y,width-64,height,text,main ? 24 : 21,main ? SlateBlue : hot ? Honey : Ivory,true,!main);
        }

        private void Dim(float alpha = .62f) => ui.Fill(0,0,ui.W,ui.H,Fade(Depth,alpha));

        private void Heading(float x, float y, float width, string title, string subtitle, Icon icon = Icon.Crest)
        {
            ui.IconAt(icon,x+49,y+48,50,icon == Icon.Crest ? Honey : Color.white);
            ui.Left(x+88,y+13,width-175,43,title,27,Ivory,true);
            ui.Left(x+89,y+56,width-173,23,subtitle,15,Muted);
            ui.Fill(x+25,y+91,width-50,1,Divider);
        }

        private void CloseButton(float x, float y)
        {
            bool hot = ui.Area(x,y,40,40,ActionId.Back);
            ui.Fill(x,y,40,40,hot ? Hover : Glass,20);
            ui.IconAt(Icon.Close,x+20,y+20,20,hot ? Honey : Pearl);
        }

        private void Slots()
        {
            Dim();
            float w = 790, h = 566, x = ui.X - w/2, y = ui.Y - h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("我的岛屿","My islands"),T("每一座岛都拥有独立的家园和旅程","Your home and progress are unique to each island."));
            for (int i = 0; i < Profiles.Count; i++)
            {
                float sy = y+111+i*120;
                Profile data = profiles.Preview[i];
                LoadState state = profiles.State[i];
                bool empty = state == LoadState.Empty;
                bool valid = profiles.Available(i);
                bool hot = ui.Area(x+26,sy,w-(empty ? 52 : 182),107,new ActionKey(ActionId.EnterSlot,i),valid);
                ui.Fill(x+26,sy,w-52,107,hot ? Hover : Glass,8);
                ui.Border(x+26,sy,w-52,107,hot ? Honey : Divider,1,8);
                ui.IconAt(empty ? Icon.Cross : valid ? Icon.Home : Icon.Lock,x+83,sy+54,empty ? 30 : 53,
                    empty ? Muted : valid ? Color.white : Sunset);
                string title = T($"岛屿   0{i + 1}",$"Island   0{i + 1}");
                if (state == LoadState.Recovered) title += T("    ·    可从备份恢复","    ·    Backup available");
                else if (i == profiles.Recent) title += T("    ·    最近游玩","    ·    Most recent");
                ui.Left(x+138,sy+15,384,34,title,20,hot ? Ivory : Honey,true);
                string details = state switch
                {
                    LoadState.Empty => T("尚未启程","A fresh start"),
                    LoadState.Inaccessible => T("无法访问，请检查目录权限","Cannot read this directory"),
                    LoadState.Newer => T("由更高版本保存，请升级游戏","Created in a newer version"),
                    LoadState.Damaged => T("未发现可恢复的备份","Cannot find a usable backup"),
                    _ => T($"战斗 {Rules.Level(data.Xp[2])} 级  ·  {data.Buildings.Count} 个构件",
                        $"Combat Lv. {Rules.Level(data.Xp[2])}  ·  {data.Buildings.Count} structures")
                };
                if (data != null && data.Saved <= DateTimeOffset.MaxValue.ToUnixTimeSeconds())
                    details += "   /   " + DateTimeOffset.FromUnixTimeSeconds(data.Saved).ToLocalTime().ToString("yyyy-MM-dd HH:mm");
                ui.Left(x+138,sy+52,372,33,details,15,valid ? Pearl : Sunset);
                if (valid)
                    ui.Mid(x+(empty ? 594 : 508),sy+28,115,47,empty ? T("开始新旅程","Start new") : T("进入","Enter"),18,hot ? Honey : Ivory,true);
                if (!empty) ui.Button(x+w-151,sy+33,105,41,T("归档","Archive"),new ActionKey(ActionId.Archive,i));
            }
            ui.Button(x+w-186,y+h-72,160,46,T("返回","Back"),ActionId.Back);
            ui.Left(x+31,y+h-72,532,46,T("归档会保留旧岛的全部存档文件。","Archiving keeps all save files in a separate folder."),15,Muted);
            CloseButton(x+w-69,y+26);
        }

        private void PauseMenu()
        {
            Dim(.48f);
            if (profiles.Failed) { SaveProblem(); return; }
            float w = 390, h = 596, x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            ui.IconAt(Icon.Crest,ui.X,y+56,79,Honey);
            ui.Mid(x,y+93,w,42,T("旅途小憩","Paused"),30,Ivory,true);
            ui.Mid(x,y+136,w,30,NameOf(level.Zone)+"   /   "+T($"岛屿 0{profiles.Active+1}",$"Island 0{profiles.Active+1}"),16,Muted);
            ui.Rule(ui.X,y+181,151,Edge);
            ui.Button(x+45,y+206,300,49,T("继续旅程","Resume"),ActionId.Resume,true);
            ui.Button(x+45,y+267,300,45,T("返回风栖岛","Return to Windrest"),ActionId.Home);
            ui.Button(x+45,y+323,300,45,T("拍照与相册    ·    F2","Photo mode    /    F2"),ActionId.Camera);
            ui.Button(x+45,y+379,300,45,T("设置","Settings"),ActionId.Options);
            ui.Button(x+45,y+435,300,45,T("保存并回主菜单","Save and return to title"),ActionId.ReturnToTitle);
            ui.Button(x+45,y+491,300,45,T("离开游戏","Quit game"),ActionId.Quit);
            ui.Mid(x,y+546,w,30,T("进度已保存   ·   助手仍在工作","Saved   ·   Helpers keep working"),15,Sea);
        }

        private void SaveProblem()
        {
            const float w = 548, h = 552;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            ui.IconAt(Icon.Save,ui.X,y+52,54,Sunset);
            ui.Mid(x+25,y+89,w-50,42,T($"岛屿 0{profiles.Active+1} 未能保存",
                $"Island 0{profiles.Active+1} could not be saved"),27,Ivory,true);
            string cause = profiles.ChangedElsewhere ?
                T("另一窗口或应用改动了岛屿文件。当前进度仍在内存中，游戏会保留磁盘上的版本。",
                    "Another window or app changed this island. Your progress is in memory. The existing file will be kept.") :
                T("当前进度仍在内存中。请检查剩余空间、写入权限，以及是否有其他窗口正在使用这座岛。",
                    "Progress is in memory. Check free space, file permissions and whether another window has this island open.");
            ui.Para(x+50,y+149,w-100,93,cause,18,Pearl);
            int spare = profiles.Spare;
            ui.Button(x+50,y+254,w-100,51,T("重新保存","Retry save"),ActionId.RetrySave,true);
            string copy = spare >= 0 ? T($"另存并切换到岛屿 0{spare+1}",$"Save a copy and switch to island 0{spare+1}") :
                T("没有可用的空位","No free slots");
            ui.Button(x+50,y+318,w-100,48,copy,new ActionKey(ActionId.SaveCopy,spare),false,Icon.None,spare >= 0);
            ui.Mid(x+31,y+373,w-62,31,T("另存只使用空位，原存档会保留。","A copy uses an empty slot and keeps the original."),15,Muted);
            ui.Button(x+50,y+429,217,48,T("继续旅程","Resume"),ActionId.Resume);
            ui.Button(x+w-267,y+429,217,48,T("离开游戏","Quit game"),ActionId.Quit);
            ui.Mid(x+33,y+495,w-66,31,T("退出前请先保存进度。","Save progress before quitting."),16,Sunset,true);
        }

        private void Confirm()
        {
            Dim();
            bool archive = page == Page.Archive;
            bool loss = !archive && profiles.Failed;
            float w = 540, h = 296, x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            ui.Mid(x+25,y+32,w-50,54,archive ?
                T($"归档岛屿 0{profiles.SlotToArchive + 1}？",$"Archive island 0{profiles.SlotToArchive+1}?") :
                T("确定离开游戏？","Leave the game?"),27,Ivory,true);
            string message = archive ? T("当前岛屿会移入本地归档目录。空出的存档槽可以开始新的旅程。恢复旧岛需要手动移回文件夹。",
                "Your island moves to a local archive so you can start fresh. To restore it, move the folder back manually.")
                : loss ? T("上一次保存失败。继续退出会丢失尚未保存的进度。","Your last save failed. Leaving now will discard unsaved progress.")
                : game == null ? T("下次见，旅人。","Fair winds, traveler.") :
                    T("进度将自动保存。下次会从风栖岛出发。","Your progress will be saved. You’ll start on Windrest next time.");
            ui.Para(x+52,y+102,w-104,97,message,18,loss ? Sunset : Pearl);
            ui.Button(x+50,y+h-84,205,49,T("取消","Cancel"),ActionId.Back);
            ui.Button(x+w-255,y+h-84,205,49,archive ? T("确认归档","Archive") :
                loss ? T("放弃进度并退出","Quit without saving") : T("退出","Quit"),
                archive ? (ActionKey)ActionId.ConfirmArchive : new ActionKey(ActionId.ConfirmQuit,loss ? 1 : 0),
                true,Icon.None,true,archive || loss);
        }

        private void Options()
        {
            Dim();
            float w = 704, h = 708, x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("设置","Settings"),T("更改即时生效","Changes take effect immediately."));
            int row = 0;
            void Entry(string text, string value, ActionId id, float percent = -1, bool enabled = true)
            {
                float sy = y+106+row++*51;
                ui.Left(x+44,sy,209,41,text,18,Ivory,true);
                ui.Button(x+275,sy+2,46,36,"−",new ActionKey(id,-1),false,Icon.None,enabled);
                ui.Mid(x+333,sy,258,percent < 0 ? 41 : 28,value,17,enabled ? Pale : Muted);
                if (percent >= 0) ui.Bar(x+354,sy+32,216,6,percent,Sea);
                ui.Button(x+w-90,sy+2,46,36,"+",new ActionKey(id,1),false,Icon.None,enabled);
                ui.Fill(x+40,sy+45,w-80,1,Fade(Divider,.62f));
            }
            Entry("语言   /   Language",En ? "English" : "简体中文",ActionId.Language,-1,ui.Han);
            Entry(T("主音量","Master volume"),prefs.Volume * 10 + "%",ActionId.Volume,prefs.Volume/10f);
            Entry(T("音乐","Music"),prefs.Music * 10 + "%",ActionId.Music,prefs.Music/10f);
            Entry(T("鼠标灵敏度","Mouse sensitivity"),prefs.Look.ToString(),ActionId.Sensitivity,prefs.Look/12f);
            Entry(T("视野","Field of view"),prefs.Fov + "°",ActionId.ViewAngle,(prefs.Fov-55)/37f);
            Entry(T("镜头晃动","Camera motion"),prefs.Sway * 10 + "%",ActionId.Motion,prefs.Sway/10f);
            Entry(T("画面质量","Graphics"),prefs.Quality switch
            {
                0 => T("流畅","Low"), 1 => T("均衡","Balanced"), _ => T("精细","High")
            },ActionId.Quality);
            Entry(T("屏幕模式","Display"),Screen.fullScreen ? T("无边框全屏","Borderless") :
                T("窗口","Windowed"),ActionId.Window);
            Entry(T("操作提示","Control hints"),prefs.Hints ? T("显示","Show") : T("隐藏","Hide"),ActionId.Hints);
            ui.Button(x+w-238,y+h-92,196,53,T("完成","Done"),ActionId.Back,true);
            ui.Button(x+43,y+h-92,236,53,T("自定义键位","Key bindings"),ActionId.Controls,false,Icon.Gear);
            ui.Left(x+306,y+h-90,157,49,T("Esc   返回","Esc   Back"),15,Muted);
            CloseButton(x+w-69,y+26);
        }
    }
}
