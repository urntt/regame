using System;
using static ReGame.Core.Rules;

namespace ReGame.Core
{
    /// <summary>A read-only manifest for one requested chest operation. Counts are unsigned quantities.</summary>
    public sealed class PackingList
    {
        internal readonly PlanTarget? Target;
        public readonly bool Deposit;
        public readonly Result Status;
        public readonly int Total;
        private readonly int[] units = new int[Items.Count];

        public int Count(Item item) => units[(int)item];

        internal PackingList(Adventure game, PlanTarget? target, bool deposit)
        {
            Target = target;
            Deposit = deposit;
            if (!game.Exists(Piece.Chest) || !target.HasValue && !deposit ||
                target.HasValue && !target.Value.Eligible(game))
            {
                Status = Result.Locked;
                return;
            }
            var plan = target?.Next(game) ?? default;
            for (int i = 0; i < units.Length; i++)
            {
                var item = Items[i];
                int bag = game.Bag(item);
                int chest = game.InChest(item);
                int required = plan.RequiredFor(item);
                if (deposit)
                {
                    if (item is Item.Berry or Item.Tonic) continue;
                    units[i] = Math.Min(Stack-chest,Math.Max(0,bag-required));
                }
                else
                {
                    int needed = Math.Max(0,Math.Min(Stack,required)-bag);
                    units[i] = Math.Min(chest,needed);
                }
                Total += units[i];
            }
            Status = Total > 0 ? Result.Ok : Result.NothingReady;
        }
    }

    public sealed partial class Adventure
    {
        /// <summary>Preview spare materials to store or missing supplies to withdraw. Food stays on hand.</summary>
        public PackingList Packing(PlanTarget? target, bool deposit) => new PackingList(this,target,deposit);

        /// <summary>Only apply the displayed quantities. Fail the entire transfer if they have changed.</summary>
        public Result Pack(PackingList preview)
        {
            if (preview == null) return Result.Invalid;
            if (preview.Status != Result.Ok) return preview.Status;
            var current = Packing(preview.Target,preview.Deposit);
            if (current.Status != Result.Ok) return current.Status;
            for (int i = 0; i < Items.Count; i++)
                if (preview.Count(Items[i]) != current.Count(Items[i])) return Result.Invalid;

            for (int i = 0; i < Items.Count; i++)
            {
                int amount = current.Count(Items[i]) * (current.Deposit ? 1 : -1);
                data.Storage[i] += amount;
                data.Bag[i] -= amount;
            }
            Revision++;
            return Result.Ok;
        }
    }
}
