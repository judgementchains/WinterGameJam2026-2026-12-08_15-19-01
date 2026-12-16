using UnityEngine;

[RequireComponent(typeof(PlatformerMotor2D))]
public class ElfPlayerController : MonoBehaviour
{
    private PlatformerMotor2D _motor;
    private Animator animator;
    private void Awake()
    {
        _motor = GetComponent<PlatformerMotor2D>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (!DeathZone2D._isRestarting && !GoalZone2D._isTriggered)
        {
            float moveInput = Input.GetAxisRaw("Horizontal");

            _motor.SetHorizontalMove(moveInput);

            if (Input.GetButtonDown("Jump"))
            {
                _motor.TryJump();
            }
            animator.SetFloat("Movement", Mathf.Abs(moveInput));
        }
        else
        {
            _motor.SetHorizontalMove(0f);
            animator.SetFloat("Movement", Mathf.Abs(0f));
        }


        
        
    }
}