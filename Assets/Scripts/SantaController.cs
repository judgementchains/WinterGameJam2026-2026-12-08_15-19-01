using UnityEngine;

[RequireComponent(typeof(PlatformerMotor2D))]
public class SantaCommandReceiver : MonoBehaviour
{
    private PlatformerMotor2D _motor;
    public float speed;
    private Animator animator;
    public CapsuleCollider2D CrouchCollider;
    public ButtonFunction CrouchButton;
    public bool jump;
    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        _motor = GetComponent<PlatformerMotor2D>();
    }

    public void MoveLeft()
    {
        _motor.SetHorizontalMove(-speed);
        animator.SetFloat("Speed", 2);
    }

    public void MoveRight()
    {
        _motor.SetHorizontalMove(speed);
        animator.SetFloat("Speed", 2);
    }

    public void SetHorizontalDirection(float direction)
    {
        _motor.SetHorizontalMove(direction);
    }

    public void StopHorizontal()
    {
        _motor.SetHorizontalMove(0f);
        animator.SetFloat("Speed", 1);
    }

    public void Jump()
    {
        if (!CrouchCollider.isActiveAndEnabled && CrouchButton != null)
        {
            CrouchButton.Switch = false;
            UnCrouch();
        }
        _motor.TryJump();
    }
    public void Crouch()
    {
        
        animator.SetBool("crouch", true);
        Debug.Log("Crouch");
        CrouchCollider.enabled = false;
    }
    public void UnCrouch()
    {
        
        animator.SetBool("crouch", false);
        Debug.Log("UnCrouch");
        CrouchCollider.enabled = true;

    }
    private void Update()
    {
        
    }
}