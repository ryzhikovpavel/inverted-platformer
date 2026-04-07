using Game.Character;
using Game.Input;
using UnityEngine;

namespace Game.Systems
{
    public class PlayerJumpSystem
    {
        private readonly UserInputModel _input;

        public PlayerJumpSystem(UserInputModel input)
        {
            _input = input;
        }

        public void FixedUpdate(CharacterActor actor)
        {
            Rigidbody2D rb = actor.Rigidbody;
            Vector2 surfaceNormal = actor.RawSurfaceNormal;
            bool isGrounded = actor.IsGrounded;

            if (actor.Jumped && !isGrounded)
                actor.Jumped = false;

            if (_input.JumpPressed && isGrounded)
            {
                rb.AddForce(surfaceNormal * actor.JumpForce, ForceMode2D.Impulse);
                actor.Jumped = true;
            }
            else if (isGrounded && !actor.Jumped)
            {
                float currentVertical = Vector2.Dot(rb.velocity, surfaceNormal);
                if (currentVertical > 0f)
                {
                    Vector2 tangent = -Vector2.Perpendicular(surfaceNormal);
                    float tangentSpeed = Vector2.Dot(rb.velocity, tangent);
                    rb.velocity = tangent * tangentSpeed;
                }
            }
        }
    }
}
