using ReGame.Core;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private float daylightOffset;

        private static float DayAt(int index) =>
            (index switch { 0 => 0, 1 => .306f, _ => .491f })*Atmosphere.DayLength;

        private void RestAt(int index)
        {
            if (page != Page.Rest || station?.Kind != Piece.Bed || (uint)index >= 3) return;
            // Shift illumination only. A rest cannot advance resource regrowth or workshop time.
            daylightOffset = DayAt(index)-worldClock;
            sky.Daylight(worldClock+daylightOffset);
            life.Restore();
            sounds.Sound(Cue.Heal,.72f);
            Go(Page.Play);
            Notify(PeriodName(index)+T("   ·   生命和魔力已恢复","   ·   Health and mana restored"),Sea);
        }

        private void ReceiveAll()
        {
            if (page != Page.Relay || station?.Kind != Piece.Relay) return;
            long now = Now;
            game.Produce(now);
            var previous = new int[Rules.Items.Count];
            foreach (var item in Rules.Items) previous[(int)item] = game.Bag(item);
            var result = game.CollectAll(station.Id,now);
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            int received = 0;
            foreach (var item in Rules.Items)
            {
                int amount = game.Bag(item)-previous[(int)item];
                if (amount <= 0) continue;
                received += amount;
                Notice((Icon)item,NameOf(item)+"   +"+amount,Sea);
                ShowDiscoveries(item,amount);
            }
            sounds.Sound(Cue.Take);
            RefreshStats();
            profiles.Flush(now);
            Notify(T($"已领取 {received} 份产物",$"Collected {received} items"),Sea,2);
        }
    }
}
