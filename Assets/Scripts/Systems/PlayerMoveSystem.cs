using Game.Character;
using Game.Input;
using UnityEngine;

namespace Game.Systems
{
    public class PlayerMoveSystem
    {
        private readonly UserInputModel _input;

        public PlayerMoveSystem(UserInputModel input)
        {
            _input = input;
        }

        public void FixedUpdate(CharacterActor actor)
        {
            float moveInput = _input.MoveDirection;
            Vector2 surfaceNormal = actor.RawSurfaceNormal;
            Vector2 tangent = -Vector2.Perpendicular(surfaceNormal);

            if (Mathf.Abs(moveInput) < 0.01f)
                actor.InvertControls = surfaceNormal.y < -0.01f;

            if (actor.InvertControls)
                tangent = -tangent;

            Rigidbody2D rb = actor.Rigidbody;

            if (actor.IsGrounded)
            {
                float currentVertical = Vector2.Dot(rb.velocity, surfaceNormal);
                Vector2 targetVelocity = tangent * (moveInput * actor.MoveSpeed);
                rb.velocity = targetVelocity + surfaceNormal * currentVertical;
            }

            actor.Speed = Mathf.Abs(Vector2.Dot(rb.velocity, tangent));
            actor.VerticalVelocity = Vector2.Dot(rb.velocity, surfaceNormal);

            float facingInput = actor.InvertControls ? -moveInput : moveInput;
            if (facingInput > 0.01f) actor.FacingRight = true;
            else if (facingInput < -0.01f) actor.FacingRight = false;
        }
    }
}
