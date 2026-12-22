using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void FacilityPrompt(Building house)
        {
            var info = game.Lookup(house.Id);
            if (!info.HasValue) return;
            var s = info.Value;
            string action = s.Kind switch
            {
                Piece.Door => s.Open ? T("关门","Close") : T("开门","Open"),
                Piece.Bench => T("制作","Craft"),
                Piece.Chest => T("存取","Storage"),
                Piece.Bed => T("休息","Rest"),
                Piece.Relay => T("查看全岛产物","View all output"),
                _ => $"{s.Stored} / {Rules.Capacity(s.Rank)}"
            };
            Prompt(NameOf(s.Kind),action,Hot(Bind.Use),PartIcon(s.Kind));
        }

        private string BuildingTip(Piece id) => id switch
        {
            Piece.Floor => T("小路两侧可建造，原有植物与岩石会暂时隐藏。","Build beside the path. Natural resources move out of the way."),
            Piece.Wall => T($"瞄准地基，{Hot(Bind.Rotate)} 切换所在的一边。",$"Aim at a foundation. {Hot(Bind.Rotate)} cycles its four edges."),
            Piece.Door => T($"建好后离开建造模式，按 {Hot(Bind.Use)} 开门。",$"Leave build mode and press {Hot(Bind.Use)} to open."),
            Piece.Roof => T("需要地基和至少一面墙或一扇门。","Needs a foundation and a wall or door."),
            Piece.Stairs => T("从地基向外延伸，前方需要空地。","Stairs lead out from a foundation into a free plot."),
            Piece.Bench => T("制作装备与药剂，可直接放在草地上。","Craft gear and tonics. Can stand on bare ground."),
            Piece.Chest => T("同一座岛的所有箱子共享仓库。","All chests on this island share one inventory."),
            Piece.Lantern => T("入夜后点亮，照亮周围的草地与家园。","Lights up your home and garden after dark."),
            Piece.Bed => T($"离开建造后按 {Hot(Bind.Use)} 休息，选择醒来时的天色。",$"Exit build mode and press {Hot(Bind.Use)} to rest or change the time of day."),
            Piece.Relay => T("一处领取全岛助手产物，拆除时退还星核。","Collect from every helper here. Dismantle to recover the heart."),
            Piece.Railing => T("沿地基边缘铺设。栏杆不能支撑屋顶。","Fits on a foundation edge. Cannot support a roof."),
            Piece.Gardener => T("种植红莓，用来恢复生命或酿造药剂。","Grows sunberries for food and tonics."),
            _ => T("离线也会工作，库存满时暂停。","Works while you are away. Pauses when full.")
        };

        private void PaintSwatches()
        {
            ui.Fill(25,153,229,75,ShadeColor,9);
            ui.Key(51,176,Hot(Bind.Style),26,24);
            ui.Left(77,155,165,41,T("配色   ","Finish   ")+NameOf(finish),16,Pale,true);
            for (int i = 0; i < Rules.Finishes.Count; i++)
            {
                float left = 42+52*i;
                Cabin style = Cabin.For((Finish)i);
                ui.Fill(left,199,14,15,style.Tile,2);
                ui.Fill(left+14,199,11,15,style.Wall);
                ui.Fill(left+25,199,13,15,style.Trim,2);
                if (i == (int)finish) ui.Border(left-4,195,46,23,Honey,2,4);
            }
        }

        private void BuildingHud()
        {
            float bottom = ui.H;
            ui.FromBottom(0,bottom-225,ui.W,225,C(0x051627,220));
            PaintSwatches();
            if (blueprint != null) { BlueprintHud(); return; }
            ui.FromRight(ui.W-420,15,420,231,ShadeColor);
            ui.Right(ui.W-398,27,366,36,Furnishing ? T("家居与庭院   2 / 2","Furnishings   2 / 2") :
                T("家园建造   1 / 2","Building   1 / 2"),22,Honey,true,true);
            ui.Right(ui.W-348,68,316,30,T($"左键  放置    ·    {Hot(Bind.Rotate)}  旋转",$"LMB   Place    /    {Hot(Bind.Rotate)}   Rotate"),17,Ivory,true,true);
            ui.Right(ui.W-348,102,316,30,T($"长按 {Hot(Bind.Remove)}  回收    ·    {Hot(Bind.Build)}  离开",$"Hold {Hot(Bind.Remove)}   Dismantle    /    {Hot(Bind.Build)}   Leave"),17,Ivory,true,true);
            ui.Right(ui.W-406,137,374,27,T("数字键或滚轮选构件","Number keys / scroll")+"    ·    "+
                TrackLabel(new PlanTarget(part)),15,Pearl,false,true);
            ui.Right(ui.W-378,170,346,29,Furnishing ? T($"{Hot(Bind.Tools)}   切换到建造栏",$"{Hot(Bind.Tools)}   Switch to building") :
                T($"{Hot(Bind.Tools)}   切换到家居与庭院",$"{Hot(Bind.Tools)}   Switch to furnishings"),17,Sea,true,true);
            ui.Right(ui.W-378,201,346,29,T($"{Hot(Bind.Assist)}   小屋图纸",$"{Hot(Bind.Assist)}   Cabin plan"),17,Honey,true,true);

            float y = bottom-97;
            float step = 95;
            for (int i = 0; i < PageParts; i++)
            {
                float cx = ui.X + (i-(PageParts-1)*.5f)*step;
                var kind = (Piece)(FirstPart+i);
                bool selected = part == kind;
                bool locked = !game.Discovered(Rules.Unlock(kind));
                float top = selected ? y-14 : y-7;
                ui.Fill(cx-44,top,88,88,selected ? Active : ShadeColor,8);
                ui.Border(cx-44,top,88,88,selected ? Honey : Divider,selected ? 2 : 1,8);
                ui.IconAt(PartIcon(kind),cx,top+32,46,Fade(Color.white,locked ? .43f : 1));
                ui.Mid(cx-40,top+55,80,28,NameOf(kind),14,selected ? Honey : locked ? Muted : Ivory,true);
                ui.Key(cx-30,top+10,(i+1).ToString(),22,21,selected);
                if (locked) ui.IconAt(Icon.Lock,cx+29,top+14,16,Muted);
            }
            var costs = Rules.BuildCost(part);
            ui.Fill(ui.X-245,y-83,490,51,ShadeColor,9);
            ui.IconAt(PartIcon(part),ui.X-211,y-58,38);
            ui.Left(ui.X-182,y-83,116,51,NameOf(part),18,Ivory,true);
            for (int i = 0; i < costs.Count; i++)
            {
                Cost cost = costs[i];
                int have = game.Bag(cost.Item);
                float left = ui.X+237-(costs.Count-i)*100;
                ui.IconAt((Icon)cost.Item,left+14,y-58,28);
                ui.Left(left+34,y-83,63,51,$"{have}/{cost.Count}",16,have < cost.Count ? Sunset : Sea,true);
            }
            string hint = placement == Result.Locked ? T("需要累计收集  ","Gather first   ")+
                Progress(Rules.Unlock(part).Item,Rules.Unlock(part).Count) :
                placement != Result.Ok ? Reason(placement) : BuildingTip(part);
            ui.Mid(ui.X-400,y-127,800,35,hint,18,placement == Result.Ok ? Ivory : Pale,true,true);

            if (targeted != null)
            {
                string text = NameOf(targeted.Kind)+"   ·   "+NameOf(targeted.Style) +
                    T($"      {Hot(Bind.Use)} 上色     长按 {Hot(Bind.Remove)} 回收",$"      {Hot(Bind.Use)} Paint     Hold {Hot(Bind.Remove)} to remove");
                ui.Fill(ui.X-214,ui.Y+66,428,41,ShadeColor,8);
                ui.Mid(ui.X-204,ui.Y+66,408,41,text,16,Pale,true);
                if (salvageProgress > 0) ui.Bar(ui.X-209,ui.Y+111,418,9,salvageProgress/DismantleTime,Sunset);
            }
        }
    }
}
