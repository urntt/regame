using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private const float StudyWidth = 335;
        private float StudyHalfWidth => ui.X-StudyWidth-30;

        private void Manual()
        {
            if (table == null) Dim();
            else
            {
                ui.FromLeft(0,0,ui.W*.37f,ui.H,Fade(Navy,.62f));
                ui.FromRight(ui.W*.63f,0,ui.W*.37f,ui.H,Fade(Navy,.62f));
                ui.FromBottom(0,ui.H-146,ui.W,146,Fade(Navy,.93f));
            }
            const float w = 1190;
            float x = ui.X-w/2;
            ui.Sheet(x,20,w,80);
            ui.IconAt(Icon.Book,x+45,60,43);
            ui.Left(x+75,33,182,52,T("旅行手册","Field guide"),23,Ivory,true);
            void TabButton(Lesson topic, string label)
            {
                int index = (int)topic;
                float left = x+242+index*173;
                bool active = topic == ActiveLesson;
                bool hot = ui.Area(left,36,163,48,new ActionKey(ActionId.GuidePage,index));
                ui.Fill(left,36,163,48,hot ? Hover : active ? Active : Glass,7);
                ui.Border(left,36,163,48,active || hot ? Honey : Divider,1,7);
                ui.Key(left+22,60,(index+1).ToString(),25,26,active);
                ui.Mid(left+38,36,121,48,label,17,active ? Pale : Pearl,true);
            }
            TabButton(Lesson.Keys,T("操作","Controls"));
            TabButton(Lesson.Gathering,T("采集","Gather"));
            TabButton(Lesson.Cabin,T("小屋","Cabin"));
            TabButton(Lesson.Workshop,T("工坊","Workshop"));
            TabButton(Lesson.Combat,T("闪避练习","Dodge drill"));
            CloseButton(x+w-61,40);
            if (table == null) { KeyReference(); return; }

            float y = ui.Y-248;
            string rotation = Hot(Bind.Left)+" / "+Hot(Bind.Right);
            ui.Mid(ui.X-274,111,548,33,T("自由练习，不消耗物品","Practice freely. No supplies used."),16,Pearl,true,true);
            if (table.Topic == Lesson.Combat) DrillGuide(y);
            else
            {
                ModelChoices(y);
                ModelDetails(ui.W-StudyWidth-22,y);
                ui.Mid(ui.X-277,ui.H-105,554,41,T($"{rotation}  旋转模型     ·     滚轮  切换     ·     F1  返回",
                    $"{rotation}  Rotate     /     Scroll  Select     /     F1  Back"),17,Ivory,true,true);
            }
        }

        private void ModelChoices(float y)
        {
            const float left = 22, w = StudyWidth;
            ui.Sheet(left,y,w,498);
            bool gather = table.Topic == Lesson.Gathering;
            bool house = table.Topic == Lesson.Cabin;
            string title = gather ? T("认一认资源","Field samples") : house ? T("按图搭屋","Cabin plan") :
                T("工坊设施","Facilities");
            ui.Left(left+24,y+12,w-104,44,title,22,Honey,true);
            ui.Right(left+w-87,y+12,63,44,$"{table.Index+1} / {table.Choices}",17,Muted,true);
            float step = 411f/table.Choices;
            for (int i = 0; i < table.Choices; i++)
            {
                float top = y+66+i*step, height = step-7, mid = top+height/2;
                bool hot = ui.Area(left+18,top,w-36,height,new ActionKey(ActionId.StudyItem,i));
                bool active = i == table.Index;
                ui.Fill(left+18,top,w-36,height,hot ? Hover : active ? Active : Glass,6);
                if (active || hot) ui.Border(left+18,top,w-36,height,hot ? Pale : Edge,1,6);
                var piece = gather ? default : house ? StudyTable.House.Plan.Step(i).Kind : StudyTable.Equipment[i];
                var kind = gather ? StudyTable.Materials[i] : default;
                ui.IconAt(gather ? (Icon)kind : PartIcon(piece),left+50,mid,house ? 39 : 45);
                string text = gather ? NameOf(kind) : NameOf(piece);
                if (house) text = $"0{i+1}    "+text;
                ui.Left(left+82,top,w-149,height,text,17,active ? Pale : Ivory,true);
                if (house && i <= table.Index) ui.IconAt(Icon.Check,left+w-49,mid,22,Sea);
                else if (!house && active) ui.IconAt(Icon.Chevron,left+w-48,mid,20,Honey);
            }
        }

        private void ModelDetails(float x, float y)
        {
            const float w = StudyWidth;
            ui.Sheet(x,y,w,498);
            x += 24;
            const float space = w-48;
            void Title(string title, string subtitle)
            {
                ui.Left(x,y+12,space,41,title,22,Honey,true);
                ui.Left(x,y+54,space,26,subtitle,16,Sea,true);
                ui.Fill(x,y+92,space,1,Divider);
            }
            void Bill(float top, string label, IReadOnlyList<Cost> costs)
            {
                ui.Left(x,y+top,space,25,label,15,Muted,true);
                float step = space/costs.Count;
                for (int i = 0; i < costs.Count; i++)
                {
                    float at = x+step*i;
                    ui.IconAt((Icon)costs[i].Item,at+18,y+top+46,34);
                    ui.Left(at+44,y+top+28,step-44,37,"×"+costs[i].Count,17,Pale,true);
                }
            }
            void Action(string label) => ui.Button(x,y+426,space,45,label+"    /    "+Hot(Bind.Use),ActionId.StudyAction,true);
            if (table.Topic == Lesson.Gathering)
            {
                Site sample = table.Resource;
                bool home = sample.Kind is not (Item.Iron or Item.Crystal);
                Title(NameOf(sample.Kind),NameOf(home ? Region.Home : Region.Wilds));
                ui.Para(x,y+111,space,95,SampleHint(sample.Kind),17,Ivory);
                ui.IconAt(sample.Tool == Tool.Axe ? Icon.Axe : Icon.Pick,x+19,y+236,39);
                ui.Left(x+49,y+216,space-50,41,sample.Tool == Tool.Axe ?
                    T("自动换斧头","Auto-select axe") : T("自动换矿镐","Auto-select pick"),17,Muted,true);
                ui.IconAt((Icon)sample.Kind,x+19,y+287,39);
                ui.Left(x+49,y+267,space-49,41,T($"每次采完   +{table.Quantity}",$"Yield per site    +{table.Quantity}"),18,Pale,true);
                ui.Fill(x,y+329,space,1,Divider);
                float amount = sample.Available ? 1-(float)sample.Remaining/sample.Hits : 1;
                ui.Left(x,y+345,space,35,sample.Available ? T("按住直到采完","Hold until complete") :
                    T("练习完成，可再次尝试","Complete. Try again anytime."),16,sample.Available ? Pearl : Sea,true);
                ui.Bar(x,y+390,space,8,amount,Sea);
                Action(sample.Available ? T("按住采集","Hold to gather") : T("再试一次","Try again"));
                return;
            }

            bool house = table.Topic == Lesson.Cabin;
            var piece = house ? StudyTable.House.Plan.Step(table.Index).Kind : StudyTable.Equipment[table.Index];
            bool helper = Rules.Helper(piece);
            string build = Hot(Bind.Build);
            Title(NameOf(piece),house ? T($"{build} 建造   ·   {Hot(Bind.Assist)} 小屋图纸",$"{build}  Build    /    {Hot(Bind.Assist)}  Cabin plan") :
                (piece >= Piece.Bed ? $"{build}   →   {Hot(Bind.Tools)}   →   " : $"{build}   →   ")+PartSlot(piece));
            ui.Para(x,y+107,space,96,house ? StudyStep(table.Index) : FacilityHelp(piece),17,Ivory);
            Bill(203,T("这件的材料","Part cost"),Rules.BuildCost(piece));
            if (house) Bill(277,T("整间小屋共需","Entire cabin"),StudyTable.House.Materials);
            else if (helper)
            {
                ui.IconAt((Icon)Rules.Product(piece),x+20,y+308,36);
                ui.Left(x+48,y+271,space-48,35,T($"等级 {table.Rank}    ·    每 {Rules.Interval(table.Rank)} 秒 1 份",
                    $"Lv. {table.Rank}    /    1 per {Rules.Interval(table.Rank)} s"),17,Sea,true);
                ui.Left(x+48,y+307,space-48,29,T($"最多存放 {Rules.Capacity(table.Rank)} 份",$"Capacity   {Rules.Capacity(table.Rank)}"),16,Pearl);
            }
            else ui.Para(x,y+281,space,71,BuildingTip(piece),16,Muted);
            ui.Button(x,y+363,space,43,T("配色    ","Finish    ")+NameOf(table.Style)+"    /    "+Hot(Bind.Style),ActionId.StudyFinish);
            if (house) Action(table.Index == CabinPlan.Steps-1 ? T("从头看","Start over") : T("放置下一件","Add next part"));
            else if (helper) Action(T("预览下一级","Cycle rank"));
            else ui.Mid(x,y+427,space,45,T("滚轮切换其他设施","Scroll to see more facilities"),16,Pearl);
        }

        private string SampleHint(Item item) => item switch
        {
            Item.Wood => T("靠近树干，瞄准后按住左键。做工作台和盖小屋都需要杉木。",
                "Aim at a tree trunk and hold LMB. Timber goes into cabins, workbenches and foresters."),
            Item.Stone => T("找灰色的岩石。先用青石和杉木搭工作台，再选一块空地盖房。",
                "Look for grey boulders. Use stone and timber for your bench, then find a clear plot for a cabin."),
            Item.Berry => T($"找矮灌木上的红果。受伤时按 {Hot(Bind.Food)} 快速恢复，也能在工作台酿成药剂。",
                $"Look for red fruit on low bushes. Use {Hot(Bind.Food)} to heal or brew tonics at a workbench."),
            Item.Iron => T($"在林地入口两侧找橙色矿脉。亲手采矿可以解锁铁剑，在杂货店买矿只会增加库存。",
                "Mine orange veins near the Wilds entrance to unlock iron gear. Shop purchases supply materials only."),
            _ => T($"沿着林地两侧找紫色晶簇，按 {Hot(Bind.Atlas)} 可标记矿点。鸣风装备需要鸣晶。",
                $"Search both flanks of the Wilds for violet clusters. Mark a vein with {Hot(Bind.Atlas)}. Wind gear uses crystals.")
        };

        private string StudyStep(int index) => index switch
        {
            0 => T($"先离开中央小路。空地要能放下地基，门前再留一格。按 {Hot(Bind.Rotate)} 转向，左键确认选址。",
                $"Choose a plot off the path. Leave one free in front for steps. Turn with {Hot(Bind.Rotate)}. Click to lock the site."),
            1 => T($"小图上的金色台阶指向门外。离开建造后按 {Hot(Bind.Use)} 开门。",
                $"The gold steps on the plan point out of the door. Use {Hot(Bind.Use)} to open it after leaving build mode."),
            CabinPlan.StairIndex => T("台阶朝门外延伸。摆不下时检查门外的一格，看看是否被其他建筑占用。",
                "Steps extend out from the door. If they overlap another structure, check the plot in front."),
            6 => T($"屋顶盖好了。按 {Hot(Bind.Build)} 离开建造，走上台阶，瞄准门按 {Hot(Bind.Use)}。屋里可以放床或箱子。",
                $"Press {Hot(Bind.Build)} to leave build mode. Walk up the steps and press {Hot(Bind.Use)} at the door. Put a bed or chest inside."),
            _ => T($"左键逐件立墙。缺料时按 {Hot(Bind.Track)} 追踪，集齐后回到附近按 {Hot(Bind.Build)} 续建。",
                $"Click to add each wall. Use {Hot(Bind.Track)} to track supplies. Return to the site and press {Hot(Bind.Build)} to continue.")
        };

        private string FacilityHelp(Piece piece)
        {
            if (Rules.Helper(piece))
            {
                var target = Rules.Unlock(piece);
                return T($"收集 {NameOf(target.Item)} ×{target.Count} 解锁。靠近助手按 {Hot(Bind.Use)} 领取和升级。满仓后暂停生产。",
                    $"Collect {NameOf(target.Item)} ×{target.Count} to unlock. Press {Hot(Bind.Use)} to collect or upgrade. Production stops when full.");
            }
            return piece switch
            {
                Piece.Bench => T($"先在空地上放一台。退出建造，靠近后按 {Hot(Bind.Use)}，选择配方。缺料时按 {Hot(Bind.Track)} 追踪。",
                    $"Place one on open ground. Leave build mode and press {Hot(Bind.Use)} at the bench. Select a recipe and press {Hot(Bind.Track)} to track it."),
                Piece.Chest => T($"在工作台选中配方按 {Hot(Bind.Track)} 追踪。回到箱子旁，可一次取出所缺材料。",
                    $"Press {Hot(Bind.Track)} to track a recipe at a bench. At a chest, withdraw the missing ingredients together."),
                _ => T("首次拿到星核后解锁。适合几台助手相隔较远时使用。",
                    "Unlock this with your first star heart. It saves walking when helpers are far apart.")
            };
        }
    }
}
