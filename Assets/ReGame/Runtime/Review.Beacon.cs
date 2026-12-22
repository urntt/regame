#if REGAME_QA
using System.Collections;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator LighthouseReview()
        {
            reviewEpoch = Now;
            hero.Warp(level.Entry);
            Ticks(12);
            Walk(V(0,0,9.82f));
            Walk(V(-6.6f,0,11.8f));
            Walk(Island.BridgeHead);
            var station = level.Beacon;
            LookAt(station.Target+Y(1.4f));
            Require(!station.Bright && !station.Moored,"the old lighthouse has no active beacon or pier");
            yield return Snap("bridge");
            Walk(Island.BridgeHead+Island.BridgeAxis*14.3f);
            Require(hero.Grounded && hero.Position.y > 2.9f,"walk up the boards");
            LookAt(station.Target+Y(2.7f));
            Simulate(new PlayerInput { ChangeView = true });
            Ticks(30);
            yield return Snap("crossing");
            Walk(station.Target,2.42f);
            LookAt(station.Target);
            Require(hero.Grounded && hero.Position.y >= Island.BeaconPoint.y-.1f && atBeacon,"read the log on foot");
            yield return Snap("desk");
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Beacon,"lighthouse panel");
            yield return Snap("sealed");
            Require(game.CanFulfill(activeOrder.Value) == Result.Locked,"locked before the vault");
            yield return Click(ActionId.Admire);
            yield return Snap("ruin");
            Back();
            Back();

            // The no-grant first expedition covers combat. Here we isolate deliveries and construction.
            Supply();
            for (int i = 0; i < 17; i++) game.Gather(Item.Berry);
            game.Loot(Beast.Guard,out _,out _,out _);
            game.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(false,7190));
            Ticks(12);
            Simulate(new PlayerInput { Action = true });
            CheckRoute(page == Page.Beacon,"return to the logbook after victory");
            yield return Click(ActionId.Pin);
            Require(tracking?.Order != null && ActivePlan?.Need == SupplyNeed.None,"track tower supplies");
            yield return Snap("tower-bill");
            yield return Click(ActionId.Fulfill);
            Require(game.Beacon == BeaconStage.Ruins && confirmRepairUntil > worldTime,"confirm before payment");
            Back();
            Ticks(12);
            Simulate(new PlayerInput { Action = true });
            Require(page == Page.Beacon && confirmRepairUntil == 0,"cancel repair when closing the book");
            for (int i = 0; i < 3; i++)
            {
                var order = game.NextRepair.Value;
                int wallet = game.Coins;
                if (i == 1 && !En) Dispatch(new ActionKey(ActionId.Language,1));
                if (i == 2)
                {
                    yield return Click(new ActionKey(ActionId.SelectOrder,1));
                    yield return Click(ActionId.Pin);
                    yield return Snap("cargo");
                    yield return Click(ActionId.Fulfill);
                    Require(game.Deliveries == 1 && !tracking.HasValue,"a delivery clears its pin");
                    yield return Click(ActionId.SelectOrder);
                    if (En) Dispatch(ActionId.Language);
                    wallet = game.Coins;
                    worldClock = Atmosphere.DayLength*.48f;
                }
                yield return Click(ActionId.Fulfill);
                Require(game.Coins == wallet,"review the fee");
                yield return Snap("confirm-"+i);
                yield return Click(ActionId.Fulfill);
                CheckRoute(page == Page.Overlook && game.Beacon == order.Stage+1,"repair "+i);
                Require(!tracking.HasValue && wallet-order.Fee == game.Coins,"one fee and release tracking");
                yield return Snap("upgrade-"+i);
                yield return Click(ActionId.Back);
            }
            Require(station.Moored && station.Bright && game.HelperCapacity == Rules.HelperLimit+1,
                "all restoration benefits");
            yield return Snap("signals");
            if (!En) Dispatch(new ActionKey(ActionId.Language,1));
            for (int i = 1; i < 6; i++)
            {
                var cargo = activeOrder.Value;
                int before = game.Coins;
                yield return Click(ActionId.Fulfill);
                Require(game.Deliveries == i+1 && game.Coins == before+cargo.Payout && !game.Current(cargo),
                    "deliver and rotate cargo");
            }
            yield return Snap("orders");
            yield return Click(new ActionKey(ActionId.SelectSignal,(int)Finish.Twilight));
            Require(page == Page.Overlook && game.Signal == Finish.Twilight,"signal unlocked through shipping");
            yield return Snap("twilight");
            Simulate(new PlayerInput { Jump = true, Accept = true });
            Require(takingPhoto,"begin landscape capture");
            for (int n = 0; n < 60 && takingPhoto; n++) yield return null;
            Require(!takingPhoto && page == Page.Overlook,"restore vista controls");
            album.Scan();
            CheckRoute(album.Image != null && album.Region == Region.Home,"vista in the local album");
            System.IO.File.Copy(System.IO.Path.Combine(PhotoDirectory,album.FileName),
                System.IO.Path.Combine(reviewFolder,"panorama.png"),true);
            album.Dispose();
            Back();
            Back();
            Ticks(12);
            Walk(Island.BridgeHead+Island.BridgeAxis*8.2f);
            LookAt(station.Light-Y(5.4f));
            yield return Snap("beacon-night");
            Walk(Island.BridgeHead);
            Walk(V(-6.6f,0,11.8f));
            Require(hero.Grounded && hero.Position.y < .26f,"walk back down to the home island");
            Back();
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Ticks(30);
            Require(level.Beacon.Bright && game.Beacon == BeaconStage.Lit && game.Signal == Finish.Twilight &&
                level.Beacon.Moored && game.Deliveries == 6,"reload the beacon and selected color");
            Walk(V(0,0,10));
            Walk(V(-6.6f,0,11.8f));
            Walk(Island.BridgeHead);
            LookAt(level.Beacon.Light-Y(5.7f));
            yield return Snap("beacon-day");
            Supply();
            game.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(false,6244));
            for (int i = 1; i <= game.HelperCapacity; i++)
            {
                FacePlot(i,0);
                Assemble(i%2 == 0 ? Piece.Forester : Piece.Driller,i,0,2);
            }
            FacePlot(-2,0);
            Assemble(Piece.Relay,-2,0,2);
            reviewEpoch += 130;
            Ticks(65);
            OpenFixture(Piece.Relay,2.48f);
            CheckRoute(page == Page.Relay,"five active helper rows");
            yield return Snap("fifth-helper");
            Require(game.CanCollectAll(this.station.Id,out int ready) == Result.Ok && ready >= 20,"production for five");
            yield return Click(ActionId.CollectAll);
        }
    }
}
#endif
