using UnityEngine;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private const int OptionsWidth = 1112, OptionsHeight = 696;
        private static readonly ActionId[] LeftSettings = { ActionId.Language, ActionId.Volume, ActionId.Music,
            ActionId.Quality, ActionId.Window, ActionId.Pacing, ActionId.Hints };
        private static readonly ActionId[] RightSettings = { ActionId.Sensitivity, ActionId.ViewAngle,
            ActionId.Motion, ActionId.Invert, ActionId.Shoulder, ActionId.Reticle, ActionId.Numbers };
        private static readonly ActionId[] Draggable = { ActionId.Volume, ActionId.Music, ActionId.Sensitivity,
            ActionId.ViewAngle, ActionId.Motion };
        private ActionId draggingOption;

        private Vector2 SettingOrigin(ActionId id)
        {
            int i = System.Array.IndexOf(LeftSettings,id);
            float x = ui.X - OptionsWidth/2 + 40;
            if (i < 0)
            {
                i = System.Array.IndexOf(RightSettings,id);
                x = ui.X + 33;
            }
            return new Vector2(x,ui.Y-OptionsHeight/2+151+i*60);
        }

        private Rect SliderArea(ActionId id)
        {
            var origin = SettingOrigin(id);
            return new Rect(origin.x+239,origin.y+2,192,43);
        }

        // Include the full thumb at either endpoint, even after scaling to nonintegral pixels.
        private bool OverSlider(Rect track)
        {
            track.xMin -= 8;
            track.xMax += 8;
            return track.Contains(ui.Pointer);
        }

        private bool DragSetting(in PlayerInput input)
        {
            if (!input.Held && !input.Attack) { draggingOption = ActionId.None; return false; }
            if (input.Attack)
            {
                draggingOption = ActionId.None;
                foreach (var id in Draggable)
                {
                    if (!OverSlider(SliderArea(id))) continue;
                    draggingOption = id;
                    break;
                }
            }
            if (draggingOption == ActionId.None) return false;
            var area = SliderArea(draggingOption);
            int steps = prefs.Slider(draggingOption).StepsTo((ui.Pointer.x-area.x)/area.width);
            if (steps != 0)
            {
                prefs.Change(new ActionKey(draggingOption,steps));
                prefs.Apply(hero,sky);
            }
            if (input.Attack) sounds.Sound(Cue.Tap,.71f);
            return true;
        }

        private void Options()
        {
            Dim();
            const int w = OptionsWidth, h = OptionsHeight;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("设置","Settings"),T("三座岛屿共用本机设置，调整后即时生效。","Changes apply immediately to all islands on this PC."),Icon.Gear);
            ui.Left(x+40,y+105,445,36,T("常规与显示","General & display"),19,Honey,true);
            ui.Left(ui.X+33,y+105,445,36,T("视角与战斗","Camera & combat"),19,Honey,true);
            ui.Fill(ui.X,y+111,1,h-231,Divider);
            void Entry(ActionId id, string label, string value, bool enabled = true)
            {
                var origin = SettingOrigin(id);
                float left = origin.x, top = origin.y;
                ui.Left(left,top,176,41,label,17,Ivory,true);
                ui.Button(left+183,top+2,41,36,"−",new ActionKey(id,-1),false,Icon.None,enabled);
                ui.Button(left+446,top+2,41,36,"+",new ActionKey(id,1),false,Icon.None,enabled);
                Color ink = enabled ? Pale : Muted;
                if (System.Array.IndexOf(Draggable,id) >= 0)
                {
                    var track = SliderArea(id);
                    bool hot = draggingOption == id || OverSlider(track);
                    float fraction = prefs.Slider(id).Fraction;
                    float thumb = track.x+track.width*fraction;
                    ui.Mid(track.x,top-3,track.width,28,value,17,hot ? Snow : ink,true);
                    ui.Bar(track.x,top+30,track.width,6,fraction,hot ? Honey : Sea);
                    ui.Fill(thumb-7,top+26,14,14,Depth,7);
                    ui.Fill(thumb-5,top+28,10,10,hot ? Honey : Snow,5);
                }
                else
                {
                    if (id == ActionId.Reticle) DrawReticle(left+275,top+20);
                    ui.Mid(left+224+(id == ActionId.Reticle ? 18 : 0),top,222,41,value,17,ink,true);
                }
                ui.Fill(left,top+49,487,1,Fade(Divider,.64f));
            }
            Entry(ActionId.Language,"语言   /   Language",En ? "English" : "简体中文",ui.Han);
            Entry(ActionId.Volume,T("主音量","Master volume"),prefs.Volume * 10 + "%");
            Entry(ActionId.Music,T("音乐","Music"),prefs.Music * 10 + "%");
            Entry(ActionId.Quality,T("画面质量","Graphics"),prefs.Quality switch
            {
                0 => T("流畅","Low"), 1 => T("均衡","Balanced"), _ => T("精细","High")
            });
            Entry(ActionId.Window,T("屏幕模式","Display"),Screen.fullScreen ? T("无边框全屏","Borderless") : T("窗口","Windowed"));
            Entry(ActionId.Pacing,T("帧率上限","Frame limit"),prefs.FrameCap == 0 ? T("垂直同步","VSync") : prefs.FrameCap+" FPS");
            Entry(ActionId.Hints,T("操作提示","Control hints"),prefs.Hints ? T("显示","Show") : T("隐藏","Hide"));
            Entry(ActionId.Sensitivity,T("鼠标灵敏度","Mouse sensitivity"),prefs.Look.ToString());
            Entry(ActionId.ViewAngle,T("视野","Field of view"),prefs.Fov + "°");
            Entry(ActionId.Motion,T("镜头晃动","Camera motion"),prefs.Sway * 10 + "%");
            Entry(ActionId.Invert,T("鼠标纵向","Mouse Y axis"),prefs.InvertY ? T("反转","Inverted") : T("正常","Normal"));
            Entry(ActionId.Shoulder,T("第三人称镜头","Third person"),prefs.LeftShoulder ? T("左肩","Left shoulder") : T("右肩","Right shoulder"));
            Entry(ActionId.Reticle,T("准星","Reticle"),prefs.Reticle switch
            {
                1 => T("圆环","Ring"), 2 => T("十字","Cross"), _ => T("圆点","Dot")
            });
            Entry(ActionId.Numbers,T("战斗飘字","Combat numbers"),prefs.Numbers ? T("显示","Show") : T("隐藏","Hide"));
            ui.Button(x+40,y+h-89,220,53,T("自定义键位","Key bindings"),ActionId.Controls,false,Icon.Gear);
            ui.Mid(x+275,y+h-86,w-530,46,T("可拖动滑块调节，按 Esc 返回","Drag the sliders to adjust. Press Esc to go back."),16,Muted);
            ui.Button(x+w-236,y+h-89,196,53,T("完成","Done"),ActionId.Back,true);
            CloseButton(x+w-69,y+26);
        }

        private void DrawReticle(float x, float y)
        {
            if (prefs.Reticle == 2)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    float offset = sign > 0 ? 4 : -12;
                    ui.Fill(x+offset-1,y-2,10,4,Depth,1);
                    ui.Fill(x-2,y+offset-1,4,10,Depth,1);
                    ui.Fill(x+offset,y-1,8,2,Sea);
                    ui.Fill(x-1,y+offset,2,8,Sea);
                }
            }
            else if (prefs.Reticle == 1)
            {
                ui.Border(x-10,y-10,20,20,Depth,4,10);
                ui.Border(x-9,y-9,18,18,Honey,2,9);
            }
            else
            {
                ui.Fill(x-3.8f,y-3.8f,7.6f,7.6f,Fade(Depth,.72f),4);
                ui.Fill(x-2.3f,y-2.3f,4.6f,4.6f,Snow,3);
            }
        }
    }
}
