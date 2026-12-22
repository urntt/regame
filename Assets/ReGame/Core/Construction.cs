using System;
using System.Collections.Generic;
using static ReGame.Core.Rules;

namespace ReGame.Core
{
    /// <summary>One grid attachment. Face zero points north, increasing clockwise.</summary>
    [Serializable]
    public struct Structure
    {
        public int Id, X, Z, Face, Rank, Stored;
        public long Since;
        public Piece Kind;
        public Finish Style;
        public bool Open;

        public Structure(Piece kind, int x, int z, int face = 0, Finish style = Finish.Hearth)
        {
            Kind = kind;
            Style = style;
            X = x;
            Z = z;
            Face = face;
            Id = Stored = 0;
            Rank = 1;
            Since = 0;
            Open = false;
        }

        public int Dx => Face == 1 ? 1 : Face == 3 ? -1 : 0;
        public int Dz => Face == 0 ? 1 : Face == 2 ? -1 : 0;
        public int FrontX => X + Dx;
        public int FrontZ => Z + Dz;
        public bool At(int x, int z) => X == x && Z == z;
        public bool Adjacent(int x, int z) => FrontX == x && FrontZ == z;
        public bool SharesEdge(Structure b) =>
            (At(b.X, b.Z) && Face == b.Face) || (Adjacent(b.X, b.Z) && (b.Face + 2) % 4 == Face);
    }

    public static class Construction
    {
        // Leave the central walk to the gate, camp, and spawn points permanently clear.
        public static bool InBounds(int x, int z) =>
            x >= -RadiusX && x <= RadiusX && x != 0 && z >= -RadiusZ && z <= RadiusZ;

        public static Result Check(IReadOnlyList<Structure> all, Structure candidate, int helperCapacity = HelperLimit)
        {
            Piece kind = candidate.Kind;
            if ((uint)kind >= Pieces.Count || (uint)candidate.Style >= Finishes.Count || (uint)candidate.Face > 3)
                return Result.Invalid;
            if (!InBounds(candidate.X, candidate.Z)) return Result.OffGrid;
            bool stair = kind == Piece.Stairs;
            if (stair && !InBounds(candidate.FrontX, candidate.FrontZ)) return Result.OffGrid;

            int helpers = 0;
            bool floor = false, hasWall = false;
            for (int i = 0; i < all.Count; i++)
            {
                var b = all[i];
                if (Helper(b.Kind)) helpers++;
                if (b.Kind == Piece.Stairs && b.Adjacent(candidate.X, candidate.Z)) return Result.Occupied;
                if (stair && (b.At(candidate.FrontX, candidate.FrontZ) ||
                    (b.Kind == Piece.Stairs && b.Adjacent(candidate.FrontX, candidate.FrontZ))))
                    return Result.Occupied;
                if (candidate.SharesEdge(b))
                {
                    if (Edge(b.Kind) && Edge(kind)) return Result.Occupied;
                    if ((stair && b.Kind is Piece.Wall or Piece.Railing) ||
                        (b.Kind == Piece.Stairs && kind is Piece.Wall or Piece.Railing))
                        return Result.Occupied;
                }
                if (!b.At(candidate.X, candidate.Z)) continue;
                if (kind == Piece.Floor) return Result.Occupied;
                if (b.Kind == Piece.Floor) floor = true;
                if (SupportsRoof(b.Kind)) hasWall = true;
                if (Facility(kind) && Facility(b.Kind)) return Result.Occupied;
                if (kind == Piece.Roof && b.Kind == kind) return Result.Occupied;
            }
            if (Helper(kind) && helpers >= helperCapacity) return Result.Limit;
            if (kind != Piece.Floor && !Facility(kind) && !floor) return Result.NeedsFloor;
            if (kind == Piece.Roof && !hasWall) return Result.NeedsWall;
            return Result.Ok;
        }

