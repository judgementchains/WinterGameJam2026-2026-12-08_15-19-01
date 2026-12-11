using UnityEngine;

[RequireComponent(typeof(PlatformerMotor2D))]
public class SantaCommandReceiver : MonoBehaviour
{
    private PlatformerMotor2D _motor;

    private void Awake()
    {
        _motor = GetComponent<PlatformerMotor2D>();
    }

    public void MoveLeft()
    {
        _motor.SetHorizontalMove(-1f);
    }

    public void MoveRight()
    {
        _motor.SetHorizontalMove(1f);
    }

    public void SetHorizontalDirection(float direction)
    {
        _motor.SetHorizontalMove(direction);
    }

    public void StopHorizontal()
    {
        _motor.SetHorizontalMove(0f);
    }

    public void Jump()
    {
        _motor.TryJump();
    }
}