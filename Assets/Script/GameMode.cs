using System.Collections;
using System.Collections.Generic;
using Assets.Script;
using System.Numerics;
using UnityEngine;

public class GameMode
{
    private System.Numerics.Vector2 MaxVelocity;
    public bool GameModeChanged { get; set; }
    public float DeadPositionY { get; set; }
    public string Game_Mode { get; set; }
    public bool IsDead { get; private set; }
    public bool IsPause { get; private set; }
    public float GravityForce { get; set; }
    public float PlayerDistance { get; private set; }
    public float PlayerDistanceColorOne { get; private set; }
    public bool IsCameraPos { get; set; }
    public bool IsDistanceComplete { get; set; }
    public float PositionOfCamera { get; private set; }
    public float PositionOfCameraY { get; private set; }
    public float WallSpeed { get; private set; }
    public float Speed { get; set; }
    public bool IsFinish { get; private set; }
    public float Rotate { get; set; }
    public int CountOfGameMode { get; private set; }

    public GameMode()
    {
        Reset();
    }

    public void Reset()
    {
        MaxVelocity = new System.Numerics.Vector2(0, 21f);
        Speed = 3.7f;
        GameModeChanged = false;
        Game_Mode = "cube";
        IsDead = false;
        IsPause = false;
        IsFinish = false;
        GravityForce = 8f;
        DeadPositionY = 50f;
        PlayerDistance = 30.59f;
        PlayerDistanceColorOne = 18f;
        PositionOfCamera = 4f;
        PositionOfCameraY = 2.5f;
        WallSpeed = 3.1f;
        CountOfGameMode = 5;
    }
    public void Dead()
    {
        IsDead = true;
    }
    public void Finish()
    {
        IsFinish = true;
    }

    public void Pause()
    {
        IsPause = true;
    }

    public void Dist()
    {
        IsDistanceComplete = true;
    }

    public virtual void GravityChange(Rigidbody2D rigibody) { }
    public void GameModeChangeBall()
    {
        Game_Mode = "ball";
        GameModeChanged = true;
    }

    public void GameModeChangeCube()
    {
        Game_Mode = "cube";
        GameModeChanged = true;
    }
    public void GameModeChangeUfo()
    {
        Game_Mode = "ufo";
        GameModeChanged = true;
    }
    public void GameModeChangeShip()
    {
        Game_Mode = "ship";
        GameModeChanged = true;
    }

    public SpriteRenderer[] GetArrayOfSprites(SpriteRenderer[] Sprites)
    {
        SpriteRenderer[] GameSprites = new SpriteRenderer[CountOfGameMode];
        foreach (SpriteRenderer spirte in Sprites)
        {
            if (spirte.name == "Unicon")
            {
                SpriteRenderer UniconSprite = null;
                UniconSprite = spirte;
                GameSprites[0] = UniconSprite;
            }
            else if (spirte.name == "Cube")
            {
                SpriteRenderer IconSprite = null;
                IconSprite = spirte;
                GameSprites[1] = IconSprite;
            }
            else if (spirte.name == "Ball")
            {
                SpriteRenderer BallSprite = null;
                BallSprite = spirte;
                GameSprites[2] = BallSprite;
            }
            else if (spirte.name == "Ufo")
            {
                SpriteRenderer UfoSprite = null;
                UfoSprite = spirte;
                GameSprites[3] = UfoSprite;
            }
            else if (spirte.name == "Ship")
            {
                SpriteRenderer ShipSprite = null;
                ShipSprite = spirte;
                GameSprites[4] = ShipSprite;
            }
        }
        return GameSprites;
    }

    public float MaxVelocityX()
    {
        return MaxVelocity.X;
    }
    public float MaxVelocityY()
    {
        return MaxVelocity.Y;
    }
    public virtual void MaximVelocity(Rigidbody2D rigibody)
    {
        if (rigibody.velocity.y <= (-MaxVelocityY()))
        {
            rigibody.velocity = new UnityEngine.Vector2(MaxVelocityX(), (-MaxVelocityY()));
        }
        else if (rigibody.velocity.y >= MaxVelocityY())
        {
            rigibody.velocity = new UnityEngine.Vector2(MaxVelocityX(), MaxVelocityY());
        }
    }
    private static GameMode instance;
    public static GameMode Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameMode();
            }
            return instance;
        }
    }
}