using System;
using System.Collections.Generic;

namespace ReGame.Core
{
    public enum TideRoom { Sluice, Kiln, Reef, Spindle, Nest }
    public enum TideStage { Choose, Fighting, Won, Abandoned }
    public enum Technique { Windburst, DragonBreath }

    /// <summary>One trip through two chambers and the nest. A saved island retains records, never a live battle.</summary>
    public sealed class TideRun
    {
        public const int Routes = 4;
        public const int Blessings = 2;
        public const int Seals = 2;
        public const float SealRadius = 1.97f;
        public const float ChargeSeconds = .48f;
        public const float SealX = 9.5f;
        public const int Healing = 12;
        public const int Temper = 28;
        public const int Ward = 30;
        public const int ReefDiscount = 10;
        public const float ReefCooldown = 2.15f;
        public const int Hearts = 2;
        public const int Coins = 108;
        public const int Experience = 130;
        private static readonly IReadOnlyList<Beast>[] Hosts =
        {
            Array.AsReadOnly(new[] { Beast.Moss, Beast.Moss, Beast.Guard, Beast.Wisp }),
            Array.AsReadOnly(new[] { Beast.Moss, Beast.Wisp, Beast.Wisp, Beast.Guard, Beast.Moss }),
            Array.AsReadOnly(new[] { Beast.Wisp, Beast.Wisp, Beast.Guard, Beast.Wisp, Beast.Moss }),
            Array.AsReadOnly(new[] { Beast.Guard, Beast.Guard, Beast.Wisp }),
            Array.AsReadOnly(new[] { Beast.Leviathan })
        };

        private readonly TideRoom[] choices = new TideRoom[Blessings];
        private double elapsed, chamberTime;
        private int defeated, seals;
        private float charging;
        private int chargingIndex = -1;
        public TideStage Stage { get; private set; }
        public TideRoom Room { get; private set; }
        public int Depth { get; private set; }
        public int Route => Depth == Blessings ? 2*(int)choices[0]+(int)choices[1]-(int)TideRoom.Reef : -1;
        public int Time => VaultFinish.Measure(elapsed);
        public float RoomTime => (float)chamberTime;
        public float SealCharge => charging/ChargeSeconds;
        public int ChargingIndex => chargingIndex;
        public int Activated => (seals & 1)+(seals >> 1);
        public bool RequiresSeals => Stage == TideStage.Fighting && HasSeals(Room);
        public int Remaining { get; private set; }
        public bool Active => Stage is TideStage.Choose or TideStage.Fighting;
        public TideRoom? First => Depth > 0 ? choices[0] : (TideRoom?)null;
        public TideRoom? Second => Depth > 1 ? choices[1] : (TideRoom?)null;

        internal TideRun() { }

        public static IReadOnlyList<Beast> Roster(TideRoom room) => (uint)room < Hosts.Length
            ? Hosts[(int)room] : Array.Empty<Beast>();
        public static bool HasSeals(TideRoom room) => room is TideRoom.Sluice or TideRoom.Spindle;
        public static float PlateX(int index) => index == 0 ? -SealX : SealX;
        public static float PlateZ(int index) => index == 0 ? 2.63f : -2.63f;
        public bool Charged(int index) => (uint)index < Seals && (seals & (1 << index)) != 0;
        public bool Has(TideRoom boon) => Active && (First == boon || Second == boon);
        public TideRoom Option(bool right) => Depth == Blessings ? TideRoom.Nest : (TideRoom)(Depth*2+(right ? 1 : 0));

        /// <summary>Both doors have fixed destinations at each fork. Repeated selections cannot restart a room.</summary>
        public Result Choose(TideRoom room)
        {
            if (Stage != TideStage.Choose || room != Option(false) && room != Option(true)) return Result.Invalid;
            Room = room;
            Stage = TideStage.Fighting;
            Remaining = Hosts[(int)room].Count;
            defeated = seals = 0;
            chamberTime = 0;
            chargingIndex = -1;
            charging = 0;
            return Result.Ok;
        }

        public bool Available(int slot) => Stage == TideStage.Fighting && (uint)slot < Hosts[(int)Room].Count &&
            (defeated & (1 << slot)) == 0;

        internal void Defeat(int slot)
        {
            defeated |= 1 << slot;
            Remaining--;
            Advance();
        }

        private void Advance()
        {
            if (Remaining > 0 || RequiresSeals && Activated < Seals) return;
            if (Room == TideRoom.Nest) Stage = TideStage.Won;
            else
            {
                choices[Depth++] = Room;
                Stage = TideStage.Choose;
            }
        }

