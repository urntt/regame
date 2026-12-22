using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private bool atBeacon;
        private BeaconOrder? activeOrder;
        private float confirmRepairUntil;

        // From the far side of the island, point to the bridge before pointing across open sky.
        private Vector3 BeaconMarker()
        {
            if (level.Beacon == null) return level.Gate+Y(2.5f);
            Vector3 offset = (hero.Position-Island.BridgeHead).Flat();
            float approach = Vector3.Dot(offset,Island.BridgeAxis);
            float across = (offset-Island.BridgeAxis*approach).magnitude;
            return approach < 14 && (across > 2.3f || approach < -4) ?
                Island.BridgeHead+Y(2.3f) : level.Beacon.Target;
        }

        private void OpenBeacon()
        {
            activeOrder = tracking?.Order is BeaconOrder pinned && game.Current(pinned) ? pinned :
                game.NextRepair ?? game.Shipment(FreightRoute.Harbor);
            Go(Page.Beacon);
        }

        // Slot zero is the next repair. Other slots identify destinations, never quoted prices.
        private void SelectOrder(int index)
        {
            if (page != Page.Beacon) return;
            confirmRepairUntil = 0;
            if (index == 0) activeOrder = game.NextRepair;
            else if (index > 0 && index <= Lighthouse.Routes.Count && game.Beacon >= BeaconStage.Dock)
                activeOrder = game.Shipment(Lighthouse.Routes[index-1]);
        }

        private void SendOrder()
        {
            if (page != Page.Beacon || activeOrder is not BeaconOrder order || !game.Current(order)) return;
            if (!order.Route.HasValue && confirmRepairUntil <= worldTime && game.CanFulfill(order) == Result.Ok)
            {
                confirmRepairUntil = worldTime+6;
                sounds.Sound(Cue.Turn,.61f);
                return;
            }
            confirmRepairUntil = 0;
            Result result = game.Fulfill(order);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            Completed(new PlanTarget(order));
            level.Beacon.Apply(game);
            Physics.SyncTransforms();
            profiles.Flush(Now);
            if (order.Route is FreightRoute route)
            {
                activeOrder = game.Shipment(route);
                level.Beacon.Depart(worldTime);
                sounds.Sound(Cue.Travel,.72f);
                Notify(T($"货款到账   +{order.Payout}    ·    已更新运单",$"+{order.Payout} coins   ·   New orders arrived"),Honey,3);
            }
            else
            {
                activeOrder = game.NextRepair ?? game.Shipment(FreightRoute.Harbor);
                sounds.Sound(Cue.Win);
                Go(Page.Overlook);
            }
        }

        private void SelectSignal(Finish finish)
        {
            if (page != Page.Beacon || game.SetSignal(finish) != Result.Ok) return;
            level.Beacon.Apply(game);
            profiles.Flush(Now);
            Go(Page.Overlook);
        }

        private void BeaconPose()
        {
            hero.Portrait(true);
            float t = Mathf.Clamp01(pageTime/8);
            float sweep = Mathf.SmoothStep(0,1,t)*Mathf.Clamp01(prefs.Sway/5f);
            bool low = game.Beacon == BeaconStage.Ruins;
            float distance = low ? 20 : 34;
            var offset = Polar((-23+43*sweep)*Mathf.Deg2Rad,distance);
            Vector3 target = Island.BeaconPoint+LightStation.Facing*V(low ? 0 : 3.2f,low ? 2.74f : 8.59f,.5f);
            Vector3 position = target+LightStation.Facing*V(offset.x,low ? 5 : 5.5f-3*sweep,-offset.z);
            eyes.fieldOfView = 50;
            eyes.transform.SetPositionAndRotation(position,Quaternion.LookRotation(target-position));
        }
    }
}
