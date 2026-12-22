using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void SiteMap(CabinPlan sitePlan)
        {
            const float x = 25, y = 239, size = 36;
            Vector2 mid = new Vector2(x+114,y+95);
            var entry = sitePlan.Step(CabinPlan.StairIndex);
            Color front = blueprint.Layout == Result.Ok ? Honey : Sunset;
            var direction = new Vector2(entry.Dx,-entry.Dz);
            string name = entry.Face switch
            {
                0 => T("北","North"), 1 => T("东","East"),
                2 => T("南","South"), _ => T("西","West")
            };
            ui.Fill(x,y,229,184,ShadeColor,9);
            ui.Mid(x+6,y+4,217,29,T("入口朝","Entrance   ·   ")+name,17,front,true);
            for (int i = -2; i <= 2; i++)
            for (int j = -1; j <= 1; j++)
            {
                bool empty = Construction.InBounds(entry.X+i,entry.Z-j);
                ui.Fill(mid.x+size*(i-.5f)+1,mid.y+size*(j-.5f)+1,size-2,size-2,
                    empty ? Glass : C(0x0a1019,150),3);
            }
            ui.Mid(x+11,y+43,23,18,"N",12,Pearl,true);
            ui.Line(x+22,y+79,x+22,y+64,Pearl);
            ui.Diamond(x+22,y+66,3,Pearl);
            var style = Cabin.For(finish);
            ui.Fill(mid.x-17,mid.y-17,34,34,style.Tile,3);
            ui.Border(mid.x-17,mid.y-17,34,34,style.Wall,2,3);
            bool ns = entry.Dz != 0;
            for (int i = 0; i < 5; i++)
            {
                var p = mid+direction*(16+i*6);
                float w = i == 0 ? 22 : 18-i;
                float h = i == 0 ? 6 : 4;
                if (!ns) (w,h) = (h,w);
                ui.Fill(p.x-w*.5f,p.y-h*.5f,w,h,front,1);
            }
            ui.Diamond(mid.x,mid.y,5,style.Wall);
            var delta = hero.Position-Building.Foundation(entry.X,entry.Z);
            var player = new Vector2(delta.x,-delta.z)*(size/Rules.Tile);
            player /= Mathf.Max(1,Mathf.Max(Mathf.Abs(player.x)/80,Mathf.Abs(player.y)/51));
            player += mid;
            var look = new Vector2(hero.Facing.x,-hero.Facing.z);
            ui.Fill(player.x-7,player.y-7,14,14,Navy,7);
            ui.Fill(player.x-5,player.y-5,10,10,Sea,5);
            ui.Line(player.x,player.y,player.x+look.x*10,player.y+look.y*10,Sea,3);
            ui.Mid(x+8,y+153,213,25,hero.Third ? T($"{Hot(Bind.View)}   第一人称",$"{Hot(Bind.View)}   First person") :
                T($"{Hot(Bind.View)}  看全屋   ·   或向后退",$"{Hot(Bind.View)}   Wider view or step back"),15,Pearl,true);
        }

        private void BlueprintHud()
        {
            var guide = blueprint;
            SiteMap(guide.Plan);
            float x = ui.W-352;
            ui.Fill(x,23,330,194,ShadeColor,12);
            ui.IconAt(Icon.Home,x+31,54,31);
            ui.Left(x+57,32,178,40,T("小屋图纸","Cabin plan"),21,Honey,true);
            ui.Right(x+218,32,90,40,$"{guide.Installed} / {CabinPlan.Steps}",18,Pale,true);
            ui.Bar(x+21,80,288,7,guide.Installed/(float)CabinPlan.Steps,Sea);
            ui.Left(x+23,96,288,26,fixedPlot ? T($"选址已固定   ·   {Hot(Bind.View)}  切换视角",$"Site locked   /   {Hot(Bind.View)}   Change view") :
                T($"左键  逐件放置    ·    {Hot(Bind.Rotate)}  旋转",$"LMB   Place one    /    {Hot(Bind.Rotate)}   Turn"),17,Ivory,true);
            ui.Left(x+23,131,288,26,TrackLabel(new PlanTarget(guide.Plan))+
                T($"    ·    {Hot(Bind.Build)}  离开",$"    /    {Hot(Bind.Build)}   Leave"),16,Sea,true);
            ui.Left(x+23,164,288,33,T($"{Hot(Bind.Assist)}   返回自由建造",$"{Hot(Bind.Assist)}   Return to free building"),16,Pearl,true);
            if (fixedPlot && (!facingPlot || placement == Result.OutOfRange))
                Marker(Building.Foundation(guide.Plan.X,guide.Plan.Z)+Y(1.3f),Sea);

            float row = ui.H-98;
            for (int i = 0; i < CabinPlan.Steps; i++)
            {
                var piece = guide.Plan.Step(i);
                bool ready = guide.Includes(i);
                bool next = i == guide.NextIndex;
                float cx = ui.X+(i-(CabinPlan.Steps-1)*.5f)*100, y = row-(next ? 12 : 5);
                if (i > 0) ui.Fill(cx-56,y+43,12,2,ready ? Sea : Divider);
                ui.Fill(cx-44,y,88,87,next ? Active : ShadeColor,9);
                ui.Border(cx-44,y,88,87,next ? Honey : ready ? Sea : Divider,next ? 2 : 1,9);
                ui.IconAt(PartIcon(piece.Kind),cx,y+32,44,Fade(Color.white,ready ? .62f : 1));
                ui.Mid(cx-40,y+53,80,28,NameOf(piece.Kind),15,next ? Honey : ready ? Sea : Ivory,true);
                if (ready) ui.IconAt(Icon.Check,cx+29,y+15,21,Sea);
                else ui.Mid(cx-42,y+2,25,22,(i+1).ToString(),14,next ? Honey : Pearl,true);
            }
            if (!guide.Complete)
            {
                ui.Fill(ui.X-236,row-86,472,54,ShadeColor,9);
                ui.Left(ui.X-216,row-86,201,54,T("整间小屋剩余用料","Remaining materials"),17,Ivory,true);
                for (int i = 0; i < guide.Materials.Count; i++)
                {
                    var cost = guide.Materials[i];
                    float left = ui.X+219-(guide.Materials.Count-i)*111;
                    ui.IconAt((Icon)cost.Item,left+13,row-59,30);
                    int have = game.Bag(cost.Item);
                    ui.Left(left+35,row-86,72,54,$"{have}/{cost.Count}",17,have >= cost.Count ? Sea : Sunset,true);
                }
            }
            ui.Mid(ui.X-412,row-132,824,38,PlanAdvice(),18,placement == Result.Ok ? Ivory : Pale,true,true);
        }
    }
}
