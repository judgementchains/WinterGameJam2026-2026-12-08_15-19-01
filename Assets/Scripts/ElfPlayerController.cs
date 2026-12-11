using UnityEngine;

[RequireComponent(typeof(PlatformerMotor2D))]
public class ElfPlayerController : MonoBehaviour
{
    private PlatformerMotor2D _motor;

    private void Awake()
    {
        _motor = GetComponent<PlatformerMotor2D>();
    }

    private void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        _motor.SetHorizontalMove(moveInput);

        if (Input.GetButtonDown("Jump"))
        {
            _motor.TryJump();
        }
    }
}