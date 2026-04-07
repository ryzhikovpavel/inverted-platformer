using Game.Character;
using Game.Core;
using UnityEngine;

namespace Game.Systems
{
    public class GravitySystem
    {
        private readonly GravitySettings _settings;
        private readonly CompositeCollider2D _platformCollider;
        private readonly ContactPoint2D[] _contacts = new ContactPoint2D[8];

        public GravitySystem(GravitySettings settings, CompositeCollider2D platformCollider)
        {
            _settings = settings;
            _platformCollider = platformCollider;
        }

        public void Initialize(CharacterActor actor)
        {
            Rigidbody2D rb = actor.Rigidbody;
            rb.gravityScale = 0f;

            Vector2 pos = rb.transform.position;
            Vector2 closestPoint = _platformCollider.ClosestPoint(pos);
            actor.GravityDirection = (closestPoint - pos).normalized;
            actor.SurfaceNormal = -actor.GravityDirection;
            actor.RawGravityDirection = actor.GravityDirection;
            actor.RawSurfaceNormal = actor.SurfaceNormal;
        }

        public void FixedUpdate(CharacterActor actor)
        {
            Rigidbody2D rb = actor.Rigidbody;

            int contactCount = rb.GetContacts(_contacts);
            if (contactCount > 0)
            {
                Vector2 contactNormal = Vector2.zero;
                for (int i = 0; i < contactCount; i++)
                    contactNormal += _contacts[i].normal;
                contactNormal.Normalize();
                actor.RawSurfaceNormal = contactNormal;
                actor.RawGravityDirection = -contactNormal;
            }
            else
            {
                Vector2 toClosest = _platformCollider.ClosestPoint(rb.position) - rb.position;
                float dist = toClosest.magnitude;
                if (dist > 0.001f)
                {
                    actor.RawGravityDirection = toClosest / dist;
                    actor.RawSurfaceNormal = -actor.RawGravityDirection;
                }
            }

            Vector2 gravityVelocity = actor.GravityVelocity;
            Vector2 normalVelocity = actor.NormalVelocity;

            Vector2 gravityDir = Vector2.SmoothDamp(
                actor.GravityDirection, actor.RawGravityDirection,
                ref gravityVelocity, _settings.GravitySmoothing,
                Mathf.Infinity, Time.fixedDeltaTime
            ).normalized;

            Vector2 surfaceNormal = Vector2.SmoothDamp(
                actor.SurfaceNormal, actor.RawSurfaceNormal,
                ref normalVelocity, _settings.GravitySmoothing,
                Mathf.Infinity, Time.fixedDeltaTime
            ).normalized;

            actor.GravityVelocity = gravityVelocity;
            actor.NormalVelocity = normalVelocity;
            actor.GravityDirection = gravityDir;
            actor.SurfaceNormal = surfaceNormal;

            rb.AddForce(gravityDir * (_settings.GravityStrength * rb.mass), ForceMode2D.Force);

            float targetAngle = Mathf.Atan2(surfaceNormal.x, surfaceNormal.y) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0, 0, -targetAngle);
            rb.MoveRotation(
                Quaternion.RotateTowards(
                    rb.transform.rotation,
                    targetRotation,
                    _settings.RotationSpeed * Time.fixedDeltaTime
                )
            );
        }
    }
}
