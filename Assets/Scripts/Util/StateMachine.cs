using UnityEngine;

namespace Mir.Util
{
    public class StateMachine : MonoBehaviour
    {
        [field: SerializeField] public Animator animator { get; private set; }
        [field: SerializeField] public State currentState { get; private set; }
        [field: SerializeField] public State nextState { get; private set; }

        public virtual void Start()
        {
            if (currentState != null)
            {
                currentState.Enter(animator);
            }
        }

        private void Update()
        {
            if (currentState != null)
            {
                currentState.Update();

                if (currentState.hasEnded)
                {
                    StartNextState();
                }
            }
        }

        public void SetState(State state)
        {
            if (state == null) return;

            if (currentState == null)
            {
                currentState = state;
                currentState.Enter(animator);
                return;
            }

            if (currentState.clip.name == state.clip.name) return;

            if (!currentState.clip.isLooping)
            {
                SetNextState(state);
                return;
            }

            else
            {
                currentState = state;
            }

            if (currentState != null) currentState.Enter(animator);
        }

        public void SetNextState(State state)
        {
            nextState = state;
        }

        public void StartNextState()
        {
            if (nextState == null) return;

            if (currentState.clip.name == nextState.clip.name)
            {
                nextState = null;
                return;
            }

            currentState = nextState;
            nextState = null;

            if (currentState != null) currentState.Enter(animator);

        }
    }
}