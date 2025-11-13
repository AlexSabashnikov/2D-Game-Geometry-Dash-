using UnityEngine;
using UnityEngine.XR;

public class Cube : GameMode
{
    public int GravityScale { get; private set; }
    public float JumpForce { get; private set; }
    public bool IsGrounded { get; set; }
    public bool GravityY { get; set; }
    public bool GravityB { get; set; }
    public bool IsJumpPlus { get; set; }
    public Cube()
    {
        Reset();
    }
    public new void Reset()
    {
        IsJumpPlus = false;
        GravityB = false;
        GravityY = false;
        Rotate = 2f;
        GravityScale = 0;
        JumpForce = 19.5f;
        GravityForce = 8.8f;
        IsGrounded = false;
    }
    public void Jump(Rigidbody2D rigibody)
    {
        rigibody.velocity = new Vector2(0, JumpForce);
        Fly();
    }
    public void Land()
    {
        IsGrounded = true; //  уб приземл€етс€
    }

    public void Fly()
    {
        IsGrounded = false; //  уб в воздухе
    }

    public void GravityChangeY()
    {
        GravityY = true;
        GravityForce = -GravityForce;
        JumpForce = -JumpForce;
        GravityScale = 1;
    }

    public void GravityChangeB()
    {
        GravityB = true;
        GravityForce = 8.8f;
        JumpForce = 19.5f;
        GravityScale = 0;
    }

    public void JumpPlus(Rigidbody2D rigibody)
    {
        rigibody.velocity = new Vector2(0, JumpForce);
        IsJumpPlus = false;
    }

    public void OfJumpPlus()
    {          
        IsJumpPlus = true;
        if(GravityScale == 0)
        {
            JumpForce = 19.5f;
        }
        else
        {
            JumpForce = 19.5f*(-1);
        }
    }

    public override void GravityChange(Rigidbody2D rigibody)
    {
        /* ѕровер€ем кака€ гравитаци€ у игрока после прохода через портал:
        если гравитаци€ Y - отрицательна€ (желтый портал),
        если гравитаци€ B - положительна€ (синий портал).*/
        if (GravityY)
        {
            rigibody.gravityScale = GravityForce;
            GravityY = false;
        }
        else if (GravityB)
        {
            rigibody.gravityScale = GravityForce;
            GravityB = false;
        }
    }

    private static Cube instance;
    public new static Cube Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new Cube();
            }
            return instance;
        }
    }
}
