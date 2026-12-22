using System;

namespace ReGame.Core
{
    public enum Pattern { Pounce, Orb, Quake, Rush, Shards, Cleave, Stars, Spiral, Storm, Corona, Sunburst,
        Scald, Backwash, Maelstrom }

    public readonly struct BeastSpec
    {
        public readonly int Health;
        public readonly float Speed, Radius, Alert, Reach;

        public BeastSpec(int health, float speed, float radius, float alert, float reach)
        {
            Health = health;
            Speed = speed;
            Radius = radius;
            Alert = alert;
            Reach = reach;
        }
    }

    public readonly struct Telegraph
    {
        public readonly float Delay, Radius, Rest, Inner, HalfAngle;
        public readonly int Power, Sectors;

        public Telegraph(float delay, float radius, float rest, int power,
            float inner = 0, int sectors = 1, float halfAngle = 180)
        {
            Delay = delay;
            Radius = radius;
            Rest = rest;
            Power = power;
            Inner = inner;
            Sectors = sectors;
            HalfAngle = halfAngle;
        }

        /// <summary>Polar test for a ground effect. Angles are in degrees relative to the frozen facing.</summary>
        public bool Covers(float distance, float degrees)
        {
            if (distance < Inner || distance > Radius) return false;
            float step = 360f/Sectors;
            float angle = Math.Abs(degrees % step);
            return Math.Min(angle,step-angle) <= HalfAngle;
        }
    }

    public readonly struct Strike
    {
        public readonly int Damage;
        public readonly bool Critical, Burst, Riposte;
        public readonly int Stage;

        internal Strike(int damage, bool critical, bool burst, int stage, bool riposte)
        {
            Damage = damage;
            Critical = critical;
            Burst = burst;
            Stage = stage;
            Riposte = riposte;
        }
    }

    public static class Combat
    {
        public const float FoodCooldown = 2.5f;
        public const float FoodDuration = 9;
        public const float SurgeCooldown = 3.2f;
        public const float Invulnerable = .62f;
        public const float DodgeDuration = .245f;
        public const float DodgeCooldown = .62f;
        public const float RiposteWindow = 2;
        public const int RiposteBonus = 50;
        public const float BladeReach = 3.02f;
        public const float BurstRadius = 5.9f;
        public const float ChainWindow = 1.03f;
        public const int CriticalBonus = 65;
        public const int BladesPerCombo = 3;
        public const int FalconPower = 8;
        public const int TurtleHealth = 40;
        public const int ManaPerSecond = 6;
        public const int RelicMana = 4;
        public const int FoodMana = 5;
        public const int EclipseHeal = 16;
        public const int NovaRays = 15;
        public const int ShardsPerSide = 2;
        public const float ShardAngle = 16;
        public const float LanceReach = 18;
        public const float LanceWidth = 1.1f;
        public const int LanceFactor = 205;
        public const int LanceCost = 29;

        public static BeastSpec Stats(Beast beast, bool eclipse = false) => beast switch
        {
            Beast.Moss => new BeastSpec(59,2.62f,.63f,9.6f,2.65f),
            Beast.Wisp => new BeastSpec(76,3.32f,.54f,12.3f,8.8f),
            Beast.Guard => new BeastSpec(526,2.91f,1.06f,15.3f,3.15f),
            Beast.Leviathan => new BeastSpec(3650,4.91f,1.77f,60,4.19f),
            _ => eclipse ? new BeastSpec(2890,4.47f,1.27f,60,3.6f) : new BeastSpec(1440,3.48f,1.27f,60,3.6f)
        };

        public static bool IsPolar(Pattern move) => move is Pattern.Sunburst or Pattern.Corona or
            Pattern.Scald or Pattern.Backwash or Pattern.Maelstrom;

        public static Pattern Next(Beast kind, int attacks, bool enraged, bool eclipse = false)
        {
            switch (kind)
            {
                case Beast.Moss: return Pattern.Pounce;
                case Beast.Wisp: return Pattern.Orb;
                case Beast.Leviathan:
                    return (attacks % 8) switch
                    {
                        0 => Pattern.Scald, 1 => Pattern.Rush, 2 => Pattern.Backwash,
                        3 => Pattern.Shards, 4 => Pattern.Maelstrom, 5 => Pattern.Scald,
                        6 => enraged ? Pattern.Storm : Pattern.Rush, _ => enraged ? Pattern.Maelstrom : Pattern.Backwash
                    };
                case Beast.Guard:
                    return (attacks % 4) switch
                    {
                        0 => Pattern.Quake, 1 => Pattern.Rush, 2 => Pattern.Quake, _ => Pattern.Shards
                    };
                case Beast.Warden when eclipse:
                    return (attacks % 7) switch
                    {
                        0 => Pattern.Sunburst, 1 => Pattern.Corona, 2 => Pattern.Cleave,
                        3 => enraged ? Pattern.Storm : Pattern.Stars, 4 => Pattern.Rush,
                        5 => enraged ? Pattern.Sunburst : Pattern.Corona, _ => Pattern.Spiral
                    };
                default:
                    return (attacks % 6) switch
                    {
                        0 => Pattern.Cleave, 1 => Pattern.Stars, 2 => Pattern.Spiral,
                        3 => Pattern.Rush, 4 => enraged ? Pattern.Storm : Pattern.Cleave,
                        _ => enraged ? Pattern.Spiral : Pattern.Shards
                    };
            }
        }

