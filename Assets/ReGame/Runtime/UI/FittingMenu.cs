using ReGame.Core;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private static Icon GearIcon(Gear gear, int tier) => gear == Gear.Blade
            ? tier switch { 0 => Icon.TrainingBlade, 1 => Icon.Sword, 2 => Icon.WindBlade, _ => Icon.SunBlade }
            : tier switch { 0 => Icon.Armor, 1 => Icon.Mail, 2 => Icon.Mantle, _ => Icon.Dawnplate };

        private void FittingButton(float x, float y) =>
            ui.Button(x,y,168,42,T("3D 试穿","Try on in 3D"),ActionId.Fitting,false,Icon.Armor);

        private void FittingMenu()
        {
            const float w = 343, h = 642;
            float left = 24, y = ui.Y-h/2;
            float right = ui.W-w-left;
            ui.FromLeft(0,0,ui.W*.42f,ui.H,Fade(Navy,.73f));
            ui.FromRight(ui.W*.58f,0,ui.W*.42f,ui.H,Fade(Navy,.73f));
            ui.Sheet(left,y,w,h);
            ui.Sheet(right,y,w,h);
            var kit = fitting.Kit;
            ui.IconAt(Icon.Armor,left+43,y+45,42);
            ui.Left(left+76,y+12,w-102,63,T("装备试穿","Fitting room"),24,Pale,true);
            ui.Fill(left+22,y+86,w-44,1,Divider);
            SlotChoices(left+21,y+105,0,kit.Blade,T("武器","Weapon"),NameOf(Gear.Blade,kit.Blade));
            SlotChoices(left+21,y+234,1,kit.Coat,T("护甲","Armor"),NameOf(Gear.Coat,kit.Coat));
            SlotChoices(left+21,y+363,2,(int)kit.Relic,T("饰品","Relic"),NameOf(kit.Relic));
            ui.Mid(left+19,y+491,w-38,31,kit.Relic == Relic.None ? T("尚未选择饰品","No relic selected") :
                RelicPower(kit.Relic),16,Sea,true);
            ui.Mid(left+18,y+529,w-36,33,T("锁定的装备也能试穿","Locked equipment can be previewed"),15,Muted);
            ui.Button(left+22,y+571,141,47,T($"复位   ·   {Hot(Bind.Rotate)}",$"Reset   /   {Hot(Bind.Rotate)}"),ActionId.ResetSet);
            ui.Button(left+171,y+571,150,47,T("拍照   ·   F2","Photo   /   F2"),ActionId.Portrait);

            ui.Left(right+26,y+17,230,54,T("属性对比","Compare stats"),23,Pale,true);
            CloseButton(right+w-62,y+23);
            ui.Fill(right+22,y+86,w-44,1,Divider);
            ui.Left(right+24,y+99,112,31,T("常驻效果","Base totals"),16,Muted);
            ui.Right(right+147,y+99,66,31,T("当前","Worn"),16,Muted);
            ui.Right(right+228,y+99,89,31,T("试穿","Preview"),16,Honey,true);
            var now = game.Stats;
            var then = game.Project(kit);
            void Value(int index, string label, int a, int b, string suffix = "")
            {
                float top = y+139+index*44;
                if ((index&1) == 0) ui.Fill(right+14,top,w-28,42,Glass,5);
                ui.Left(right+25,top,128,42,label,16,Pearl);
                ui.Right(right+149,top,64,42,a+suffix,18,Pearl);
                ui.Mid(right+218,top,34,42,"→",16,Muted);
                ui.Right(right+254,top,63,42,b+suffix,19,b == a ? Ivory : b > a ? Sea : Sunset,true);
            }
            Value(0,T("攻击","Attack"),now.Attack,then.Attack);
            Value(1,T("暴击率","Crit chance"),now.CritPercent,then.CritPercent,"%");
            Value(2,T("减伤","Armor"),now.Defense,then.Defense,"%");
            Value(3,T("生命上限","Max health"),now.MaxHealth,then.MaxHealth);
            Value(4,T("每秒回魔","Mana per sec"),now.ManaRate,then.ManaRate);
            Value(5,T("反击回血","Riposte heal"),now.RiposteHeal,then.RiposteHeal);
            ui.Fill(right+22,y+418,w-44,1,Divider);

            bool same = game.Worn.Equals(kit);
            PlanTarget? pin = MissingGear();
            bool ready = game.Owns(kit);
            string text = pin.HasValue ? T($"尚未制作，按 {Hot(Bind.Track)} 可追踪材料。",$"Not crafted. Press {Hot(Bind.Track)} to track supplies.") :
                !ready ? kit.Relic == Relic.Eclipse ? T("首次赢得星蚀试炼可获得。","Clear the Eclipse trial to earn this ring.") :
                    T("在星坠神殿击败守望者收集饰品。","Defeat the Warden to collect vault relics.") :
                same ? T("这就是旅人现在的装束。","You are wearing this outfit.") :
                    then.MaxHealth < hp ? T("更换后当前生命将降低至新的上限。","Health will be capped at the new maximum.") :
                    T("已拥有整套装备，可以直接换上。","You own each piece. Equip them together.");
            ui.Mid(right+22,y+437,w-44,35,pin.HasValue ? Label(pin.Value) :
                ready ? T("套装齐备","Outfit ready") : NameOf(kit.Relic),20,Pale,true);
            ui.Text(right+26,y+482,w-52,67,text,16,Pearl,UnityEngine.TextAnchor.UpperCenter,wrap:true);
            if (pin.HasValue) ui.Button(right+22,y+571,w-44,47,TrackLabel(pin.Value),ActionId.Pin,true);
            else ui.Button(right+22,y+571,w-44,47,same ? T("当前搭配","Equipped") :
                ready ? T("换上整套装备","Equip outfit") : T("尚未获得","Locked"),ActionId.ApplySet,true,enabled:ready && !same);

            ui.Mid(ui.X-233,8,466,30,T($"左右拖动旋转    ·    滚轮缩放    ·    {Hot(Bind.Assist)} 隐藏界面",
                $"Drag to rotate    /    Scroll to zoom    /    {Hot(Bind.Assist)} hides panels"),16,Pearl,true,true);
        }

        private void SlotChoices(float x, float y, int slot, int active, string title, string name)
        {
            ui.Left(x+4,y,78,34,title,16,Muted);
            ui.Right(x+87,y,209,34,name,19,Ivory,true);
            int count = slot == 2 ? (int)Relic.Eclipse+1 : Rules.MaxTier+1;
            float span = 306f/count;
            for (int i = 0; i < count; i++)
            {
                float cx = x+i*span, top = y+46, w = span-6;
                var key = slot == 0 ? ActionId.TryBlade : slot == 1 ? ActionId.TryCoat : ActionId.TryRelic;
                var part = slot == 1 ? Gear.Coat : Gear.Blade;
                bool owned = slot == 2 ? game.Has((Relic)i) : game.Owned(part) >= i;
                bool hot = ui.Area(cx,top,w,62,new ActionKey(key,i));
                bool on = i == active;
                ui.Fill(cx,top,w,62,on ? Active : hot ? Hover : Glass,6);
                ui.Border(cx,top,w,62,on ? Honey : hot ? Edge : Divider,on ? 2 : 1,6);
                var icon = slot != 2 ? GearIcon(part,i) : i == 0 ? Icon.Close : (Icon)((int)Icon.Falcon+i-1);
                ui.IconAt(icon,cx+w*.5f,top+30,slot != 2 ? 46 : i == 0 ? 21 : 38);
                if (!owned)
                {
                    ui.Fill(cx+w-22,top+40,20,20,Navy,10);
                    ui.IconAt(Icon.Lock,cx+w-12,top+49,14,Honey);
                }
            }
        }
    }
}
