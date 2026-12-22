using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string BindingTitle(Bind key) => key switch
        {
            Bind.Forward => T("前进  /  飞行爬升","Forward / Climb in flight"),
            Bind.Left => T("向左移动","Move left"),
            Bind.Back => T("后退  /  飞行下降","Back / Dive in flight"),
            Bind.Right => T("向右移动","Move right"),
            Bind.Use => T("交互  /  取景升高","Interact / Raise camera"),
            Bind.Food => T("恢复  /  取景降低","Heal / Lower camera"),
            Bind.Dodge => T("闪避","Dodge"),
            Bind.View => T("切换视角","Change camera"),
            Bind.Inventory => T("背包","Inventory"),
            Bind.Map => T("群岛航图","Sky chart"),
            Bind.Atlas => T("本岛地图  /  铸炉路线","Island map / Tideforge routes"),
            Bind.Journey => T("旅程目标","Journey"),
            Bind.Chimes => T("风铃线索","Wind chimes"),
            Bind.Track => T("追踪  /  取景光照","Track / Photo lighting"),
            Bind.Build => T("建造","Build"),
            Bind.Tools => T("建造栏切换  /  取景网格","Building tabs / Camera grid"),
            Bind.Assist => T("图纸  /  解谜提示  /  隐藏面板","Cabin plan / Hint / Hide panels"),
            Bind.Style => T("建筑配色  /  港口飞行","Building finish / Air races"),
            Bind.Rotate => T("旋转  /  复位  /  重试","Rotate / Reset / Retry"),
            Bind.Remove => T("长按拆除","Hold to dismantle"),
            Bind.Album => T("旅行相册","Photo album"),
            Bind.Technique => T("切换武技","Switch arts"),
            _ => string.Empty
        };

        private void Controls()
        {
            const float w = 1038, h = 706;
            float x = ui.X-w/2, y = ui.Y-h/2;
            bool open = !PendingBinding;
            Dim();
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("自定义键位","Key bindings"),
                T("选择一项操作，再按新的字母键。此设备上的所有岛屿共用这套键位。",
                    "Choose an action, then press a letter. All islands on this device share this layout."),Icon.Gear);
            if (open) CloseButton(x+w-69,y+26);
            for (int i = 0; i < (int)Bind.Count; i++)
            {
                var key = (Bind)i;
                const int rows = (int)Bind.Count/2;
                float left = x+32+495*(i/rows);
                float top = y+106+42.9f*(i%rows);
                bool changed = prefs.Keyboard[key] != KeyMap.Standard[key];
                bool hot = ui.Area(left,top,478,39,new ActionKey(ActionId.CaptureKey,i),open);
                bool active = key == changeKey;
                ui.Fill(left,top,478,39,hot || active ? Hover : changed ? Active : i%2 == 0 ? Glass : Fade(Glass,.49f),6);
                if (hot || active) ui.Border(left,top,478,39,Honey,1,6);
                if (changed) ui.Fill(left+3,top+9,3,21,Sea);
                ui.Left(left+17,top,312,39,BindingTitle(key),17,hot || active ? Honey : changed ? Sea : Ivory,true);
                string alternate = key switch
                {
                    Bind.Dodge => "Ctrl", Bind.View => "F5", Bind.Inventory => "Tab", _ => null
                };
                if (alternate != null) ui.Right(left+312,top,92,39,alternate+"   /",15,Muted);
                ui.Key(left+439,top+20,Hot(key),45,28,hot || active || changed);
            }
            ui.Para(x+34,y+592,928,33,
                T("固定键    Shift 冲刺    空格跳跃    1–9 选择    F1 手册    F2 拍照    Esc 返回    方向键及回车操作菜单",
                  "Fixed   ·   Shift sprint     Space jump     1–9 select     F1 guide     F2 photo     Esc back     Arrows and Enter for menus"),
                15,Muted);
            bool custom = prefs.Keyboard != KeyMap.Standard;
            ui.Button(x+32,y+h-73,232,45,T("恢复默认键位","Restore defaults"),ActionId.ResetKeys,false,Icon.None,open && custom);
            ui.Mid(ui.X-208,y+h-73,416,45,T("字母对应美式键盘的按键位置","Letters refer to US keyboard positions."),15,Muted);
            ui.Button(x+w-228,y+h-73,196,45,T("完成","Done"),ActionId.Back,true,Icon.None,open);
            if (!open) BindingDialog();
        }

        private void BindingDialog()
        {
            const float w = 594, h = 277;
            float x = ui.X-w/2, y = ui.Y-h/2;
            Dim();
            ui.Sheet(x,y,w,h);
            string title = confirmLayout ? T("恢复默认键位？","Restore default keys?") :
                Listening ? BindingTitle(changeKey) : T("交换两项按键？","Swap these keys?");
            ui.Mid(x+18,y+24,w-36,44,title,23,Pale,true);
            if (Listening)
            {
                ui.Key(ui.X,y+109,Hot(changeKey),68,49,true);
                string note = rejectedLetter ? T("只能选择 A 至 Z。按 Esc 取消。","Use a letter from A to Z. Esc cancels.") :
                    T("按下新的字母键   ·   Esc 取消","Press a new letter   ·   Esc to cancel");
                ui.Mid(x+20,y+142,w-40,38,note,18,rejectedLetter ? Sunset : Sea,true);
                ui.Button(ui.X-97,y+h-76,194,47,T("取消","Cancel"),ActionId.CancelBinding);
                return;
            }
            if (confirmLayout)
                ui.Para(x+68,y+95,w-136,77,T("这会恢复所有字母键的默认用途。其余设置和岛屿进度都会保留。",
                    "This resets every letter key. Your other settings and island progress will be kept."),18,Pearl);
            else
            {
                var other = prefs.Keyboard.Owner(swapKey);
                void Preview(Bind a, Bind b, float row)
                {
                    ui.Left(x+57,row,313,43,BindingTitle(a),17,Ivory,true);
                    ui.Key(x+402,row+21,Hot(a),42,31);
                    ui.IconAt(Icon.Chevron,x+457,row+21,17,Sea);
                    ui.Key(x+511,row+21,Hot(b),42,31,true);
                }
                Preview(changeKey,other,y+78);
                Preview(other,changeKey,y+128);
            }
            ui.Button(x+54,y+h-76,220,47,T("取消","Cancel"),ActionId.CancelBinding);
            ui.Button(x+w-274,y+h-76,220,47,confirmLayout ? T("恢复默认","Reset") : T("交换按键","Swap keys"),
                confirmLayout ? ActionId.ConfirmKeys : ActionId.SwapKeys,true);
        }
    }
}
