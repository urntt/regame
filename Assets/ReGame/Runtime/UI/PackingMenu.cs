using ReGame.Core;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private void PackingMenu()
        {
            bool deposit = packing.Deposit;
            bool hasPlan = tracking.HasValue;
            Dim();
            const float w = 1016, h = 638;
            float x = ui.X-w/2, y = ui.Y-h/2;
            ui.Sheet(x,y,w,h);
            Heading(x,y,w,T("整理材料","Organize materials"),
                T("下表预览本次存取，确认后生效。","Review quantities before confirming the transfer."),Icon.Chest);
            ui.Button(x+w-311,y+25,218,43,T("返回单件存取","Individual items"),ActionId.Packing);
            CloseButton(x+w-69,y+26);

            float table = x+30;
            ui.Left(table+17,y+105,134,34,T("物品","Item"),16,Muted);
            ui.Right(table+178,y+105,84,34,T("库存","Stored"),16,Muted);
            ui.Right(table+265,y+105,74,34,T("背包","Bag"),16,Muted);
            ui.Right(table+349,y+105,86,34,deposit ? T("存入","Deposit") : T("取出","Withdraw"),16,Pale,true);
            ui.Right(table+444,y+105,108,34,T("整理后背包","Bag after"),16,Muted);
            foreach (var item in Rules.Items)
            {
                float row = y+149+(int)item*57;
                int n = packing.Count(item);
                bool move = n > 0;
                int held = game.Bag(item);
                ui.Fill(table,row,570,51,move ? Active : Glass,6);
                ui.IconAt((Icon)item,table+30,row+25,37);
                ui.Left(table+62,row,127,51,NameOf(item),17,move ? Ivory : Pearl,true);
                ui.Right(table+178,row,84,51,game.InChest(item).ToString(),17,Pearl);
                ui.Right(table+265,row,74,51,held.ToString(),17,Pearl);
                ui.Right(table+349,row,86,51,move ? (deposit ? "−" : "+")+n : "—",18,move ? Honey : Faint,true);
                ui.Line(table+452,row+13,table+452,row+38,Divider,1);
                ui.Right(table+463,row,89,51,(held+(deposit ? -n : n)).ToString(),18,move ? Sea : Muted,true);
            }

            float col = x+623;
            ui.Fill(col,y+121,361,478,Glass,9);
            ui.Button(col+18,y+141,159,45,T("取出所需","Restock"),ChestButton(ChestMode.Withdraw),
                !deposit,enabled:hasPlan);
            ui.Button(col+184,y+141,159,45,T("存入多余","Store extras"),ChestButton(ChestMode.Deposit),deposit);
            ui.Left(col+25,y+215,307,29,T("当前步骤","Current step"),16,Muted);
            ui.Left(col+25,y+246,307,37,hasPlan ? Label(tracking.Value.Next(game).Step) :
                T("未追踪项目","No project pinned"),21,Pale,true);
            ui.Fill(col+24,y+295,313,1,Divider);
            string note = deposit
                ? hasPlan
                    ? T("保留下一步用料、红莓和药剂。仓库放不下的部分仍留在背包里。",
                        "Keep supplies for the next step, berries and tonics. Overflow stays in your bag.")
                    : T($"红莓和药剂留在背包里。想保留下一步的用料，可以先去工作台或建造模式下按 {Hot(Bind.Track)} 追踪。",
                        $"Keep berries and tonics. Press {Hot(Bind.Track)} at a bench, helper, logbook or in build mode to pin materials for a quick withdrawal.")
                : T("按下一步补齐背包，只取仓库里已有的材料。取出物品不会增加累计收集。",
                    "Withdraw what you need for the next step, up to the amount stored. This does not change your collection totals.");
            ui.Para(col+25,y+313,312,139,note,17,Pearl);
            ui.Mid(col+23,y+454,315,42,packing.Total > 0 ?
                T($"共 {packing.Total} 份材料",$"{packing.Total} items in total") :
                deposit ? T("没有可存入的余料","Nothing left to store") :
                    T("没有需要取出的库存","Nothing to withdraw"),17,packing.Total > 0 ? Sea : Muted,true);
            ui.Button(col+23,y+516,315,57,deposit ? T("确认存入","Confirm deposit") :
                T("确认取出","Confirm withdrawal"),ActionId.Pack,true,enabled:packing.Status == Result.Ok);
        }
    }
}
