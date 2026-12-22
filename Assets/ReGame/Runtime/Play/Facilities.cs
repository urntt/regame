using ReGame.Core;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private Recipe recipe;
        private int bottles = 1;
        private PlanTarget ForgeTarget => new PlanTarget(recipe,recipe == Recipe.Tonic ? bottles : 1);
        private enum ChestMode { Single, Withdraw, Deposit }
        private static ActionKey ChestButton(ChestMode mode) => new ActionKey(ActionId.Packing,(int)mode);
        private PackingList packing;
        private int quantity = 1;
        private float confirmSaleUntil;
        private bool ConfirmingSale => page == Page.Shop && picked == Item.Heart && confirmSaleUntil > pageTime;

        private void Craft()
        {
            if (page != Page.Craft || station == null || station.Kind != Piece.Bench) return;
            int amount = ForgeTarget.Quantity;
            Result result = game.Craft(recipe,amount);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            if (recipe == Recipe.Tonic)
            {
                if (tracking?.Craft == recipe)
                {
                    int left = tracking.Value.Quantity-amount;
                    tracking = left > 0 ? new PlanTarget(recipe,left) : (PlanTarget?)null;
                }
                bottles = tracking?.Craft == recipe ? tracking.Value.Quantity : 1;
                sounds.Sound(Cue.Heal);
                profiles.Flush(Now);
                Notify(NameOf(recipe)+" ×"+amount+T("  已入包","   Added"),Sea);
            }
            else
            {
                OutfitChanged();
                Completed(ForgeTarget);
                sounds.Sound(Cue.Forge);
                Notify(NameOf(recipe)+T("  已制作并装备","   Crafted and equipped"),Sea);
            }
            RefreshStats();
        }

        private void SelectBatch(int amount)
        {
            if (page != Page.Craft || recipe != Recipe.Tonic) return;
            if (amount == 0) amount = game.BrewLimit();
            if (amount > 0 && amount <= Rules.BatchLimit(recipe)) bottles = amount;
        }

        private void PreviewPacking(ChestMode mode)
        {
            if (page != Page.Storage || station?.Kind != Piece.Chest) return;
            packing = mode == ChestMode.Single ? null : game.Packing(tracking,mode == ChestMode.Deposit);
            ui.ResetInput();
        }

        private void SortStorage()
        {
            if (page != Page.Storage || station?.Kind != Piece.Chest || packing == null) return;
            var result = game.Pack(packing);
            bool store = packing.Deposit;
            int n = packing.Total;
            PreviewPacking(store ? ChestMode.Deposit : ChestMode.Withdraw);
            if (result != Result.Ok)
            {
                Notify(T("物资已变化，请重新核对","Supplies changed. Check the new quantities."),Sunset);
                return;
            }
            sounds.Sound(Cue.Take);
            profiles.Flush(Now);
            Notify(store ? T($"已存入 {n} 份材料",$"Stored {n} items") :
                T($"已取出 {n} 份材料",$"Withdrew {n} items"),Sea,1.8f);
        }

        private void Exchange(int direction, bool storage)
        {
            bool forward = direction == 1;
            if (storage && (page != Page.Storage || station?.Kind != Piece.Chest || packing != null)) return;
            if (!storage && (page != Page.Shop || !atMerchant || level.Zone != Region.Harbor || quantity <= 0)) return;
            int amount = quantity > 0 ? quantity : forward ? game.Bag(picked) : game.InChest(picked);
            if (amount == 0) { Notify(Reason(Result.NeedItems),Sunset); return; }
            if (!storage && !forward && picked == Item.Heart && !ConfirmingSale && game.Bag(picked) >= amount)
            {
                confirmSaleUntil = pageTime+5;
                return;
            }
            confirmSaleUntil = 0;
            Result result = storage ? game.Transfer(picked,amount,forward) : game.Trade(picked,amount,forward);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            string reason = storage ? forward ? T("已存入","Stored") : T("已取出","Retrieved") :
                forward ? T("已购入","Bought") : T("已售出","Sold");
            sounds.Sound(storage ? Cue.Take : Cue.Exchange);
            Notify(reason + "   " + NameOf(picked) + " ×" + amount,Sea,1.6f);
            RefreshStats();
            profiles.Flush(Now);
        }

        private void Operate(bool upgrade)
        {
            if (page != Page.Workshop || station == null || !Rules.Helper(station.Kind)) return;
            long now = Now;
            game.Produce(now);
            int got = 0;
            Result result = upgrade ? game.UpgradeHelper(station.Id,now) : game.Collect(station.Id,now,out got);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            sounds.Sound(upgrade ? Cue.Upgrade : Cue.Take);
            if (upgrade)
            {
                Completed(new PlanTarget(station.Id));
                var data = game.Lookup(station.Id).Value;
                level.Remove(station);
                station = level.Install(game,data);
                fixture = station;
                UnityEngine.Physics.SyncTransforms();
                Notify(T("升级完成","Upgrade complete"),Sea);
            }
            else
            {
                var item = Rules.Product(station.Kind);
                ShowDiscoveries(item,got);
                Notify(NameOf(item)+"   +"+got,Sea,1.6f);
            }
            RefreshStats();
            profiles.Flush(now);
        }
    }
}
