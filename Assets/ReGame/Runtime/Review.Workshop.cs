#if REGAME_QA
using System.Collections;
using ReGame.Core;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator WorkshopReview()
        {
            Supply();
            FacePlot(-2,0);
            Assemble(Piece.Bench,-2,0,2);
            FacePlot(3,0);
            Assemble(Piece.Chest,3,0,2);
            OpenFixture(Piece.Bench);
            yield return Click(new ActionKey(ActionId.Recipe,(int)Recipe.Tonic));
            yield return Click(new ActionKey(ActionId.Batch,5));
            yield return Click(ActionId.Pin);
            yield return Snap("short");
            Require(!ui.PositionOf(ActionId.Craft,out _) && tracking?.Quantity == 5 &&
                ActivePlan?.Required.Count == 10,"request a batch before finding all berries");
            Back();
            Harvest(Item.Berry);
            Harvest(Item.Berry);
            int raw = game.Bag(Item.Berry);
            CheckRoute(raw >= 10,"find enough berries");
            OpenFixture(Piece.Bench);
            Require(recipe == Recipe.Tonic && bottles == 5,"resume the pinned batch");
            yield return Snap("batch");
            yield return Click(new ActionKey(ActionId.Batch,3));
            yield return Click(ActionId.Craft);
            Require(game.Bag(Item.Tonic) == 3 && game.Bag(Item.Berry) == raw-6 &&
                tracking?.Quantity == 2 && bottles == 2,"deduct the partial batch from the plan");
            yield return Snap("partial");
            yield return Click(ActionId.Craft);
            Require(game.Bag(Item.Tonic) == 5 && game.Bag(Item.Berry) == raw-10 && tracking == null &&
                bottles == 1,"finish the plan and return to one bottle");
            Back();

            OpenFixture(Piece.Chest);
            yield return Click(ChestButton(ChestMode.Deposit));
            var draft = packing;
            int before = game.Bag(Item.Iron);
            Require(draft.Count(Item.Iron) == before && before > 0 && draft.Count(Item.Berry) == 0 &&
                draft.Count(Item.Tonic) == 0 && game.InChest(Item.Iron) == 0,"preview only");
            yield return Snap("store");
            yield return Click(ActionId.Pack);
            yield return Snap("stored");
            Require(game.InChest(Item.Iron) == before && game.Bag(Item.Iron) == 0 &&
                game.Bag(Item.Tonic) == 5 && packing.Total == 0 && !ui.PositionOf(ActionId.Pack,out _),
                "store surplus, keep food, refuse repeat");
            yield return Click(ActionId.Packing);
            Require(packing == null && page == Page.Storage,"switch back to one stack");
            Back();

            OpenFixture(Piece.Bench);
            yield return Click(new ActionKey(ActionId.Recipe,(int)Recipe.DawnBlade));
            yield return Click(ActionId.Pin);
            Require(ActivePlan?.Need == SupplyNeed.Storage,"look for prerequisite supplies in storage");
            Back();
            OpenFixture(Piece.Chest);
            CheckRoute(packing != null && !packing.Deposit && packing.Total == 9,"open directly to the supply list");
            yield return Snap("restock");
            Dispatch(ActionId.Language);
            yield return Snap("withdraw-en");
            yield return Click(ChestButton(ChestMode.Deposit));
            yield return Click(ChestButton(ChestMode.Withdraw));
            yield return Click(ActionId.Pack);
            Require(game.Bag(Item.Wood) == 3 && game.Bag(Item.Iron) == 5 && game.Bag(Item.Amber) == 1 &&
                game.Bag(Item.Crystal) == 0 && ActivePlan?.Need == SupplyNeed.None,"take materials for the iron tier");
            yield return Snap("filled");
            Back();
            OpenFixture(Piece.Bench);
            Require(recipe == Recipe.IronBlade,"bench suggests the first tier");
            yield return Click(ActionId.Craft);
            CheckRoute(game.Blade == 1 && tracking?.Craft == Recipe.DawnBlade,"keep later tiers pinned");
            yield return Click(new ActionKey(ActionId.Recipe,(int)Recipe.Tonic));
            int max = game.BrewLimit();
            if (max > 0)
            {
                yield return Click(ActionId.Batch);
                Require(bottles == max,"select the maximum once");
                yield return Snap("max-en");
                yield return Click(ActionId.Craft);
                Require(bottles == 1 && tracking?.Craft == Recipe.DawnBlade,"do not clear another pin");
            }
            Back();
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Require(game.Blade == 1 && game.InChest(Item.Iron) == before-5 &&
                game.Bag(Item.Tonic) == 5+max && game.Bag(Item.Berry) == raw-10-max*2 &&
                tracking == null && packing == null,"reload crafted items and both inventories");
        }
    }
}
#endif