        /// <summary>Warning and hit share a radius. Projectile patterns use projectile collision instead.</summary>
        public static Telegraph Attack(Pattern kind) => kind switch
        {
            Pattern.Pounce => new Telegraph(.81f,1.74f,1.53f,14),
            Pattern.Orb => new Telegraph(.88f,.33f,1.89f,17),
            Pattern.Quake => new Telegraph(1.24f,3.97f,1.63f,28),
            Pattern.Rush => new Telegraph(1.16f,1.66f,1.72f,27),
            Pattern.Shards => new Telegraph(.92f,.34f,1.84f,21),
            Pattern.Cleave => new Telegraph(1.07f,4.45f,1.30f,31),
            Pattern.Stars => new Telegraph(1.31f,2.46f,1.04f,30),
            Pattern.Spiral => new Telegraph(1.07f,.32f,1.39f,22),
            Pattern.Corona => new Telegraph(1.64f,14.7f,.78f,42,inner:3.94f),
            Pattern.Sunburst => new Telegraph(1.32f,17.7f,.84f,38,sectors:6,halfAngle:15),
            Pattern.Scald => new Telegraph(1.43f,19,.98f,40,halfAngle:38),
            Pattern.Backwash => new Telegraph(1.28f,6.94f,1.22f,39,inner:2.94f),
            Pattern.Maelstrom => new Telegraph(1.42f,21,.89f,45,sectors:3,halfAngle:31),
            _ => new Telegraph(1.24f,3.02f,1.14f,34)
        };

        public static int Mitigate(int damage, int armor)
        {
            if (damage <= 0) return 0;
            int defense = Math.Min(95,Math.Max(armor,0));
            return (int)Math.Max(1, ((long)damage * (100-defense) + 50)/100);
        }

        /// <summary>Horizontal lance volume relative to the traveler. The scene checks visibility and elevation.</summary>
        public static bool InLance(float forward, float side, float radius) =>
            forward >= 0 && forward <= LanceReach+radius && Math.Abs(side) <= LanceWidth+radius;

        public static int Damage(int attack, bool critical, int stage, bool burst, bool riposte = false,
            Technique skill = Technique.Windburst)
        {
            int factor = burst ? (skill == Technique.DragonBreath ? LanceFactor : 245) :
                stage == 3 ? 164 : stage == 2 ? 111 : 100;
            int bonus = !burst && riposte ? 100+RiposteBonus : 100;
            long scaled = (long)attack*factor*(critical ? 100+CriticalBonus : 100)*bonus;
            return (int)Math.Max(1,(scaled+500000)/1000000);
        }
    }

    /// <summary>Volatile combat state. The profile owns equipment and supplies even when this life ends.</summary>
    public sealed class Life
    {
        private readonly Adventure player;
        private float recovery, rest, comboTime, riposteLock;
        private int hp;
        public int Health => hp;
        public float Mana { get; private set; }
        public float Immunity { get; private set; }
        public float SkillDelay { get; private set; }
        public float AttackDelay { get; private set; }
        public float EatDelay { get; private set; }
        public float FoodBuff { get; private set; }
        public int Combo { get; private set; }
        public float Riposte { get; private set; }
        public bool Alive => hp > 0;
        public bool InCombat => rest > 0;
        public int ManaRate => player.Stats.ManaRate + (FoodBuff > 0 ? Combat.FoodMana : 0);
        public int ManaCost => (player.Technique == Technique.DragonBreath ? Combat.LanceCost : Rules.BurstCost) -
            (player.Tide?.Has(TideRoom.Reef) == true ? TideRun.ReefDiscount : 0);
        public float SkillCooldown => player.Tide?.Has(TideRoom.Reef) == true ? TideRun.ReefCooldown : Combat.SurgeCooldown;

        public Life(Adventure player)
        {
            this.player = player ?? throw new ArgumentNullException(nameof(player));
            Restore();
        }

