using Mir.Input;
using Mir.Player.State;
using UnityEngine;

namespace Mir.Player
{
    public class Attack : MonoBehaviour
    {
        private InputSystem_Actions inputActions;
        private Movement movement;

        public bool attackRequested;
        public bool canAttack;
        public bool mustAttack;

        public static Attack Instance;

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.Log("Found more than one Attack. Should be one.");
            }
            Instance = this;
        }

        void Start()
        {
            inputActions = new InputSystem_Actions();
            movement = GetComponent<Movement>();

            inputActions.Player.Attack.started += ctx => attackRequested = ctx.ReadValueAsButton();

            inputActions.Player.Attack.Enable();
            GameEventsManager.Instance.onPlayerDeath += inputActions.Player.Attack.Disable;
        }

        private void Update()
        {
            HandleAttack();
        }

        private void HandleAttack()
        {
            canAttack = CheckCanAttack();

            if (attackRequested)
            {
                if (!canAttack) return;

                mustAttack = true;
                attackRequested = false;
            }

            if (mustAttack)
            {
                if (Utils.Instance.stateMachine.currentState != PlayerStateMachine.Instance.idleSwordState) return;

                Utils.Instance.stateMachine.SetState(PlayerStateMachine.Instance.attack1State);
                Utils.Instance.stateMachine.SetNextState(PlayerStateMachine.Instance.currentState);

                mustAttack = false;
            }
        }

        private bool CheckCanAttack()
        {
            if (movement.sprinting) return false;

            if (Utils.Instance.stateMachine.currentState == PlayerStateMachine.Instance.idleSwordState) return true;
            if (Utils.Instance.stateMachine.currentState == PlayerStateMachine.Instance.attack1State) return true;
            if (Utils.Instance.stateMachine.currentState == PlayerStateMachine.Instance.attack2State) return true;
            if (Utils.Instance.stateMachine.currentState == PlayerStateMachine.Instance.attack3State) return true;

            Debug.LogError("CanAttack deðiþkeni kontrol edilirken atlanan bir koþul var!");
            return false;
        }
    }
}
