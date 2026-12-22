using System;
using System.Collections.Generic;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    /// <summary>Owns the current room's actors and projectiles. A new visit starts a fresh encounter.</summary>
    internal sealed partial class Encounter
    {
        private struct Bolt
        {
            public Vector3 Point, Velocity;
            public float Radius, Life;
            public int Power;
            public Color32 Color;
        }

        public readonly List<Enemy> Enemies = new List<Enemy>();
        private readonly List<Bolt> bolts = new List<Bolt>();
        private readonly Level level;
        private readonly Effects fx;
        private readonly Action<int> hurt;
        private readonly Action<Enemy,Hero,bool> threat;
        private bool cleared;
        private int alive;
        private float firstPulse;
        private Vector3 echoPoint;
        public int Wave { get; private set; }
        public bool Vault => level.Zone == Region.Vault;
        public bool Won => Vault && Wave == 3 && cleared || Tide?.Stage == TideStage.Won;
        public Enemy Boss { get; private set; }
        public float Intermission { get; private set; }
        public int Remaining => alive;
        public bool Fighting { get; private set; }
        private double elapsed;
        public VaultFinish Finish => new VaultFinish(level.Eclipse,VaultFinish.Measure(elapsed));

        public void Advance(float seconds)
        {
            if (Vault && Wave > 0 && !Won) elapsed += seconds;
        }

        public Encounter(Level level, Effects effects, Action<int> hurt, Action<Enemy,Hero,bool> threat, TideRun tide = null)
        {
            Tide = tide;
            this.level = level;
            fx = effects;
            this.hurt = hurt;
            this.threat = threat;
            if (level.Zone != Region.Wilds) return;

            Add(Beast.Moss,0,-23);
            Add(Beast.Moss,-14,-20);
            Add(Beast.Moss,13,-17);
            Add(Beast.Moss,5,-7);
            Add(Beast.Moss,-9,-5);
            Add(Beast.Moss,-26,4);
            Add(Beast.Moss,22,6);
            Add(Beast.Moss,19,23);
            Add(Beast.Moss,-15,25);
            Add(Beast.Wisp,-20,-12);
            Add(Beast.Wisp,20,-7);
            Add(Beast.Wisp,-24,19);
            Add(Beast.Wisp,31,15);
            Add(Beast.Wisp,0,8);
            Add(Beast.Guard,0,27);
        }

        private void Add(Beast type, float x, float z)
        {
            var spot = level.Land.Point(x,z);
            if (!Vault && Tide == null)
            {
                for (int attempt = 0; attempt < 9; attempt++)
                {
                    if (!Physics.CheckSphere(spot+Y(.91f),.76f,Hero.SceneryMask,QueryTriggerInteraction.Ignore))
                        break;
                    Vector3 p = V(x,0,z) + Polar(attempt*2.4f,1.89f+attempt*.31f);
                    spot = level.Land.Point(p.x,p.z);
                }
            }
            var creature = new Enemy(level,type,spot.x,spot.z,Enemies.Count*.773f);
            Enemies.Add(creature);
            alive++;
            if (type is Beast.Warden or Beast.Leviathan || type == Beast.Guard && Tide == null) Boss = creature;
            if (!Vault && Tide == null) return;
            fx.Pulse(creature.Position+Y(.19f),Aqua,2.07f);
            fx.Scatter(creature.Position+Y(.9f),Lilac,20,1,1);
        }

        private static readonly Color32 Lilac = C(0xe782ff);

        public void ReleaseActors()
        {
            foreach (Enemy enemy in Enemies)
            {
                enemy.Model.Root.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(enemy.Model.Root.gameObject);
            }
            Enemies.Clear();
            Boss = null;
            alive = 0;
        }

        private void NextWave()
        {
            ReleaseActors();
            Wave++;
            cleared = false;
            Intermission = 0;
            if (level.Eclipse && Wave == 2)
            {
                Add(Beast.Guard,0,3);
                Add(Beast.Wisp,10,-3);
                Add(Beast.Wisp,-10,-3);
                return;
            }
            switch (Wave)
            {
                case 1:
                    Add(Beast.Moss,-4,-1);
                    Add(Beast.Moss,4,2);
                    Add(Beast.Wisp,0,9);
                    if (level.Eclipse)
                    {
                        Add(Beast.Moss,7,-6);
                        Add(Beast.Wisp,-8,5);
                    }
                    break;
                case 2:
                    Add(Beast.Moss,-8,8);
                    Add(Beast.Moss,6,-7);
                    Add(Beast.Wisp,-10,-6);
                    Add(Beast.Wisp,9,6);
                    break;
                case 3:
                    Add(Beast.Warden,0,5);
                    break;
            }
        }

        public Enemy Nearest(Vector3 position, Beast? type = null)
        {
            float d = float.MaxValue;
            Enemy result = null;
            foreach (var e in Enemies)
            {
                if (!e.Alive || (type.HasValue && e.Kind != type)) continue;
                float distance = (e.Center-position).sqrMagnitude;
                if (distance < d) { result = e; d = distance; }
            }
            return result;
        }

        public bool InReach(Hero hero)
        {
            foreach (var e in Enemies) if (e.CanHit(hero,false)) return true;
            return false;
        }

        private void Shoot(Vector3 point, Vector3 velocity, float radius, int power, Color32 tint)
        {
            bolts.Add(new Bolt { Point = point, Velocity = velocity, Radius = radius, Power = power, Life = 4, Color = tint });
        }

        private void Nova(Vector3 point, float turn, int damage)
        {
            const int count = Combat.NovaRays;
            for (int i = 0; i < count; i++)
                Shoot(point,Polar((i+turn)*Mathf.PI*2/count,7.47f),Combat.Attack(Pattern.Spiral).Radius,damage,Lilac);
        }

        public void Fire(Enemy e, Hero player)
        {
            threat(e,player,false);
            var power = e.Attack.Power;
            var origin = e.Center;
            switch (e.Move)
            {
                case Pattern.Orb:
                case Pattern.Shards:
                    float speed = e.Move == Pattern.Orb ? 8.2f : 10.78f;
                    for (int i = -e.Spread; i <= e.Spread; i++)
                        Shoot(origin,e.ShotDirection(i)*speed,e.Attack.Radius,power,e.Essence);
                    fx.Scatter(origin,e.Essence,9,.59f,1);
                    break;
                case Pattern.Spiral:
                    echoPoint = e.Position+Y(.96f);
                    Nova(echoPoint,0,power);
                    if (e.Angry) firstPulse = .49f;
                    break;
                case Pattern.Corona:
                case Pattern.Sunburst:
                case Pattern.Scald:
                case Pattern.Backwash:
                case Pattern.Maelstrom:
                    SolarImpact(e);
                    if (e.Covers(player.Position)) hurt(power);
                    break;
                case Pattern.Rush:
                    for (int i = 0; i < 10; i++)
                    {
                        var step = Vector3.Lerp(e.Position,e.End,i*.11f);
                        fx.Scatter(step+Y(.26f),e.Essence,5,1.3f,4);
                    }
                    fx.Pulse(e.End+Y(.23f),e.Essence,2.23f);
                    if (e.Covers(player.Position)) hurt(power);
                    break;
                default:
                    for (int i = 0; i < e.MarkCount; i++)
                    {
                        fx.Pulse(e.Marks[i]+Y(.18f),e.Essence,e.Attack.Radius,.27f);
                        fx.Scatter(e.Marks[i]+Y(.38f),e.Essence,23,1.69f,14);
                    }
                    if (e.Covers(player.Position)) hurt(power);
                    break;
            }
        }

        private void SolarImpact(Enemy e)
        {
            var hit = e.Attack;
            if (e.Kind == Beast.Leviathan && hit.HalfAngle < 180)
                fx.Scald(e.Position,e.Direction,hit,e.Angry);
            if (hit.HalfAngle >= 180)
            {
                for (int i = 0; i < 26; i++)
                {
                    Vector3 center = e.Position+Polar(Mathf.PI*2*i/26,hit.Inner+.47f);
                    fx.Scatter(center+Y(.25f),e.Essence,4,1.46f,9);
                }
                fx.Pulse(e.Position+Y(.19f),Gold,hit.Radius,.31f);
                fx.Pulse(e.Position+Y(.27f),e.Essence,hit.Radius,.48f);
                return;
            }
            for (int sector = 0; sector < hit.Sectors; sector++)
            {
                var d = Turn(sector*360f/hit.Sectors)*e.Direction;
                for (int j = 1; j <= 9; j++)
                {
                    Vector3 p = e.Position+d*(j*hit.Radius/9);
                    fx.Scatter(p+Y(.19f),j%2 == 0 ? Gold : e.Essence,4,1.32f,11);
                }
            }
        }

        /// <summary>Show the earliest area hit underfoot before a projectile that has yet to launch.</summary>
        public Enemy WarningAt(Vector3 position)
        {
            Enemy area = null, ranged = null;
            foreach (var e in Enemies)
            {
                if (!e.Charging) continue;
                if (e.Covers(position))
                {
                    if (area == null || area.Timer > e.Timer) area = e;
                }
                else if (e.Move is Pattern.Orb or Pattern.Spiral or Pattern.Shards &&
                    (ranged == null || ranged.Timer > e.Timer))
                    ranged = e;
            }
            return area ?? ranged;
        }

        private void Bolts(Hero hero, float dt)
        {
            if (firstPulse > 0)
            {
                firstPulse -= dt;
                if (firstPulse <= 0) Nova(echoPoint,.5f,Combat.Attack(Pattern.Spiral).Power);
            }
            for (int i = bolts.Count-1; i >= 0; i--)
            {
                var shot = bolts[i];
                Vector3 delta = shot.Velocity*dt;
                var lower = hero.Position+Y(.39f);
                var nearest = lower+Y(Mathf.Clamp(shot.Point.y-lower.y,0,1.11f));
                float u = Mathf.Clamp01(Vector3.Dot(nearest-shot.Point,delta)/Mathf.Max(.00001f,delta.sqrMagnitude));
                Vector3 distance = nearest-(shot.Point+delta*u);
                bool blocked = Physics.SphereCast(shot.Point,shot.Radius*.58f,shot.Velocity.normalized,
                    out var hit,delta.magnitude,Hero.SceneryMask,QueryTriggerInteraction.Ignore);
                bool contact = distance.magnitude < shot.Radius+.34f && (!blocked || u*delta.magnitude <= hit.distance);
                shot.Life -= dt;
                if (blocked || contact || shot.Life <= 0)
                {
                    if (contact) hurt(shot.Power);
                    fx.Scatter(shot.Point,shot.Color,8,.63f,2);
                    bolts.RemoveAt(i);
                    continue;
                }
                shot.Point += delta;
                bolts[i] = shot;
                var m = fx.Hints;
                m.Gem(shot.Point,Vector3.one*shot.Radius,shot.Color,7,4);
                m.Gem(shot.Point,Vector3.one*shot.Radius*1.25f,C(0xff4c82,88),6,3);
                m.Cone(shot.Point,shot.Point-shot.Velocity*.18f,shot.Radius*.93f,0,C(0xff6bab,145),6);
                m.Ring(shot.Point+shot.Velocity.normalized*shot.Radius,shot.Velocity.normalized,
                    shot.Radius*.76f,.051f,Cream,10);
            }
        }

        public void Tick(Hero hero, float time, float dt)
        {
            if (Tide != null && !TickChamber(hero,dt)) return;
            if (Vault)
            {
                if (Wave == 0 && hero.Position.z > -11.46f) NextWave();
                else if (cleared && Wave < 3)
                {
                    Intermission -= dt;
                    if (Intermission <= 0) NextWave();
                }
            }
            alive = 0;
            Fighting = false;
            Vector3 push = Vector3.zero;
            foreach (var e in Enemies)
            {
                bool charging = e.Charging;
                e.Tick(this,hero,time,dt);
                if (e.Charging && !charging) threat(e,hero,true);
                if (!e.Alive) continue;
                alive++;
                if (e.Aggressive) Fighting = true;
                if (e.Charging) Warnings.Draw(fx.Hints,level.Land,e,time);
                if (hero.Dodging) continue;
                Vector3 d = (hero.Position-e.Position).Flat();
                float gap = e.Spec.Radius+.34f-d.magnitude;
                if (gap > 0 && Mathf.Abs(hero.Position.y-e.Position.y) < 1.61f)
                    push += (d.sqrMagnitude > .001f ? d.normalized : hero.Facing)*gap;
            }
            if (push.sqrMagnitude > .000001f) hero.Push(Vector3.ClampMagnitude(push,dt*6.5f));
            if (Vault && Wave > 0 && alive == 0 && !cleared)
            {
                cleared = true;
                Intermission = 2.65f;
                bolts.Clear();
                firstPulse = 0;
            }
            Bolts(hero,dt);
        }
    }
}