        public void Restore()
        {
            hp = player.MaxHealth;
            Mana = Rules.MaxMana;
            Immunity = rest = recovery = comboTime = EatDelay = FoodBuff = SkillDelay = AttackDelay = 0;
            ClearRiposte();
            Combo = 0;
        }

        public void ClearRiposte() => riposteLock = Riposte = 0;

        public void ClampHealth() => hp = Math.Min(hp,player.MaxHealth);

        public void Tick(float dt, bool safe)
        {
            if (!Alive || dt <= 0 || float.IsNaN(dt) || float.IsInfinity(dt)) return;
            Immunity = Math.Max(0,Immunity-dt);
            AttackDelay = Math.Max(0,AttackDelay-dt);
            SkillDelay = Math.Max(0,SkillDelay-dt);
            EatDelay = Math.Max(0,EatDelay-dt);
            comboTime = Math.Max(0,comboTime-dt);
            riposteLock = Math.Max(0,riposteLock-dt);
            Riposte = Math.Max(0,Riposte-dt);
            if (comboTime <= 0) Combo = 0;
            Mana = Math.Min(Rules.MaxMana,Mana + dt * ManaRate);
            FoodBuff = Math.Max(0,FoodBuff-dt);
            rest = Math.Max(0,rest-dt);
            if ((!InCombat || safe) && hp < player.MaxHealth)
            {
                recovery += dt * (safe ? 9f : 3f);
                int gained = (int)recovery;
                recovery -= gained;
                hp = Math.Min(player.MaxHealth,hp+gained);
            }
        }

        public Result Eat(Item item)
        {
            if (EatDelay > 0) return Result.Cooldown;
            Result result = player.Eat(item,ref hp);
            if (result != Result.Ok) return result;
            EatDelay = Combat.FoodCooldown;
            FoodBuff = Combat.FoodDuration;
            return Result.Ok;
        }

        public void Engage() => rest = 5.4f;

        /// <summary>Consume one action. All targets in the arc share one critical roll and one riposte.
        /// The scene reports whether there is an unobstructed blade target before consuming the bonus.</summary>
        public Result Swing(bool burst, int roll, out Strike strike, bool meleeInReach = false)
        {
            strike = default;
            if (!Alive || roll < 0 || roll >= 100) return Result.Invalid;
            if (AttackDelay > 0 || (burst && SkillDelay > 0)) return Result.Cooldown;
            if (burst && Mana < ManaCost) return Result.LowMana;
            if (burst)
            {
                Mana -= ManaCost;
                AttackDelay = .54f;
                SkillDelay = SkillCooldown;
                Immunity = Math.Max(Immunity,.18f);
                Combo = 0;
                comboTime = 0;
            }
            else
            {
                Combo = (Combo % Combat.BladesPerCombo)+1;
                comboTime = Combat.ChainWindow;
                AttackDelay = Combo == Combat.BladesPerCombo ? .52f : .347f;
            }
            var stats = player.Stats;
            bool crit = roll < stats.CritPercent;
            bool counter = !burst && meleeInReach && Riposte > 0;
            if (counter)
            {
                hp = Math.Min(stats.MaxHealth,hp+stats.RiposteHeal);
                Riposte = 0;
            }
            if (!burst && meleeInReach && Combo == Combat.BladesPerCombo && player.Tide?.Has(TideRoom.Sluice) == true)
                hp = Math.Min(stats.MaxHealth,hp+TideRun.Healing);
            int damage = Combat.Damage(stats.Attack,crit,Combo,burst,counter,player.Technique);
            if (player.Tide?.Has(TideRoom.Kiln) == true) damage += damage*TideRun.Temper/100;
            strike = new Strike(damage,crit,burst,Combo,counter);
            return Result.Ok;
        }

        /// <summary>Returns actual hit point loss. A blocked hit consumes neither health nor grace time.</summary>
        public int Hit(int power, bool dodging) => Hit(power,dodging,out _);

        /// <summary>A hit that overlaps a dodge opens one counter window, even in a volley.</summary>
        public int Hit(int power, bool dodging, out bool armed)
        {
            armed = false;
            if (!Alive || power <= 0) return 0;
            if (dodging)
            {
                if (riposteLock <= 0)
                {
                    riposteLock = Combat.DodgeDuration;
                    Riposte = Combat.RiposteWindow;
                    armed = true;
                }
                return 0;
            }
            if (Immunity > 0) return 0;
            if (player.Tide?.Has(TideRoom.Spindle) == true) power = Combat.Mitigate(power,TideRun.Ward);
            int damage = Math.Min(hp,Combat.Mitigate(power,player.Defense));
            hp -= damage;
            Engage();
            Immunity = Combat.Invulnerable;
            return damage;
        }
    }
}
