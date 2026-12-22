using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    internal enum DrillPhase { Ready, Approach, Charge, Early, Hit, Counter, Expired, Success }

    /// <summary>Practice measures timing only. No movement checks, rewards, consumables or skill gains.</summary>
    internal sealed class DodgeLesson
    {
        public readonly Telegraph Attack = Combat.Attack(Pattern.Pounce);
        public const float Lead = 1.1f;
        private readonly Life practice;
        private float timer, cooldown;
        private bool attempted;
        public DrillPhase Phase { get; private set; }
        public int Damage { get; private set; }
        public float Remaining => practice.Riposte;
        public float Charge => Phase == DrillPhase.Charge ? 1-timer/Attack.Delay : 0;
        public float Window => 1-Combat.DodgeDuration/Attack.Delay;
        public float Dash { get; private set; }
        public int Counters { get; private set; }
        public bool CanStart => Phase is not (DrillPhase.Approach or DrillPhase.Charge or DrillPhase.Counter);

        public DodgeLesson(Adventure player) => practice = new Life(player);

        public void Start()
        {
            practice.Restore();
            attempted = false;
            Dash = cooldown = 0;
            Damage = 0;
            Phase = DrillPhase.Approach;
            timer = Lead;
        }

        public void Advance(float dt, bool dodge, bool strike)
        {
            if (CanStart) return;
            practice.Tick(dt,false);
            Dash = Mathf.Max(0,Dash-dt);
            cooldown = Mathf.Max(0,cooldown-dt);
            if (Phase == DrillPhase.Counter)
            {
                if (practice.Riposte <= 0) Phase = DrillPhase.Expired;
                else if (strike && practice.Swing(false,99,out var hit,true) == Result.Ok && hit.Riposte)
                {
                    Counters++;
                    Damage = hit.Damage;
                    Phase = DrillPhase.Success;
                }
                return;
            }
            if (dodge && cooldown <= 0)
            {
                attempted = true;
                Dash = Combat.DodgeDuration;
                cooldown = Combat.DodgeCooldown;
            }
            timer -= dt;
            if (timer > 0) return;
            if (Phase == DrillPhase.Approach)
            {
                timer += Attack.Delay;
                Phase = DrillPhase.Charge;
                return;
            }
            practice.Hit(Attack.Power,Dash > 0,out bool armed);
            Phase = armed ? DrillPhase.Counter : attempted ? DrillPhase.Early : DrillPhase.Hit;
        }
    }
}
