using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlatformerMotor2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Horizontal movement speed")]
    [SerializeField] private float moveSpeed = 7f;

    [Tooltip("Initial upward vertical velocity")]
    [SerializeField] private float jumpForce = 12f;

    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheck;

    [SerializeField] private float groundRadius = 0.15f;

    [Tooltip("Layers treated as ground or platforms.")]
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D _rb;
    private float _horizontalInput;
    public bool _isGrounded;
    private Animator animator;
    private bool jumped;
    private SantaCommandReceiver command;
    public float CurrentHorizontalInput => _horizontalInput;
    public bool IsGrounded => _isGrounded;
    public float CoyoteTime = 0;
    private float CoyoteTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        command = GetComponent<SantaCommandReceiver>();
    }

    private void Update()
    {
        if (groundCheck != null)
        {
            
            if(Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer))
            {
                _isGrounded = true;
                CoyoteTimer = CoyoteTime;
            }
            else
            {
                CoyoteTimer -= Time.deltaTime;
                if (CoyoteTimer < 0 || jumped)
                {
                    CoyoteTimer = 0;
                    _isGrounded = false;
                }
            }
        }
        else
        {
            _isGrounded = false;

        }
        //if(animator != null)
        //{
        //    animator.SetBool("Jumped", IsGrounded);
        //}
        if (IsGrounded && !jumped)
        {
            animator.SetBool("Jumped", true);
            if(command != null)
            {
                command.jump = false;
            }
        }
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_horizontalInput * moveSpeed, _rb.linearVelocity.y);

        if (_horizontalInput > 0.01f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (_horizontalInput < -0.01f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    public void SetHorizontalMove(float input)
    {
        _horizontalInput = Mathf.Clamp(input, -1f, 1f);
    }

    public void TryJump()
    {
        if (_isGrounded)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
            _isGrounded = false;
            
            animator.SetBool("Jumped", false);
            if(command != null)
            {
                command.jump = true;
            }
            jumped = true;
            Invoke("checkLand", 1);
        }
        
    }
    private void checkLand()
    {
        jumped = false;
    }
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}