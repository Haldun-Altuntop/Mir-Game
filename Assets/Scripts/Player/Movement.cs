using Mir.Input;
using Mir.Player.State;
using System.Collections;
using UnityEngine;

namespace Mir.Player
{
    public class Movement : MonoBehaviour
    {
        private InputSystem_Actions inputActions;
        private PlayerStateMachine stateMachine;

        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private BoxCollider2D bc;

        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpForce = 10f;
        [SerializeField] private float gravityMultiplier = 2.5f;
        [SerializeField] private float sprintForce;

        [SerializeField] private int movement;

        [SerializeField] private bool jumpRequested;
        [SerializeField] private bool mustJump;
        [SerializeField] private bool isGrounded;
        [field: SerializeField] public bool isFalling { get; private set; }
        [SerializeField] private bool isFastFalling;

        [SerializeField] private int touchingWall; // -1 left, 1 right, 0 none

        [Header("Sprint")]

        [SerializeField] private bool canSprint;
        [SerializeField] private bool sprintRequested;
        [SerializeField] private bool mustSprint;
        [field: SerializeField] public bool sprinting { get; private set; }
        [SerializeField] private bool mustStand;

        [Header("Ground Check")]
        [SerializeField] private LayerMask groundLayer; // Editörden "Ground" layer'ýný seçmelisin
        [SerializeField] private Vector2 groundCheckSize = new Vector2(0.8f, 0.1f);

        private float defaultGravity;

        void Start()
        {
            InitializeComponents();

            inputActions = new InputSystem_Actions();

            inputActions.Player.Move.started += ctx => movement = (int)ctx.ReadValue<Vector2>().x;
            inputActions.Player.Move.performed += ctx => movement = (int)ctx.ReadValue<Vector2>().x;
            inputActions.Player.Move.canceled += ctx => movement = (int)ctx.ReadValue<Vector2>().x;

            inputActions.Player.Jump.started += ctx => jumpRequested = true;

            inputActions.Player.Sprint.started += ctx => sprintRequested = true;

            inputActions.Enable();
            inputActions.Player.Enable();

            GameEventsManager.Instance.onPlayerDeath += DisableInputEvents;
        }

        private void FixedUpdate()
        {
            HandleIsGrounded();
            HandleMovement();
            HandleJump();
            HandleIsFalling();
            HandleSprint();

            stateMachine.IsGrounded = isGrounded;
        }

        private void OnDrawGizmos()
        {
            if (bc != null)
            {
                Gizmos.color = Color.red;
                Vector2 checkPos = (Vector2)transform.position + bc.offset + (Vector2.down * (bc.size.y / 2));
                Gizmos.DrawWireCube(checkPos, groundCheckSize);
            }
        }

        private void DisableInputEvents()
        {
            inputActions.Player.Disable();
        }

        /// <summary>
        /// Bu projede 'Sprint' ifadesi 'Dash' ifadesi yerine kullanýlmýþtýr.
        /// </summary>

        private void HandleSprint()
        {
            if (isGrounded && movement != 0 && !sprinting)
            {
                canSprint = true;
            }

            else
            {
                canSprint = false;
            }

            if (sprintRequested)
            {
                if (canSprint)
                {
                    mustSprint = true;
                }

                sprintRequested = false;
            }

            if (mustSprint)
            {
                rb.linearVelocity = new Vector2(sprintForce * Utils.Instance.Facing, rb.linearVelocity.y);
                mustSprint = false;
                sprinting = true;
            }

            if (sprinting)
            {
                if (rb.linearVelocityX * Utils.Instance.Facing < 4)
                {
                    rb.linearVelocityX = 0;
                    sprinting = false;
                }
            }

            stateMachine.IsSprinting = sprinting;
        }

        private void HandleIsGrounded()
        {
            // Karakterin ayaklarýnýn biraz altýna görünmez bir kutu çizer
            isGrounded = Physics2D.OverlapBox(
                (Vector2)transform.position + bc.offset + (Vector2.down * (bc.size.y / 2)),
                groundCheckSize,
                0f,
                groundLayer
            );
        }

        private void HandleIsFalling()
        {
            if (rb.linearVelocity.y < 0 && !isGrounded)
            {
                isFalling = true;
            }

            else
            {
                isFalling = false;
            }

            if (isFalling)
            {
                if (rb.linearVelocity.y < -3f)
                {
                    rb.gravityScale = defaultGravity * gravityMultiplier;
                    isFastFalling = true;
                }
                else
                {
                    isFastFalling = false;
                    rb.gravityScale = defaultGravity;
                }
            }

            else
            {
                rb.gravityScale = defaultGravity;
                isFastFalling = false;
            }

            stateMachine.IsFastFalling = isFastFalling;
        }

        private void HandleMovement()
        {
            if (touchingWall != 0 && movement == touchingWall) return;

            if (sprinting) return;

            rb.linearVelocity = new Vector2(movement * moveSpeed, rb.linearVelocity.y);

            if (movement != 0) Utils.Instance.Facing = movement;

            stateMachine.IsMoving = movement != 0;
        }

        private void HandleJump()
        {
            if (jumpRequested)
            {
                if (isGrounded)
                {
                    if (!sprinting)
                    {
                        mustJump = true;
                    }
                }

                else
                {
                    if (isFastFalling)
                    {
                        mustJump = true;
                    }
                }

                jumpRequested = false;
            }

            stateMachine.MustJump = mustJump;

            if (mustJump && isGrounded)
            {
                //StartCoroutine(Jump());
                /*TEMPORARY*/ rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                mustJump = false;
            }
        }

        private IEnumerator Jump()
        {
            yield return new WaitForSeconds(stateMachine.jumpState.clip.length / 2);

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            stateMachine.MustJump = mustJump; // Bu satýr, akýþý state machine içine gönderebilmek için gereklidir.
        }

        private void InitializeComponents()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (bc == null) bc = GetComponent<BoxCollider2D>();

            stateMachine = GetComponent<PlayerStateMachine>();

            defaultGravity = rb.gravityScale;
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            //HandleIsGrounded(collision);
            HandleTouchingWall(collision);
        }

        private void HandleTouchingWall(Collision2D collision)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.x == 1f)
                {
                    touchingWall = -1;
                    break;
                }

                else if (contact.normal.x == -1f)
                {
                    touchingWall = 1;
                    break;
                }

                else
                {
                    touchingWall = 0;
                }
            }
        }

        private void HandleIsGrounded(Collision2D collision)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    isGrounded = true;
                    return;
                }
            }

            isGrounded = false;
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            //isGrounded = false; // Bu kod ileride sýkýntý çýkarabilir

            touchingWall = 0;
        }
    }

}