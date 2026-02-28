using Mir.Util;
using UnityEngine;

namespace Mir.Player.State
{
    [CreateAssetMenu(fileName = "Player Action Holder", menuName = "Scriptable Objects/Player Action Holder")]
    public class PlayerActionHolder: ActionHolder
	{
        public void OnStandStateEnd()
        {
            Utils.Instance.stateMachine.StartNextState();
        }

        public void OnAttack1StateEnd()
        {
            if (Player.Attack.Instance.mustAttack)
            {
                Utils.Instance.stateMachine.SetNextState(PlayerStateMachine.Instance.attack2State);
                Player.Attack.Instance.mustAttack = false;
            }

            else
            {
                Utils.Instance.stateMachine.SetNextState(PlayerStateMachine.Instance.idleSwordState);
            }

            Utils.Instance.stateMachine.StartNextState();
        }

        public void OnAttack2StateEnd()
        {
            if (Player.Attack.Instance.mustAttack)
            {
                Utils.Instance.stateMachine.SetNextState(PlayerStateMachine.Instance.attack3State);
                Player.Attack.Instance.mustAttack = false;
            }

            else
            {
                Utils.Instance.stateMachine.SetNextState(PlayerStateMachine.Instance.idleSwordState);
            }

            Utils.Instance.stateMachine.StartNextState();
        }

        public void OnAttack3StateEnd()
        {
            if (Player.Attack.Instance.mustAttack)
            {
                Utils.Instance.stateMachine.SetNextState(PlayerStateMachine.Instance.attack1State);
                Player.Attack.Instance.mustAttack = false;
            }

            else
            {
                Utils.Instance.stateMachine.SetNextState(PlayerStateMachine.Instance.idleSwordState);
            }

            Utils.Instance.stateMachine.StartNextState();
        }
    }
}