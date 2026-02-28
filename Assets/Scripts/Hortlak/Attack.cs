using UnityEngine;

namespace Mir.Hortlak
{
    public class Attack : MonoBehaviour
    {
        [SerializeField] private float attackTreshold; // Attackable distance between target
        public int attackDamage;
        [SerializeField] private bool canAttack;
        [SerializeField] private bool attacked;
        public bool canMakeDamage;
        [SerializeField] private Transform target;
        [SerializeField] private AttackArea attackArea;
        private BoxCollider2D bc;
        private Movement movement;
        private HortlakStateMachine stateMachine;

        [Header("Attack Check")]
        [SerializeField] private LayerMask attackableLayer; // Editörden "Ground" layer'ýný seçmelisin
        [SerializeField] private Vector2 attackTreshloldCheckSize = new Vector2(0.1f, 0.8f);

        void Start()
        {
            if (target == null) target = GameObject.FindWithTag("Player").transform;
            bc = GetComponent<BoxCollider2D>();
            movement = GetComponent<Movement>();
            stateMachine = GetComponent<HortlakStateMachine>();

            attackArea = GetComponentInChildren<AttackArea>();
        }

        
        void Update()
        {
            HandleCanAttack();

            attackArea.Enabled = canMakeDamage;
        }

        private void OnDrawGizmos()
        {
            if (bc != null)
            {
                Gizmos.color = Color.red;
                Vector2 checkPos = (Vector2)transform.position + bc.offset + ((bc.size.x / 2) * movement.Facing * Vector2.right);
                Gizmos.DrawWireCube(checkPos, attackTreshloldCheckSize);
            }
        }

        private void HandleCanAttack()
        {
            canAttack = Physics2D.OverlapBox(
                (Vector2)transform.position + bc.offset + ((bc.size.x / 2) * movement.Facing * Vector2.right),
                attackTreshloldCheckSize,
                0f,
                attackableLayer
            );
            stateMachine.CanAttack = canAttack;
        }
    }
}
