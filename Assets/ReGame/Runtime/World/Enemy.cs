using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal enum Behavior { Idle, Pursue, Charging, Recovering, Defeated }

    /// <summary>An encounter-local enemy. Warnings freeze the origin, facing and footprint before impact.</summary>
    internal sealed class Enemy
    {
        public readonly Beast Kind;
        public readonly BeastSpec Spec;
        public readonly Monster Model;
        public readonly Vector3 Spawn;
        public readonly float Phase;
        public readonly bool Arena, Eclipse;
        public readonly Vector3[] Marks = new Vector3[5];
        public int MarkCount { get; private set; }
        public int Health { get; private set; }
        public float HitTime { get; private set; }
        public float Timer { get; private set; }
        public Behavior State { get; private set; }
        public Pattern Move { get; private set; }
        public Vector3 Aim { get; private set; }
        public Vector3 End { get; private set; }
        public Vector3 RushLine => (End-Position).Flat();
        public Vector3 Direction { get; private set; }
        public Vector3 Position => Model.Root.position;
        public bool Alive => State != Behavior.Defeated;
        public bool Angry => Kind is Beast.Warden or Beast.Leviathan && Health*2 <= Spec.Health;
        public bool Aggressive => State is Behavior.Charging or Behavior.Recovering or Behavior.Pursue;
        public Telegraph Attack => Combat.Attack(Move);
        public bool Charging => State == Behavior.Charging;
        public float Charge => Charging ? Mathf.Clamp01(1-Timer/warning) : 0;
        public bool Flying => Kind is Beast.Wisp or Beast.Warden or Beast.Leviathan;
        public float Height => Kind switch
        {
            Beast.Moss => 1.49f, Beast.Wisp => 2.26f, Beast.Guard => 3.85f, _ => 4.88f
        };
        public Vector3 Center => Position + Y(Kind == Beast.Moss ? .72f : Kind == Beast.Wisp ? 1.47f : 1.89f);
        public Color32 Essence => Kind switch
        {
            Beast.Moss => Mint, Beast.Guard => Aqua, Beast.Leviathan => Angry ? C(0xff7817) : Aqua,
            Beast.Warden when Eclipse => C(0xff6f3b), _ => C(0xeb8bff)
        };
        private readonly Island land;
        private float warning, cooldown, snap, speed, unhurt;
        private int turns;

        public Enemy(Level level, Beast kind, float x, float z, float phase)
        {
            Kind = kind;
            Phase = phase;
            land = level.Land;
            Arena = level.Zone is Region.Vault or Region.Tideforge;
            Eclipse = level.Eclipse;
            Spec = Combat.Stats(kind,Eclipse);
            Model = new Monster(level.Root,land.Paint,kind,Eclipse);
            Spawn = land.Point(x,z);
            Reset();
        }

        private void Reset()
        {
            Model.Root.gameObject.SetActive(true);
            Model.Root.SetPositionAndRotation(Spawn,Turn(180));
            Model.Root.localScale = Vector3.one;
            State = Behavior.Idle;
            Health = Spec.Health;
            HitTime = snap = speed = unhurt = Timer = 0;
            cooldown = .66f + Phase*.067f;
            turns = 0;
            Model.Pose(Phase,0,0,0,0,0,false);
        }

        public int Damage(int amount)
        {
            if (!Alive) return 0;
            int damage = Mathf.Min(amount,Health);
            Health -= damage;
            HitTime = .167f;
            unhurt = 0;
            if (Health == 0)
            {
                State = Behavior.Defeated;
                Timer = 0;
            }
            else if (State == Behavior.Idle) State = Behavior.Pursue;
            return damage;
        }

        public bool CanHit(Hero hero, bool burst, Technique skill = Technique.Windburst)
        {
            if (!Alive) return false;
            Vector3 delta = Center - hero.Head;
            Vector3 flat = delta.Flat();
            if (burst && skill == Technique.DragonBreath)
            {
                var forward = hero.Facing;
                if (!Combat.InLance(Vector3.Dot(flat,forward),Vector3.Cross(flat,forward).y,Spec.Radius)) return false;
                return Mathf.Abs(delta.y) <= 3.24f && Sight.Visible(hero.Head,Center,null);
            }
            float distance = flat.magnitude;
            float reach = (burst ? Combat.BurstRadius : Combat.BladeReach) + Spec.Radius;
            if (distance > reach || Mathf.Abs(delta.y) > (burst ? 4.5f : 2.91f)) return false;
            if (!burst && distance > Spec.Radius && Vector3.Dot(hero.Facing,flat/distance) < .49f) return false;
            return Sight.Visible(hero.Head,Center,null);
        }

        private Vector3 OnGround(Vector3 point)
        {
            float rim = Arena ? 17.25f : land.Rim(Mathf.Atan2(point.x,point.z))*.91f;
            point = Vector3.ClampMagnitude(point.Flat(),rim);
            return land.Point(point.x,point.z);
        }

        private float Free(Vector3 from, Vector3 dir, float distance)
        {
            if (distance < .001f || Arena) return distance;
            float r = Mathf.Clamp(Spec.Radius*.77f,.32f,.86f);
            if (Physics.SphereCast(from+Y(r+.43f),r,dir,out var hit,distance,Hero.SceneryMask,QueryTriggerInteraction.Ignore))
                return Mathf.Max(0,hit.distance-.065f);
            return distance;
        }

        private void Walk(Vector3 to, float targetSpeed, float dt)
        {
            var delta = (to-Position).Flat();
            var direction = delta.normalized;
            float length = Mathf.Min(targetSpeed*dt,delta.magnitude);
            speed = Mathf.MoveTowards(speed,length/Mathf.Max(dt,.0001f),dt*12);
            if (length < .001f) return;
            if (!Arena && Free(Position,direction,length+.14f) < length)
            {
                int side = Mathf.Sin(Phase*7) > 0 ? 1 : -1;
                for (int k = 0; k < 5; k++)
                {
                    Vector3 alt = Turn((k%2 == 0 ? side : -side)*(47+29*(k/2)))*direction;
                    if (Free(Position,alt,length+.27f) < length+.12f) continue;
                    direction = alt;
                    break;
                }
                length = Free(Position,direction,length);
            }
            Model.Root.position = OnGround(Position+direction*length);
        }

        private void Face(Vector3 dir, float dt)
        {
            if (dir.sqrMagnitude < .001f) return;
            Quaternion q = Quaternion.LookRotation(dir);
            Model.Root.rotation = Quaternion.RotateTowards(Model.Root.rotation,q,dt*345f);
        }

        private void Prepare(Pattern attack, Hero target)
        {
            State = Behavior.Charging;
            Move = attack;
            Direction = (target.Position-Position).Flat().normalized;
            if (Direction.sqrMagnitude < .5f) Direction = Model.Root.forward;
            Model.Root.rotation = Quaternion.LookRotation(Direction);
            float distance = (target.Position-Position).Flat().magnitude;
            warning = Timer = Attack.Delay * (Angry ? .87f : 1);
            Aim = target.Position + Y(.96f);
            End = Position;
            MarkCount = 0;
            switch (attack)
            {
                case Pattern.Pounce:
                case Pattern.Rush:
                    float length = attack == Pattern.Pounce ? Mathf.Min(3.14f,distance) : Mathf.Clamp(distance+2.6f,4.55f,12);
                    End = OnGround(Position+Direction*Free(Position,Direction,length));
                    if (attack == Pattern.Pounce) Marks[MarkCount++] = End;
                    else if (RushLine.sqrMagnitude > .0001f) Direction = RushLine.normalized;
                    break;
                case Pattern.Quake:
                case Pattern.Cleave:
                case Pattern.Sunburst:
                case Pattern.Corona:
                case Pattern.Scald:
                case Pattern.Backwash:
                case Pattern.Maelstrom:
                    Marks[MarkCount++] = Position;
                    break;
                case Pattern.Stars:
                case Pattern.Storm:
                    Marks[MarkCount++] = OnGround(target.Position);
                    int satellites = attack == Pattern.Stars ? 2 : 4;
                    for (int i = 0; i < satellites; i++)
                        Marks[MarkCount++] = OnGround(target.Position +
                            Turn(i*360f/satellites+90)*Direction*(satellites==2 ? 4.89f : 6.86f));
                    break;
            }
        }

        public bool Covers(Vector3 point)
        {
            float radius = Attack.Radius;
            if (Move == Pattern.Rush)
            {
                Vector3 delta = (point-Position).Flat();
                Vector3 line = RushLine;
                float lengthSquared = line.sqrMagnitude;
                if (lengthSquared < .0001f) return false;
                float along = Vector3.Dot(delta,line);
                return along >= 0 && along <= lengthSquared &&
                    (delta-line*(along/lengthSquared)).sqrMagnitude <= radius*radius;
            }
            if (Combat.IsPolar(Move))
            {
                Vector3 offset = (point-Position).Flat();
                return Attack.Covers(offset.magnitude,Vector3.SignedAngle(Direction,offset,Vector3.up));
            }
            for (int i = 0; i < MarkCount; i++)
                if ((point-Marks[i]).Flat().sqrMagnitude <= radius*radius) return true;
            return false;
        }

        public int Spread => Move == Pattern.Shards ? Combat.ShardsPerSide : 0;

        public Vector3 ShotDirection(int index) => Turn(index*Combat.ShardAngle)*(Aim-Center).normalized;

        private void Recover()
        {
            if (Move == Pattern.Rush || Move == Pattern.Pounce) Model.Root.position = End;
            State = Behavior.Recovering;
            Timer = Attack.Rest * (Angry ? .76f : 1);
            snap = .29f;
            turns++;
        }

        public void Tick(Encounter field, Hero target, float time, float dt)
        {
            float t = time + Phase;
            var delta = (target.Position-Position).Flat();
            float distance = delta.magnitude;
            if (!Alive)
            {
                Timer += dt;
                if (Timer < .42f)
                {
                    Model.Root.localScale = Vector3.one*(1-Mathf.SmoothStep(0,1,Timer/.42f));
                    Model.Root.rotation *= Rot(0,dt*225,0);
                }
                else if (Model.Root.gameObject.activeSelf) Model.Root.gameObject.SetActive(false);
                if (!Arena && Timer > (Kind == Beast.Guard ? 105 : 54) && (Spawn-target.Position).magnitude > 9)
                    Reset();
                return;
            }
            HitTime = Mathf.Max(0,HitTime-dt);
            snap = Mathf.Max(0,snap-dt);
            cooldown -= dt;
            Timer -= dt;
            unhurt += dt;
            float away = (target.Position-Spawn).Flat().magnitude;
            if (!Arena && Aggressive && away > (Kind == Beast.Guard ? 26 : 21) && unhurt > 3f)
            {
                State = Behavior.Idle;
                Health = Spec.Health;
                cooldown = 1.1f;
            }

            if (State == Behavior.Idle)
            {
                var wander = Spawn + Polar(t*.35f,Kind == Beast.Guard ? .86f : 2.36f);
                Walk(wander,.88f,dt);
                Face((wander-Position).Flat(),dt);
                if (Arena || (distance < Spec.Alert && away < 19 && Sight.Visible(Center,target.Head,null)))
                {
                    State = Behavior.Pursue;
                    cooldown = Mathf.Max(.31f,cooldown);
                }
            }
            else if (State == Behavior.Pursue)
            {
                Face(delta,dt);
                Pattern move = Combat.Next(Kind,turns,Angry,Eclipse);
                bool ranged = move is Pattern.Orb or Pattern.Shards or Pattern.Stars or Pattern.Storm or Pattern.Spiral;
                float range = move is Pattern.Scald or Pattern.Maelstrom ? 16f :
                    move is Pattern.Sunburst or Pattern.Corona ? 10.3f :
                    ranged ? (Arena ? 27 : Spec.Reach+3) : move == Pattern.Rush ? 10.86f : Spec.Reach;
                bool clear = Arena || Sight.Visible(Center,target.Head,null);
                if (cooldown <= 0 && distance <= range && clear)
                    Prepare(move,target);
                else if (!clear || distance > range*.8f)
                    Walk(target.Position,Spec.Speed*(Angry ? 1.24f : 1),dt);
                else if (Kind == Beast.Wisp && distance < 2.76f)
                    Walk(Position-delta,Spec.Speed*.6f,dt);
                else speed = 0;
            }
            else if (State == Behavior.Charging)
            {
                speed = 0;
                if (Timer <= 0)
                {
                    field.Fire(this,target);
                    Recover();
                }
            }
            else if (State == Behavior.Recovering)
            {
                if (Timer <= 0) State = Behavior.Pursue;
                else if (Kind == Beast.Wisp)
                    Walk(Position+Turn(90)*delta,1.10f,dt);
            }
            Model.Pose(t,dt,speed,Charge,snap,HitTime,Angry);
        }
    }
}
