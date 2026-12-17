
using UnityEngine;


public class ButtonFunction : MonoBehaviour
{
    public bool Toggle;
    public SantaCommandReceiver Command;
    [Tooltip("left, right, jump, crouch")]
    public string Action;
    public bool Switch;
    private bool active;
    public ButtonFunction oppositeDirection;
    //temporary, may be replaced with animations
    public Sprite SwitchOff;
    public Sprite SwitchOn;
    private SpriteRenderer SwitchRenderer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SwitchRenderer = GetComponent<SpriteRenderer>();
        active = true;
        Command = GameObject.FindGameObjectWithTag("Santa").GetComponent<SantaCommandReceiver>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if(collision.gameObject.CompareTag("Player") && active)
        {
            active = false;
            if (Toggle && !Switch)
            {
                Switch = true;
                if(oppositeDirection != null && oppositeDirection.Switch)
                {
                    oppositeDirection.Switch = false;
                    Command.StopHorizontal();
                }
            }
            else if(Toggle && Switch)
            {
                Switch = false;
                if (Action == "left" || Action == "right")
                {
                    Command.StopHorizontal();
                }
                else if(Action == "crouch")
                {
                    Command.UnCrouch();
                }
            }
            else if(Action == "jump")
            {
                Command.Jump();
                
            }
            else if (Action == "quit")
            {
                SwitchRenderer.sprite = SwitchOn;
                Application.Quit();
            }
            
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            active = true;
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (!DeathZone2D._isRestarting || !GoalZone2D._isTriggered)
        {
            if (Switch)
            {
                if (Action == "left")
                {
                    Command.MoveLeft();
                }
                else if (Action == "right")
                {
                    Command.MoveRight();
                }
                else if (Action == "crouch")
                {
                    Command.Crouch();
                }
                SwitchRenderer.sprite = SwitchOn;
            }
            else
            {
                SwitchRenderer.sprite = SwitchOff;
            }
            if (Action == "jump" && Command.jump)
            {
                SwitchRenderer.sprite = SwitchOn;
            }
            else if (Action == "jump" && !Command.jump)
            {
                SwitchRenderer.sprite = SwitchOff;
            }
        }
        else
        {
            Command.StopHorizontal();
        }
        
    }
}
