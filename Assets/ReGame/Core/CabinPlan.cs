using System;
using System.Collections.Generic;
using static ReGame.Core.Rules;

namespace ReGame.Core
{
    /// <summary>A proposed single-room cabin. The front is the shared direction of door and stairs.</summary>
    public readonly struct CabinPlan : IEquatable<CabinPlan>
    {
        public readonly int X, Z, Face;
        public const int Steps = 7;
        public const int StairIndex = 2;

        public CabinPlan(int x, int z, int face)
        {
            X = x;
            Z = z;
            Face = face;
        }

        public bool Equals(CabinPlan other) => X == other.X && Z == other.Z && Face == other.Face;

        public Structure Step(int index, Finish style = Finish.Hearth)
        {
            switch (index)
            {
                case 0: return new Structure(Piece.Floor,X,Z,Face,style);
                case 1: return new Structure(Piece.Door,X,Z,Face,style);
                case StairIndex: return new Structure(Piece.Stairs,X,Z,Face,style);
                case 3:
                case 4:
                case 5: return new Structure(Piece.Wall,X,Z,(Face+index-2)&3,style);
                case 6: return new Structure(Piece.Roof,X,Z,Face,style);
                default: throw new ArgumentOutOfRangeException(nameof(index));
            }
        }
    }

    /// <summary>Read-only survey of the complete footprint. Existing pieces keep their own finish and ID.</summary>
    public sealed class CabinProgress
    {
        public readonly CabinPlan Plan;
        public readonly Result Layout;
        public readonly int NextIndex = -1;
        public readonly int Installed;
        public readonly IReadOnlyList<Cost> Materials;
        private readonly int built;
        public bool Complete => Layout == Result.Ok && NextIndex < 0;
        public bool Includes(int index) => (uint)index < CabinPlan.Steps && (built & (1<<index)) != 0;

        private static bool Matches(Structure existing, Structure step) =>
            existing.At(step.X,step.Z) && existing.Kind == step.Kind &&
            (step.Kind is Piece.Floor or Piece.Roof || step.Face == existing.Face);

        internal CabinProgress(CabinPlan plan, IReadOnlyList<Structure> existing)
        {
            Plan = plan;
            var projected = new List<Structure>(existing.Count+CabinPlan.Steps);
            for (int i = 0; i < existing.Count; i++) projected.Add(existing[i]);
            var amounts = new int[Items.Count];
            Layout = (uint)plan.Face < 4 ? Result.Ok : Result.Invalid;
            for (int i = 0; i < CabinPlan.Steps; i++)
            {
                var step = plan.Step(i);
                bool present = false;
                for (int j = 0; j < existing.Count; j++)
                    if (Matches(existing[j],step)) { present = true; break; }
                if (present)
                {
                    built |= 1<<i;
                    Installed++;
                    continue;
                }
                if (NextIndex < 0) NextIndex = i;
                if (Layout == Result.Ok) Layout = Construction.Check(projected,step);
                projected.Add(step);
                foreach (var cost in BuildCost(step.Kind)) amounts[(int)cost.Item] += cost.Count;
            }
            var bill = new List<Cost>();
            foreach (var item in Items)
                if (amounts[(int)item] > 0) bill.Add(new Cost(item,amounts[(int)item]));
            Materials = bill.AsReadOnly();
        }
    }

    public sealed partial class Adventure
    {
        private CabinProgress lastCabin;
        private int surveyedRevision;

        /// <summary>Reuse the same survey while the cursor stays on one site and the adventure is unchanged.</summary>
        public CabinProgress Survey(CabinPlan plan)
        {
            if (lastCabin == null || surveyedRevision != Revision || !lastCabin.Plan.Equals(plan))
            {
                lastCabin = new CabinProgress(plan,Buildings);
                surveyedRevision = Revision;
            }
            return lastCabin;
        }
    }
}
