using UnityEngine;
using UnityEngine.Events;

namespace Mir.Util
{
    [CreateAssetMenu(fileName = "State", menuName = "Scriptable Objects/State")]
    public class State : ScriptableObject
    {
        [field: SerializeField] public AnimationClip clip { get; protected set; }

        public float time { get; private set; }
        public float fixedTime { get; private set; }

        public bool hasEnded { get; private set; }

        public virtual void Enter(Animator animator)
        {
            time = 0f;
            fixedTime = 0f;
            hasEnded = false;

            animator.Play(clip.name);
        }

        public virtual void Update()
        {
            time += Time.deltaTime;

            if (!clip.isLooping && !hasEnded && time >= clip.length)
            {
                onClipEnd?.Invoke();
                hasEnded = true;
            }

            onStateUpdate?.Invoke();
        }

        public UnityEvent onStateUpdate;
        public UnityEvent onClipEnd;
    }
}