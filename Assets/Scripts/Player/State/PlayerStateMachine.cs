using UnityEngine;

namespace Mir.Player.State
{
    public class PlayerStateMachine : Util.StateMachine
    {
        [Header("States")]

        public Util.State idleState;
        public Util.State runState;
        public Util.State slideState;
        public Util.State fallState;
        public Util.State standState;
        public Util.State jumpState;
        public Util.State idleSwordState;
        public Util.State runSwordState;
        public Util.State attack1State;
        public Util.State attack2State;
        public Util.State attack3State;

        public bool IsFastFalling { get; set; }
        public bool MustJump { get; set; }
        public bool IsSprinting { get; set; }
        public bool IsAttacking { get; set; }
        public bool IsMoving { get; set; }
        public bool IsGrounded { get; set; }

        public static PlayerStateMachine Instance;

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogError("Found more than one Player State Machine in the scene. There should only be one Player State Machine per scene.");
            }
            Instance = this;
        }

        public override void Start()
        {
            base.Start();
            ItemSystem.Instance.onItemChange += OnPlayerItemChange;
        }

        private void OnPlayerItemChange(int index)
        {
            
        }

        private void Update()
        {
            if (IsAttacking) return;

            if (!IsGrounded)
            {
                if (IsFastFalling)
                {
                    if (currentState != fallState) SetState(fallState);
                }
                else
                {
                    SetState(idleState);
                }

                return;
            }

            if (MustJump)
            {
                //SetState(jumpState); Bu satýr geçici olrak devre dýþý. Jump State içindeki time deðiþkenini güncellemediðinden animasyonun sonuna olaþýldýðý anlaþýlamýyor.
                return;
            }

            if (IsSprinting)
            {
                if (nextState != currentState) SetNextState(currentState);
                if (currentState != slideState) SetState(slideState);
                return;
            }

            if (IsMoving)
            {
                if (currentState != runState)
                {
                    SetState(runState);
                    return;
                }
            }
            else
            {
                if (currentState != idleState)
                {
                    SetState(idleState);
                    return;
                }
            }
        }       
    }
}