using System.Collections;
using System.Collections.Generic;
using Assets.Script;
using UnityEngine;

public class Ball : GameMode
{
    public int GravityScale { get; set; }
    public float JumpForce { get; set; }
    public bool IsGrounded { get; set; }
    public bool GravityY { get; set; }
    public bool GravityB { get; set; }
    public bool IsSpaceHeld { get; set; }
    public bool IsJumpPlus { get; set; }
    public Ball()
    {
        Reset();
    }
    public new void Reset()
    {
        Rotate = 2.8f;
        Game_Mode = "ball";
        GravityB = false;
        GravityY = false;
        IsSpaceHeld = false;
        GravityScale = 0;
        GravityForce = 8f;
        IsGrounded = false;
        IsJumpPlus = false;
        JumpForce = 19.5f;
    }
    public void Jump(Rigidbody2D rigibody)
    {
        // Проверяем какая гравитация у шара: если 0 - положительная, 1 - отрицательная
        if (GravityScale == 0)
        {
            // Шар летит вверх
            BallJumpY();
            rigibody.gravityScale = GravityForce;
        }
        else if (GravityScale == 1)
        {
            // Шар падает
            BallJumpB();
            rigibody.gravityScale = GravityForce;
        }
    }
    public void Land()
    {
        IsGrounded = true; // Шар приземляется
    }

    public void GravityChangeBallY()
    {
        GravityY = true;
        GravityForce = 8f*(-1);
        GravityScale = 1;
    }

    public void GravityChangeBallB()
    {
        GravityB = true;
        GravityForce = 8f;
        GravityScale = 0;
    }

    public void BallJumpY()
    {
        GravityForce = -8f;
        IsGrounded = false;
        GravityY = false;
        GravityScale = 1;
    }

    public void BallJumpB()
    {
        GravityForce = 8f;
        IsGrounded = false;
        GravityB = false;
        GravityScale = 0;
    }

    private static Ball instance;
    public new static Ball Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new Ball();
            }
            return instance;
        }
    }
}