        internal void Abandon()
        {
            if (Active) Stage = TideStage.Abandoned;
        }

        /// <summary>Only a grounded traveler can charge one plate. Leaving before it lights loses the partial charge.</summary>
        public bool Tick(float dt, float x, float z, bool grounded)
        {
            if (Stage != TideStage.Fighting || !(dt > 0) || float.IsInfinity(dt)) return false;
            elapsed += dt;
            chamberTime += dt;
            if (!RequiresSeals) return false;
            int index = -1;
            if (grounded)
            {
                for (int i = 0; i < Seals; i++)
                {
                    if (Charged(i)) continue;
                    float dx = x-PlateX(i), dz = z-PlateZ(i);
                    if (dx*dx+dz*dz <= SealRadius*SealRadius) { index = i; break; }
                }
            }
            if (index != chargingIndex)
            {
                chargingIndex = index;
                charging = 0;
            }
            if (index < 0) return false;
            charging += dt;
            if (charging < ChargeSeconds) return false;
            seals |= 1 << index;
            charging = 0;
            chargingIndex = -1;
            Advance();
            return true;
        }

        internal static bool Valid(Profile p)
        {
            if (p.TideTimes == null || p.TideTimes.Length != Routes || (uint)p.Technique > (uint)Technique.DragonBreath)
                return false;
            int wins = p.Defeated[(int)Beast.Leviathan];
            int records = 0;
            foreach (int time in p.TideTimes)
            {
                if (time < 0) return false;
                if (time > 0) records++;
            }
            if (wins == 0) return records == 0 && p.Technique == Technique.Windburst;
            return records > 0 && records <= wins && (p.Visited & 1 << (int)Region.Tideforge) != 0 &&
                p.Defeated[(int)Beast.Guard] > 0 && p.Defeated[(int)Beast.Warden] > 0;
        }
    }

    public sealed partial class Adventure
    {
        public TideRun Tide { get; private set; }
        public bool DragonUnlocked => Defeated(Beast.Leviathan) > 0;
        public Technique Technique => data.Technique;
        public int TideBest(int route) => (uint)route < TideRun.Routes ? data.TideTimes[route] : 0;

        public Result BeginTide()
        {
            if (!VaultCleared || !Visited(Region.Tideforge)) return Result.Locked;
            if (Tide?.Active == true) return Result.Invalid;
            Tide = new TideRun();
            return Result.Ok;
        }

        public void EndTide()
        {
            Tide?.Abandon();
            Tide = null;
        }

        /// <summary>Change only the selected technique. Combat timers are held by Life.</summary>
        public Result SelectTechnique(Technique skill)
        {
            if ((uint)skill > (uint)Technique.DragonBreath) return Result.Invalid;
            if (skill == Technique.DragonBreath && !DragonUnlocked) return Result.Locked;
            if (skill == data.Technique) return Result.Ok;
            data.Technique = skill;
            Revision++;
            return Result.Ok;
        }

        /// <summary>Credit an undefeated roster slot exactly once. The last hit, rewards, route and unlock commit together.</summary>
        public Result TideLoot(TideRun trip, TideRoom room, int slot, out Item item, out int count, out int coins)
        {
            item = Item.Amber;
            count = coins = 0;
            if (trip == null || trip != Tide || room != trip.Room || !trip.Available(slot)) return Result.Invalid;
            var beast = TideRun.Roster(room)[slot];
            if (beast != Beast.Leviathan)
            {
                Result paid = Loot(beast,out item,out count,out coins);
                if (paid != Result.Ok) return paid;
            }
            else
            {
                if (trip.Route < 0 || trip.RoomTime <= 0 || trip.Time <= 0 || !VaultCleared) return Result.Invalid;
                if (Bag(Item.Heart) > Rules.Stack-TideRun.Hearts || Coins > Rules.MaxCoins-TideRun.Coins ||
                    Defeated(beast) == int.MaxValue) return Result.TooFull;
                item = Item.Heart;
                count = TideRun.Hearts;
                coins = TideRun.Coins;
                Deposit(item,count,true);
                data.Coins += coins;
                data.Defeated[(int)beast]++;
                Practice(Profession.Combat,TideRun.Experience);
                int best = TideBest(trip.Route);
                if (best == 0 || trip.Time < best) data.TideTimes[trip.Route] = trip.Time;
                Revision++;
            }
            trip.Defeat(slot);
            return Result.Ok;
        }
    }
}
