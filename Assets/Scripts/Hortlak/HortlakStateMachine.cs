using Mir.Util;
using UnityEngine;

namespace Mir.Hortlak
{
    public class HortlakStateMachine : StateMachine
    {
        [Header("States")]

        public State spawnState;
        public State idleState;
        public State walkState;
        public State hurtState;
        public State attackState;
        public State dieState;

        public bool CanAttack { get; set; }
        public bool Triggered { get; set; }

        public override void Start()
        {
            base.Start();
            
            if (currentState == null) SetState(spawnState);
            if (nextState == null) SetNextState(idleState);
        }

        private void FixedUpdate()
        {
            if (CanAttack)
            {
                if (nextState != idleState) SetNextState(idleState);
                if (currentState != attackState) SetState(attackState);
                return;
            }

            if (Triggered)
            {
                if (currentState != walkState) SetState(walkState);
                return;
            }

            else
            {
                if (currentState != idleState) SetState(idleState);
            }
        }
    }
}
