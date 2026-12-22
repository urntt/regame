using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string BeaconName => T("归航灯塔","Homeward Light");

        private string OrderName(BeaconOrder order) => order.Route switch
        {
            FreightRoute.Harbor => T("晚霞港补给","Port supplies"),
            FreightRoute.Camp => T("勘探队物资","Camp stores"),
            FreightRoute.Observatory => T("星象台委托","Observatory"),
            _ => order.Stage switch
            {
                BeaconStage.Ruins => T("重建塔身","Rebuild tower"),
                BeaconStage.Tower => T("铺设栈桥","Build dock"),
                _ => T("点亮星灯","Light beacon")
            }
        };

        private string OrderNote(BeaconOrder order) => order.Route switch
        {
            FreightRoute.Harbor => T("罗茜的货架快空了。伐木、采矿和花圃助手都能帮上忙。",
                "Rosie is restocking before sunrise. Your helpers can supply the whole shipment."),
            FreightRoute.Camp => T("勘探队在拓宽矿道。带上镐，采些青石送去营地。",
                "The miners are shoring up a new shaft. Send stone and supplies to the camp."),
            FreightRoute.Observatory => T("星象台要校准一套新镜片。去鸣晶林地找找他们缺的材料。",
                "The astronomers are tuning a new lens. Bring them samples from the Chiming Wilds."),
            _ => order.Stage switch
            {
                BeaconStage.Ruins => T($"修好塔身，让货船找到风栖岛。生产助手上限提升至 {Lighthouse.HelperCapacity(BeaconStage.Tower)} 台。",
                    $"Raise the tower above the clouds. You can place up to {Lighthouse.HelperCapacity(BeaconStage.Tower)} helpers on Windrest."),
                BeaconStage.Tower => T("为货船搭建栈桥。此后可向晚霞港、勘探队与星象台交货，报酬高于普通出售。",
                    "Add a berth for the airship. Ship cargo to the port, the camp or the observatory at a premium."),
                _ => T($"用一枚星核唤醒透镜。货款升至普通售价的 {Lighthouse.PricePercent(BeaconStage.Lit)}%，交货可解锁新灯色。",
                    $"Power the lens with a star heart. Shipments pay {Lighthouse.PricePercent(BeaconStage.Lit)}% of resale value. Complete orders for new colors.")
            }
        };

        private string StageTitle => game.Beacon switch
        {
            BeaconStage.Ruins => T("云端的旧塔","Above the clouds"),
            BeaconStage.Tower => T("塔身重现","The tower rises"),
            BeaconStage.Dock => T("新航线开通","Open for freight"),
            _ => T("归航灯已点亮","The light shines again")
        };

        private void Overlook()
        {
            ui.FromTop(0,0,ui.W,175,ShadeColor);
            ui.FromBottom(0,ui.H-170,ui.W,170,ShadeColor);
            ui.Mid(ui.X-395,27,790,54,StageTitle,34,Ivory,true,true);
            ui.Rule(ui.X,96,179,Honey);
            ui.Key(62,ui.H-55,"Space",68,29);
            ui.Left(105,ui.H-74,246,38,T("拍照","Take photo"),17,Ivory,true,true);
            string effect = game.Beacon switch
            {
                BeaconStage.Ruins => T("击败星冕守望者后可以修复","Defeat the Astral Warden to begin repairs"),
                BeaconStage.Tower => T($"全岛可部署 {game.HelperCapacity} 台助手",$"Room for {game.HelperCapacity} helpers on your island"),
                BeaconStage.Dock => T("三条货运航线已开放","Three shipping routes unlocked"),
                _ => T($"航灯   ·   {NameOf(game.Signal)}    /    货款 {Lighthouse.PricePercent(game.Beacon)}%",
                    $"Signal   ·   {NameOf(game.Signal)}    /    {Lighthouse.PricePercent(game.Beacon)}% freight rate")
            };
            ui.Mid(ui.X-441,ui.H-135,882,38,effect,20,Pale,true,true);
            ui.Button(ui.X-137,ui.H-81,274,49,T($"{Hot(Bind.Use)}   返回航运簿",$"{Hot(Bind.Use)}   Back to logbook"),ActionId.Back);
        }

        private void Logbook()
        {
            const float w = 1034, h = 652;
            float x = ui.X-w/2, y = ui.Y-h/2;
            Dim();
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,BeaconName,T("航运簿   ·   交付一单后，三条航线的需求一起更新。",
                "Logbook   ·   Filling one order refreshes all three routes."),Icon.Lighthouse);
            Money(x+w-109,y+45);
            CloseButton(x+w-69,y+26);
            float row = y+111, left = x+31;
            void Choice(int index, BeaconOrder? option, Icon icon, bool available)
            {
                float top = row+index*73;
                bool selected = activeOrder.HasValue && option.HasValue && activeOrder.Value.Equals(option.Value);
                bool hot = ui.Area(left,top,323,64,new ActionKey(ActionId.SelectOrder,index),available);
                ui.Fill(left,top,323,64,selected ? Active : hot ? Hover : Glass,8);
                if (selected) ui.Border(left,top,323,64,Sea,1,8);
                ui.IconAt(icon,left+34,top+32,39,available ? Color.white : Fade(Color.white,.53f));
                string title = option.HasValue ? OrderName(option.Value) : T("灯塔已修复","Restored");
                ui.Left(left+65,top,175,64,title,18,available ? Ivory : Muted,true);
                if (!available) ui.IconAt(index == 0 ? Icon.Check : Icon.Lock,left+289,top+32,24,index == 0 ? Sea : Muted);
                else if (index == 0) ui.Right(left+244,top,59,64,$"{(int)game.Beacon+1} / 3",16,Sea,true);
                else ui.Right(left+228,top,74,64,"+"+option.Value.Payout,18,Honey,true);
            }
            Choice(0,game.NextRepair,Icon.Lighthouse,game.NextRepair.HasValue);
            foreach (var route in Lighthouse.Routes)
            {
                var icon = route == FreightRoute.Harbor ? Icon.Harbor :
                    route == FreightRoute.Camp ? Icon.Wilds : Icon.Vault;
                Choice((int)route+1,game.Shipment(route),icon,game.Beacon >= BeaconStage.Dock);
            }
            ui.Fill(left,row+300,323,92,Glass,8);
            ui.Left(left+18,row+305,151,40,T("累计交货","Deliveries"),17,Pearl,true);
            ui.Right(left+165,row+305,139,40,game.Deliveries.ToString(),19,Sea,true);
            ui.Left(left+18,row+345,151,38,T("货运售价","Freight rate"),17,Pearl,true);
            ui.Right(left+165,row+345,139,38,game.Beacon >= BeaconStage.Dock ? Lighthouse.PricePercent(game.Beacon)+"%" :
                T("需修复栈桥","Build dock"),17,Honey,true);
            ui.Button(left,row+414,323,60,T("远眺灯塔","View lighthouse"),ActionId.Admire,false,Icon.Waypoint);
            if (activeOrder is BeaconOrder order) Quote(left+342,row,order);
        }

        private void Quote(float x, float y, BeaconOrder order)
        {
            const float width = 627;
            bool cargo = order.Route.HasValue;
            Result status = game.CanFulfill(order);
            bool ready = status == Result.Ok;
            bool confirm = !cargo && ready && worldTime < confirmRepairUntil;
            ui.Fill(x,y,width,392,Glass,10);
            ui.Left(x+28,y+11,357,46,OrderName(order),23,Ivory,true);
            ui.IconAt(Icon.Coin,x+479,y+36,31);
            ui.Right(x+495,y+11,101,46,cargo ? "+"+order.Payout : "−"+order.Fee,22,
                cargo || game.Coins >= order.Fee ? Honey : Sunset,true);
            ui.Para(x+30,y+64,565,65,OrderNote(order),17,Pearl);
            ui.Fill(x+28,y+128,570,1,Divider);
            for (int i = 0; i < order.Materials.Count; i++)
            {
                var need = order.Materials[i];
                int have = game.Bag(need.Item);
                float top = y+135+i*48;
                ui.IconAt((Icon)need.Item,x+50,top+23,34);
                ui.Left(x+82,top,207,45,NameOf(need.Item),18,Ivory,true);
                ui.Right(x+354,top,229,45,$"{have}   /   {need.Count}",19,have >= need.Count ? Sea : Sunset,true);
            }
            if (game.Beacon == BeaconStage.Lit)
            {
                ui.Left(x+30,y+252,119,46,T("灯色","Signal"),17,Ivory,true);
                for (int i = 0; i < Rules.Finishes.Count; i++)
                {
                    var hue = Rules.Finishes[i];
                    float left = x+145+i*114;
                    int count = Lighthouse.RequiredDeliveries(hue);
                    bool open = game.Deliveries >= count;
                    bool hot = ui.Area(left,y+251,107,49,new ActionKey(ActionId.SelectSignal,i),open);
                    ui.Fill(left,y+251,107,49,hot ? Hover : Glass,7);
                    if (game.Signal == hue) ui.Border(left,y+251,107,49,Honey,2,7);
                    ui.Diamond(left+18,y+275,7,BeaconArt.SignalColor(hue));
                    ui.Mid(left+28,y+251,76,49,open ? NameOf(hue) : T($"{count} 单",$"{count} trips"),15,open ? Ivory : Muted,true);
                }
            }
            string message = status == Result.Locked ? T("先去星坠神殿击败星冕守望者。","Defeat the Astral Warden in Starfall Vault first.") :
                !ready ? Reason(status) : cargo ? T("一次送出整批，货款立即到账。","Ship the entire load. You receive the coins immediately.") :
                confirm ? T("再次确认将扣除全部所列材料和金币。","Confirm to spend all the listed goods and coins.") :
                T("修复永久生效，材料无法拆回。","Repairs are permanent. Materials cannot be reclaimed.");
            ui.Fill(x+28,y+321,570,1,Divider);
            ui.Left(x+29,y+328,572,57,message,16,ready ? Pale : Sunset,true);
            var target = new PlanTarget(order);
            ui.Button(x,y+414,239,60,TrackLabel(target),ActionId.Pin,false,Icon.None,target.Eligible(game));
            ui.Button(x+254,y+414,width-254,60,cargo ? T("交付运单","Ship order") :
                confirm ? T("确认修复","Confirm repair") : T("修复","Repair"),ActionId.Fulfill,true,Icon.None,ready);
        }
    }
}
