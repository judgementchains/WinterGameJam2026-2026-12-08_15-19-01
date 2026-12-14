using UnityEngine;

[RequireComponent(typeof(PlatformerMotor2D))]
public class SantaCommandReceiver : MonoBehaviour
{
    private PlatformerMotor2D _motor;
    private Animator _animator;

    public float speed = 1f;
    public CapsuleCollider2D CrouchCollider;
    public ButtonFunction CrouchButton;
    public bool jump;

    private void Awake()
    {
        _motor = GetComponent<PlatformerMotor2D>();
        _animator = GetComponentInChildren<Animator>();
    }

    [ContextMenu("Test / Move Left")]
    public void MoveLeft()
    {
        float moveAmount = speed > 0f ? -speed : -1f;
        _motor.SetHorizontalMove(moveAmount);

        if (_animator != null)
        {
            _animator.SetFloat("Speed", 2f);
        }
    }

    [ContextMenu("Test / Move Right")]
    public void MoveRight()
    {
        float moveAmount = speed > 0f ? speed : 1f;
        _motor.SetHorizontalMove(moveAmount);

        if (_animator != null)
        {
            _animator.SetFloat("Speed", 2f);
        }
    }

    public void SetHorizontalDirection(float direction)
    {
        _motor.SetHorizontalMove(direction);

        if (_animator != null)
        {
            _animator.SetFloat("Speed", Mathf.Abs(direction) > 0.01f ? 2f : 1f);
        }
    }

    [ContextMenu("Test / Stop Horizontal")]
    public void StopHorizontal()
    {
        _motor.SetHorizontalMove(0f);

        if (_animator != null)
        {
            _animator.SetFloat("Speed", 1f);
        }
    }

    [ContextMenu("Test / Jump")]
    public void Jump()
    {
        if (CrouchCollider != null && !CrouchCollider.isActiveAndEnabled && CrouchButton != null)
        {
            CrouchButton.Switch = false;
            UnCrouch();
        }

        _motor.TryJump();
        jump = !_motor.IsGrounded;
    }

    [ContextMenu("Test / Crouch")]
    public void Crouch()
    {
        if (_animator != null)
        {
            _animator.SetBool("crouch", true);
        }

        if (CrouchCollider != null)
        {
            CrouchCollider.enabled = false;
        }
    }

    [ContextMenu("Test / UnCrouch")]
    public void UnCrouch()
    {
        if (_animator != null)
        {
            _animator.SetBool("crouch", false);
        }

        if (CrouchCollider != null)
        {
            CrouchCollider.enabled = true;
        }
    }

    private void Update()
    {
        // Keep public jump flag synced for ButtonFunction sprite updates
        if (_motor != null)
        {
            jump = !_motor.IsGrounded;
        }
    }
}