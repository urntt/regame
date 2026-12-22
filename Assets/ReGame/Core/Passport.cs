using System;
using System.Collections.Generic;

namespace ReGame.Core
{
    public enum Stamp { Hearth, Helpers, Skills, Journey, Chimes, Festival, Courier, Beacon, Freight, Forge, Treasures, Eclipse }

    public static class Passport
    {
        public const int SkillTarget = 4;
        public static readonly IReadOnlyList<Stamp> All = Array.AsReadOnly((Stamp[])Enum.GetValues(typeof(Stamp)));
    }

    public readonly struct StampProgress
    {
        public readonly int Current, Required;
        public bool Earned => Required > 0 && Current == Required;

        internal StampProgress(int current, int required)
        {
            Current = Math.Min(current,required);
            Required = required;
        }
    }

    public sealed partial class Adventure
    {
        public int Stamps
        {
            get
            {
                int count = 0;
                foreach (var stamp in Passport.All) if (Progress(stamp).Earned) count++;
                return count;
            }
        }

        /// <summary>Read a permanent milestone without mutating the island. Unknown stamps have no target.</summary>
        public StampProgress Progress(Stamp stamp)
        {
            // Only durable facts belong here. A removed building, resting ray or changed outfit must never revoke a stamp.
            int Check(bool achieved) => achieved ? 1 : 0;
            int count = 0;
            switch (stamp)
            {
                case Stamp.Hearth:
                    return new StampProgress(Check(Done(Goal.Bench))+Check(Done(Goal.Roof)),2);
                case Stamp.Helpers:
                    return new StampProgress(Check(Done(Goal.Helper))+Check(Done(Goal.Collect)),2);
                case Stamp.Skills:
                    for (var job = Profession.Woodcutting; job <= Profession.Combat; job++)
                        count += Check(Skill(job) >= Passport.SkillTarget);
                    return new StampProgress(count,(int)Profession.Combat+1);
                case Stamp.Journey:
                    for (var goal = Goal.Gather; goal < Goal.Beyond; goal++) count += Check(Done(goal));
                    return new StampProgress(count,(int)Goal.Beyond);
                case Stamp.Chimes:
                    return new StampProgress(ChimeCount+Check(HasRay),WindChimes.All.Count+1);
                case Stamp.Festival:
                    return new StampProgress(RepairedClocks+Check(Harbor != HarborLight.Waiting),PrismBoard.Count+1);
                case Stamp.Courier:
                    for (int i = 0; i < FlightCourse.Count; i++) count += Check(Record((SkyRoute)i).Medal > Medal.None);
                    return new StampProgress(count,FlightCourse.Count);
                case Stamp.Beacon:
                    return new StampProgress((int)Beacon,(int)BeaconStage.Lit);
                case Stamp.Freight:
                    return new StampProgress(Deliveries,Lighthouse.RequiredDeliveries(Finish.Twilight));
                case Stamp.Forge:
                    return new StampProgress(Owned(Gear.Blade)+Owned(Gear.Coat),2*Rules.MaxTier);
                case Stamp.Treasures:
                    for (var relic = Relic.Falcon; relic <= Relic.Sparrow; relic++) count += Check(Has(relic));
                    return new StampProgress(count,(int)Relic.Sparrow);
                case Stamp.Eclipse:
                    return new StampProgress(Check(Has(Relic.Eclipse)),1);
                default:
                    return default;
            }
        }
    }
}
