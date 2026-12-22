using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void TideHud()
        {
            var trip = game.Tide;
            if (trip == null) return;
            float x = ui.W-358;
            bool choose = trip.Stage == TideStage.Choose;
            string title = choose ? trip.Depth == TideRun.Blessings ? T("前往龙巢","The lair awaits") :
                T("选择一道门","Choose a gate") : ChamberName(trip.Room);
            string info = choose ? T($"{Hot(Bind.Atlas)}   查看路线和祝福",$"{Hot(Bind.Atlas)}   View routes and blessings") :
                T("剩余   ","Foes   ")+trip.Remaining + "    ·    "+VaultTime(trip.Time);
            ui.FromRight(x-26,17,384,trip.RequiresSeals ? 157 : 113,ShadeColor);
            ui.Right(x,24,322,34,title,20,Pale,true,true);
            ui.Right(x,61,322,26,info,16,Sea,true,true);
            if (choose)
            {
                void Door(bool right)
                {
                    var room = trip.Option(right);
                    if (forgeDoor == room) return;
                    var p = level.Forge.Target(room);
                    var view = eyes.WorldToViewportPoint(p+Y(3.82f));
                    if (view.z <= 0 || view.x < .12f || view.x > .88f || view.y < .21f || view.y > .862f)
                    {
                        Marker(p,room == TideRoom.Nest || right ? Honey : Sea,ChamberIcon(room));
                        return;
                    }
                    float cx = view.x*ui.W, cy = (1-view.y)*ui.H;
                    ui.Fill(cx-109,cy-26,218,48,ShadeColor,8);
                    ui.IconAt(ChamberIcon(room),cx-82,cy-2,33);
                    ui.Mid(cx-67,cy-26,171,48,ChamberName(room),17,room == TideRoom.Nest || right ? Honey : Sea,true);
                }
                Door(false);
                if (trip.Depth < TideRun.Blessings) Door(true);
            }
            else if (trip.RequiresSeals)
            {
                ui.Right(x-26,93,348,33,T("站上蓝色符板   ","Stand on seals   ")+$"{trip.Activated} / {TideRun.Seals}",17,Ice,true,true);
                if (trip.ChargingIndex >= 0) ui.Bar(x+102,131,218,8,trip.SealCharge,Sea);
                if (trip.Remaining == 0)
                    for (int i = 0; i < TideRun.Seals; i++)
                        if (!trip.Charged(i)) Marker(V(TideRun.PlateX(i),2.39f,TideRun.PlateZ(i)),Sea);
            }
            var trap = encounter.Trap;
            if (!trap.Charging) return;
            var pos = hero.Position;
            bool safe = !trap.Pending.Covers(pos.x,pos.z);
            string danger = trap.Pending.Shape switch
            {
                HazardShape.Channels => T("水闸","Sluice"),
                HazardShape.Surge => T("潮汐","Surge"),
                HazardShape.Vents => T("喷口","Vents"),
                _ => T("雷区","Lightning")
            };
            float y = ui.H-235;
            string call = safe ? T("安全区","Safe") : T("离开橙色区域","Leave orange");
            var color = safe ? Sea : Honey;
            ui.Fill(ui.X-151,y,302,51,safe ? ShadeColor : C(0x592d22,232),9);
            ui.Border(ui.X-151,y,302,51,color,1,9);
            ui.Mid(ui.X-137,y,274,34,danger+"    ·    "+call,17,color,true);
            ui.Bar(ui.X-135,y+35,270,7,trap.Charge,color);
        }

        private void TideRewards(float x, float y, float w)
        {
            var trip = game.Tide;
            var combo = BoonTitle(trip.First.Value)+"   +   "+BoonTitle(trip.Second.Value);
            string record = personalBest ? T("路线新纪录","Route record!") :
                T("最快   ","Best   ")+VaultTime(game.TideBest(trip.Route));
            ui.Mid(x+30,y+224,w-60,33,combo,19,Sea,true);
            ui.Mid(x+30,y+264,w-60,39,VaultTime(trip.Time)+"   ·   "+record,20,Pale,true);
            bool first = game.Defeated(Beast.Leviathan) == 1;
            void Reward(float offset, Icon icon, string label)
            {
                ui.IconAt(icon,ui.X+offset,y+344,58);
                ui.Mid(ui.X+offset-94,y+381,188,33,label,17,Ivory,true);
            }
            Reward(first ? -166 : -85,Icon.Heart,NameOf(Item.Heart)+"  ×"+TideRun.Hearts);
            Reward(first ? 0 : 85,Icon.Coin,"+"+TideRun.Coins);
            if (first) Reward(166,Icon.Breath,BoonTitle(TideRoom.Nest));
            ui.Mid(x+24,y+419,w-48,37,first ? T($"已解锁龙息，按 {Hot(Bind.Technique)} 切换武技。",$"Dragon breath unlocked. Switch arts with {Hot(Bind.Technique)}.") :
                T("下一次远征可以选择不同的祝福组合。","Try another pair of blessings on your next run."),17,Pearl);
        }
    }
}
