using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Script
{
    public class Ufo : GameMode
    {
        public int GravityScale { get; set; }
        public float JumpForce { get; set; }
        public bool IsGrounded { get; set; }
        public bool GravityY { get; set; }
        public bool GravityB { get; set; }
        public bool IsJumpPlus { get; set; }

        public Ufo()
        {
            Reset();
        }

        public void Jump(Rigidbody2D rigibody)
        {
            rigibody.velocity = new Vector2(0, JumpForce);
        }
        public void JumpPlus(Rigidbody2D rigibody)
        {
            rigibody.velocity = new Vector2(0, JumpForce+5);
            IsJumpPlus = false;
        }
        public new void Reset()
        {
            IsJumpPlus = false;
            GravityB = false;
            GravityY = false;
            GravityScale = 0;
            JumpForce = 11f;
            GravityForce = 5f;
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
            GravityForce = 4.5f;
            JumpForce = 19.5f;
            GravityScale = 0;
        }

        public void OfJumpPlus()
        {
            IsJumpPlus = true;
            if (GravityScale == 0)
            {
                JumpForce = 19.5f;
            }
            else
            {
                JumpForce = 19.5f * (-1);
            }
        }
        public override void GravityChange(Rigidbody2D rigibody)
        {
            /* Проверяем какая гравитация у игрока после прохода через портал:
        если гравитация Y - отрицательная (желтый портал),
        если гравитация B - положительная (синий портал).*/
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

        public override void MaximVelocity(Rigidbody2D rigibody)
        {
            if (rigibody.velocity.y <= (-MaxVelocityY() + 10f))
            {
                rigibody.velocity = new Vector2(MaxVelocityX(), (-MaxVelocityY() + 10f));
            }
            else if (rigibody.velocity.y >= MaxVelocityY() - 10f)
            {
                rigibody.velocity = new Vector2(MaxVelocityX(), MaxVelocityY() - 10f);
            }
        }

        private static Ufo instance;
        public new static Ufo Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Ufo();
                }
                return instance;
            }
        }
    }
}
