using Game.Character;
using UnityEngine;

namespace Game.Systems
{
    public class GroundCheckSystem
    {
        public void FixedUpdate(CharacterActor actor)
        {
            Vector2 gravityDir = actor.RawGravityDirection;
            RaycastHit2D hit = Physics2D.CircleCast(
                actor.Rigidbody.position,
                actor.GroundCheckRadius,
                gravityDir,
                actor.GroundCheckDistance,
                actor.GroundLayer
            );
            actor.IsGrounded = hit.collider != null;
        }
    }
}