        internal static bool ValidLayout(List<Structure> buildings, int nextId, int[] storage, int helperCapacity)
        {
            var accepted = new List<Structure>();
            var ids = new HashSet<int>();
            bool chest = false;
            foreach (Structure s in buildings)
            {
                if (!ids.Add(s.Id) || s.Id < 1 || s.Id >= nextId || s.Since <= 0 ||
                    (s.Open && s.Kind != Piece.Door) || s.Rank < 1 || s.Rank > MaxHelperLevel ||
                    s.Stored < 0 || s.Stored > Capacity(s.Rank) ||
                    (!Helper(s.Kind) && (s.Rank != 1 || s.Stored != 0))) return false;
                if (s.Kind == Piece.Chest) chest = true;
                // A roof can outlive its first wall if a replacement was added before dismantling the old one.
                if (s.Kind == Piece.Roof) continue;
                if (Check(accepted, s, helperCapacity) != Result.Ok) return false;
                accepted.Add(s);
            }
            foreach (Structure s in buildings)
            {
                if (s.Kind != Piece.Roof) continue;
                if (Check(accepted, s, helperCapacity) != Result.Ok) return false;
                accepted.Add(s);
            }
            if (!chest)
                foreach (int count in storage) if (count != 0) return false;
            return true;
        }
    }

    public sealed partial class Adventure
    {
        private IReadOnlyList<Structure> view;
        public IReadOnlyList<Structure> Buildings => view ??= data.Buildings.AsReadOnly();
        public bool Exists(Piece kind)
        {
            foreach (var part in data.Buildings) if (part.Kind == kind) return true;
            return false;
        }
        public bool HasFloor(int x, int z)
        {
            foreach (var b in data.Buildings)
                if (b.Kind == Piece.Floor && b.At(x,z)) return true;
            return false;
        }

        public Structure? Lookup(int id)
        {
            foreach (var s in data.Buildings) if (s.Id == id) return s;
            return null;
        }

        /// <summary>Checks grid and payment. Unity adds terrain, reach and collision tests for the actual location.</summary>
        public Result Preview(Structure candidate)
        {
            Result shape = Construction.Check(data.Buildings, candidate, HelperCapacity);
            if (shape != Result.Ok) return shape;
            if (!Discovered(Unlock(candidate.Kind))) return Result.Locked;
            return CanAfford(BuildCost(candidate.Kind));
        }

        public Result Place(Structure candidate, long now, out Structure placed)
        {
            placed = default;
            if (now <= 0 || data.NextId >= int.MaxValue - 1) return Result.Invalid;
            Result result = Preview(candidate);
            if (result != Result.Ok) return result;
            var piece = new Structure(candidate.Kind, candidate.X, candidate.Z, candidate.Face, candidate.Style)
            {
                Id = data.NextId++, Since = now
            };
            Pay(BuildCost(piece.Kind));
            data.Buildings.Add(piece);
            placed = piece;
            if (piece.Kind == Piece.Bench) Complete(Goal.Bench);
            if (piece.Kind == Piece.Roof) Complete(Goal.Roof);
            if (Helper(piece.Kind)) Complete(Goal.Helper);
            Revision++;
            return Result.Ok;
        }

        public Result Remove(int id)
        {
            int index = data.Buildings.FindIndex(b => b.Id == id);
            if (index < 0) return Result.Invalid;
            var part = data.Buildings[index];
            if (part.Stored > 0) return Result.NotEmpty;
            if (part.Kind == Piece.Chest && !data.Buildings.Exists(b => b.Kind == Piece.Chest && b.Id != id)
                && Array.Exists(data.Storage, x => x > 0)) return Result.NotEmpty;

            bool wall = false, roof = false;
            foreach (var b in data.Buildings)
            {
                if (b.Id == id || !b.At(part.X,part.Z)) continue;
                if (part.Kind == Piece.Floor) return Result.Supporting;
                if (b.Kind == Piece.Roof) roof = true;
                if (SupportsRoof(b.Kind)) wall = true;
            }
            if (SupportsRoof(part.Kind) && roof && !wall) return Result.Supporting;

            // Refund the original materials, including upgrades. Never record a refund as a new discovery.
            var refund = new int[Items.Count];
            foreach (Cost c in BuildCost(part.Kind)) refund[(int)c.Item] += c.Count;
            int coins = 0;
            for (int rank = 1; rank < part.Rank; rank++)
            {
                foreach (var c in Rules.Upgrade(rank)) refund[(int)c.Item] += c.Count;
                coins += UpgradeFee(rank);
            }
            for (int i = 0; i < refund.Length; i++) if (data.Bag[i] > Stack - refund[i]) return Result.TooFull;
            if (Coins > MaxCoins - coins) return Result.TooFull;
            for (int i = 0; i < refund.Length; i++) data.Bag[i] += refund[i];
            data.Coins += coins;
            data.Buildings.RemoveAt(index);
            Revision++;
            return Result.Ok;
        }

