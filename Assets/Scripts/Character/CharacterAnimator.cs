using UnityEngine;

namespace Game.Character
{
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimator : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");

        [SerializeField] private CharacterActor actor;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform visualRoot;

        private void Awake()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (actor == null) actor = GetComponentInParent<CharacterActor>();
        }

        private void Update()
        {
            if (actor == null || animator == null) return;

            animator.SetFloat(SpeedHash, actor.Speed);
            animator.SetBool(IsGroundedHash, actor.IsGrounded);
            animator.SetFloat(VerticalVelocityHash, actor.VerticalVelocity);

            if (visualRoot != null)
            {
                var scale = visualRoot.localScale;
                scale.x = actor.FacingRight ? 1f : -1f;
                visualRoot.localScale = scale;
            }
        }
    }
}
