using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Script
{
    internal class Ship : GameMode
    {
        public int GravityScale { get; set; }
        public float JumpForce { get; set; }
        public bool IsGrounded { get; set; }
        public bool GravityY { get; set; }
        public bool GravityB { get; set; }
        public bool IsJumpPlus { get; set; }
        public bool isSpaceHeld { get; set; }

        public Ship()
        {
            Reset();
        }

        public void Jump(Rigidbody2D rigibody)
        {
            rigibody.velocity = new Vector2(0, JumpForce);
        }
        public void JumpPlus(Rigidbody2D rigibody)
        {
            rigibody.velocity = new Vector2(0, JumpForce+10);
            IsJumpPlus = false;
        }

        public new void Reset()
        {
            IsJumpPlus = false;
            GravityB = false;
            GravityY = false;
            GravityScale = 0;
            JumpForce = 1f;
            GravityForce = 5f;
            isSpaceHeld = false;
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
            GravityForce = 5.5f;
            JumpForce = 1f;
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

        public void ShipMove()
        {
            if (JumpForce <= 12 && GravityScale == 0)
            {
                JumpForce += 0.5f;
            }
            else if(JumpForce >= -12 && GravityScale == 1)
            {
                JumpForce -= 0.5f;
            }
        }

        public void ShipStop()
        {
            JumpForce = 1f;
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
            if (rigibody.velocity.y <= (-MaxVelocityY() + 12f))
            {
                rigibody.velocity = new Vector2(MaxVelocityX(), (-MaxVelocityY() + 12f));
            }
            else if (rigibody.velocity.y >= MaxVelocityY() - 12f)
            {
                rigibody.velocity = new Vector2(MaxVelocityX(), MaxVelocityY() - 12f);
            }
        }


        private static Ship instance;
        public new static Ship Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Ship();
                }
                return instance;
            }
        }
    }
}