        public Result Toggle(int id)
        {
            int index = data.Buildings.FindIndex(b => b.Id == id && b.Kind == Piece.Door);
            if (index < 0) return Result.Invalid;
            var s = data.Buildings[index];
            s.Open = !s.Open;
            data.Buildings[index] = s;
            Revision++;
            return Result.Ok;
        }

        public Result Paint(int id, Finish style)
        {
            if ((uint)style >= Finishes.Count) return Result.Invalid;
            int index = data.Buildings.FindIndex(b => b.Id == id);
            if (index < 0) return Result.Invalid;
            var s = data.Buildings[index];
            if (s.Style == style) return Result.Ok;
            s.Style = style;
            data.Buildings[index] = s;
            Revision++;
            return Result.Ok;
        }

        /// <summary>Consume elapsed production time once. A full machine has no hidden backlog.</summary>
        public int Produce(long now)
        {
            int made = 0;
            for (int i = 0; i < data.Buildings.Count; i++)
            {
                var s = data.Buildings[i];
                if (!Helper(s.Kind) || now <= s.Since) continue;
                int seconds = (int)Math.Min(MaxOfflineSeconds, now - s.Since);
                int every = Interval(s.Rank);
                int gain = Math.Min(Capacity(s.Rank) - s.Stored, seconds / every);
                s.Stored += gain;
                made += gain;
                s.Since = s.Stored == Capacity(s.Rank) ? now : now - seconds % every;
                data.Buildings[i] = s;
            }
            if (made > 0) Revision++;
            return made;
        }

        public Result Collect(int id, long now, out int count)
        {
            count = 0;
            int index = data.Buildings.FindIndex(b => b.Id == id && Helper(b.Kind));
            if (index < 0) return Result.Invalid;
            if (data.Buildings[index].Stored == 0) return Result.NothingReady;
            count = TakeOutput(index,now);
            if (count == 0) return Result.TooFull;
            Harvest(count);
            return Result.Ok;
        }

        private int TakeOutput(int index, long now)
        {
            var s = data.Buildings[index];
            bool full = s.Stored == Capacity(s.Rank);
            int count = Deposit(Product(s.Kind), s.Stored, true);
            if (count == 0) return 0;
            if (full) s.Since = Math.Max(s.Since, now);
            s.Stored -= count;
            data.Buildings[index] = s;
            return count;
        }

        private void Harvest(int count)
        {
            data.Harvested = Increase(data.Harvested, count);
            Complete(Goal.Collect);
            Discoveries();
            Revision++;
        }

        /// <summary>Check the combined total per item before making any changes, including duplicate helper types.</summary>
        public Result CanCollectAll(int relayId, out int count)
        {
            count = 0;
            if (Lookup(relayId)?.Kind != Piece.Relay) return Result.Invalid;
            bool any = false;
            Span<int> totals = stackalloc int[Items.Count];
            totals.Clear();
            foreach (var s in data.Buildings)
            {
                if (!Helper(s.Kind)) continue;
                any = true;
                count += s.Stored;
                totals[(int)Product(s.Kind)] += s.Stored;
            }
            if (!any) return Result.NeedHelper;
            if (count == 0) return Result.NothingReady;
            for (int i = 0; i < totals.Length; i++)
                if (data.Bag[i] + totals[i] > Stack) return Result.TooFull;
            return Result.Ok;
        }

        /// <summary>Collect all settled helper output or leave every inventory intact. Does not advance the clock.</summary>
        public Result CollectAll(int relayId, long now)
        {
            var result = CanCollectAll(relayId,out _);
            if (result != Result.Ok) return result;
            int count = 0;
            for (int i = 0; i < data.Buildings.Count; i++)
            {
                var s = data.Buildings[i];
                if (s.Stored > 0 && Helper(s.Kind)) count += TakeOutput(i,now);
            }
            Harvest(count);
            return Result.Ok;
        }

        public Result UpgradeHelper(int id, long now)
        {
            int index = data.Buildings.FindIndex(b => b.Id == id && Helper(b.Kind));
            if (index < 0) return Result.Invalid;
            var s = data.Buildings[index];
            if (s.Rank >= MaxHelperLevel) return Result.Limit;
            var cost = Rules.Upgrade(s.Rank);
            int fee = UpgradeFee(s.Rank);
            Result result = CanAfford(cost, fee);
            if (result != Result.Ok) return result;
            Pay(cost, fee);
            s.Rank++;
            s.Since = Math.Max(s.Since, now);
            data.Buildings[index] = s;
            Revision++;
            return Result.Ok;
        }
    }
}
