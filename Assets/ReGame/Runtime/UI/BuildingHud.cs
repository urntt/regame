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
                _ => $"{s.Stored} / {Rules.Capacity(s.Rank)}"
            };
            Prompt(NameOf(s.Kind),action,"E",PartIcon(s.Kind));
        }

        private string BuildingTip(Piece id) => id switch
        {
            Piece.Floor => T("小路两侧可建造，原有植物与岩石会暂时隐藏。","Build beside the path. Natural resources move out of the way."),
            Piece.Wall => T("瞄准地基，R 切换所在的一边。","Aim at a foundation. R cycles its four edges."),
            Piece.Door => T("建好后离开建造模式，按 E 开门。","Leave build mode and press E to open."),
            Piece.Roof => T("需要地基和至少一面墙或一扇门。","Needs a foundation and a wall or door."),
            Piece.Stairs => T("从地基向外延伸，前方需要空地。","Stairs lead out from a foundation into a free plot."),
            Piece.Bench => T("制作装备与药剂，可直接放在草地上。","Craft gear and tonics. Can stand on bare ground."),
            Piece.Chest => T("同一座岛的所有箱子共享仓库。","All chests on this island share one inventory."),
            _ => T("离线也会工作，库存满时暂停。","Works while you are away. Pauses when full.")
        };

        private void BuildingHud()
        {
            float bottom = ui.H;
            ui.FromBottom(0,bottom-225,ui.W,225,C(0x051627,220));
            ui.FromRight(ui.W-420,15,420,166,ShadeColor);
            ui.Right(ui.W-344,27,312,36,T("家园建造","Build mode"),22,Honey,true,true);
            ui.Right(ui.W-348,68,316,30,T("左键  放置    ·    R  旋转","LMB   Place    /    R   Rotate"),17,Ivory,true,true);
            ui.Right(ui.W-348,102,316,30,T("长按 X  回收    ·    B  离开","Hold X   Dismantle    /    B   Leave"),17,Ivory,true,true);
            ui.Right(ui.W-406,137,374,27,T("数字键或滚轮选构件","Number keys / scroll")+"    ·    "+
                TrackLabel(new PlanTarget(part)),15,Pearl,false,true);

            float y = bottom-97;
            float step = 95;
            for (int i = 0; i < Rules.Pieces.Count; i++)
            {
                float cx = ui.X + (i-4)*step;
                var kind = (Piece)i;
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
                string text = T("长按 X 拆除  ","Hold X to remove   ") + NameOf(targeted.Kind);
                ui.Fill(ui.X-148,ui.Y+78,296,41,ShadeColor,8);
                ui.Mid(ui.X-138,ui.Y+78,276,41,text,16,Pale,true);
                if (salvageProgress > 0) ui.Bar(ui.X-143,ui.Y+123,286,9,salvageProgress/DismantleTime,Sunset);
            }
        }
    }
}
