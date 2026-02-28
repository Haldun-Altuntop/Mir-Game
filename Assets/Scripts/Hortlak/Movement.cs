using UnityEngine;

namespace Mir.Hortlak
{
    public class Movement : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float triggerTreshold;
        [SerializeField] private bool triggered;
        [SerializeField] private int facing;
        [SerializeField] private float speed = 3f;
        private HortlakStateMachine stateMachine;

        private Rigidbody2D rb;

        void Start()
        {
            if (target == null) target = GameObject.FindWithTag("Player").transform;
            rb = GetComponent<Rigidbody2D>();
            stateMachine = GetComponent<HortlakStateMachine>();
        }

        
        void Update()
        {
            ControlFacing();
            ControlTriggered();
        }

        private void FixedUpdate()
        {
            if (triggered)
            {
                rb.linearVelocity = new Vector2(facing * speed, rb.linearVelocity.y);
            }
            else rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }


        private void ControlTriggered()
        {
            float distance = (target.position.x - transform.position.x) * facing;
            triggered = distance < triggerTreshold;
            stateMachine.Triggered = triggered;
        }

        private void ControlFacing()
        {
            if (target.position.x < transform.position.x) Facing = -1;
            if (transform.position.x < target.position.x) Facing = 1;
        }

        public int Facing
        {
            get
            {
                return facing; 
            }

            set
            {
                if (value != facing)
                {
                    transform.Rotate(new Vector3(0, 180));
                    facing = value;
                }
            }
        }
    }
}
