#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator Sail(Region destinationZone)
        {
            Ticks(2);
            Step(new PlayerInput { Map = true },1f/60);
            Require(page == Page.Map,"open chart");
            yield return Click(new ActionKey(ActionId.Destination,(int)destinationZone));
            yield return Click(ActionId.Travel);
            Require(level.Zone == destinationZone && page == Page.Play,"reach " + destinationZone);
        }

        private IEnumerator HarborReview()
        {
            hero.Third = false;
            yield return Sail(Region.Harbor);
            Require(game.Done(Goal.Harbor),"first visit to Emberport");
            Ticks(211);
            yield return Snap("market");
            Ticks(1,new PlayerInput { ChangeView = true });
            Ticks(72,new PlayerInput { Move = Vector2.up });
            yield return Snap("square");
            Approach(level.MerchantTarget,2.83f,-27);
            Require(atMerchant,"target the merchant");
            yield return Snap("rosie");
            Step(new PlayerInput { Action = true },1f/60);
            Require(page == Page.Shop && picked == Item.Berry && quantity == 1,"open shop");
            yield return Snap("shop");
            int coins = game.Coins;
            int berries = game.Bag(Item.Berry);
            yield return Click(new ActionKey(ActionId.Quantity,10));
            yield return Click(ActionId.Buy);
            Require(game.Coins == coins && game.Bag(Item.Berry) == berries && !game.Done(Goal.Trade),
                "decline unaffordable order");
            yield return Click(new ActionKey(ActionId.Quantity,1));
            yield return Click(ActionId.Sell);
            coins += Rules.Value(Item.Berry,false)+Rules.GoalCoins(Goal.Trade);
            Require(game.Bag(Item.Berry) == berries-1 && game.Coins == coins && game.Done(Goal.Trade),"sale with first trade reward");
            yield return Click(new ActionKey(ActionId.Item,(int)Item.Iron));
            yield return Click(ActionId.Buy);
            Require(game.Bag(Item.Iron) == 1 && game.Coins == coins-Rules.Value(Item.Iron,true) &&
                game.Collected(Item.Iron) == 0,"buy without unlocking blueprint");
            yield return Snap("bought");
            yield return Click(new ActionKey(ActionId.Item,(int)Item.Heart));
            yield return Snap("sell-only");
            Require(!ui.PositionOf(ActionId.Buy,out _) && ui.PositionOf(ActionId.Sell,out _),"sell-only loot");
            Step(new PlayerInput { Action = true },1f/60);
            Require(page == Page.Play,"leave shop");
            Approach(level.MerchantTarget,2.32f,-37,true);
            Require(atMerchant,"third-person trade");
            yield return Snap("merchant");
            hero.Warp(V(2,0,-8),-14,-10);
            Ticks(208);
            yield return Snap("clock");
            hero.Warp(V(-16,0,1.52f),-90,-9);
            Ticks(24);
            yield return Snap("quay");
            Ticks(159,new PlayerInput { Move = Vector2.up });
            Require(hero.Grounded && hero.Position.x < -26,"walk along the pier");
            yield return Snap("ship");
            Step(new PlayerInput { Look = new Vector2(0,(hero.Pitch-7)/hero.Sensitivity) },1f/60);
            Ticks(70,new PlayerInput { Move = Vector2.up });
            yield return Snap("board");
            Require(atPier && atGate,"aim at boarding compass");
            Step(new PlayerInput { Action = true },1f/60);
            Require(page == Page.Map,"navigate at the pier");
            Back();
            hero.Warp(V(-21.7f,0,-9.7f),-53,-14);
            Ticks(30);
            yield return Snap("skyline");
            Step(new PlayerInput { Cancel = true },1f/60);
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Require(game.Bag(Item.Iron) == 1 && game.Bag(Item.Berry) == berries-1 && game.Done(Goal.Trade) &&
                game.Coins == coins-Rules.Value(Item.Iron,true),"restore wallet and goods");

            // Separate fixture for the irreversible sale warning, after the fresh-slot checks.
            game.Loot(Beast.Guard,out _,out _,out _);
            game.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(false,4800));
            yield return Sail(Region.Harbor);
            Approach(level.MerchantTarget,2.74f,-27);
            Step(new PlayerInput { Action = true },1f/60);
            yield return Click(new ActionKey(ActionId.Item,(int)Item.Heart));
            int wallet = game.Coins;
            yield return Click(ActionId.Sell);
            Require(ConfirmingSale && game.Bag(Item.Heart) == 1 && wallet == game.Coins,"hold rare item for confirmation");
            yield return Snap("rare");
            yield return Click(new ActionKey(ActionId.Item,(int)Item.Berry));
            yield return Click(new ActionKey(ActionId.Item,(int)Item.Heart));
            Require(!ConfirmingSale,"selection cancels sale");
            yield return Click(ActionId.Sell);
            pageTime += 6;
            Require(!ConfirmingSale,"sale times out");
            yield return Click(ActionId.Sell);
            yield return Click(ActionId.Sell);
            Require(!ConfirmingSale && game.Bag(Item.Heart) == 0 &&
                game.Coins == wallet+Rules.Value(Item.Heart,false),"confirmed sale paid once");
        }
    }
}
#endif
