using Framework.Messaging;
using UnityEngine;

namespace Game.Diamond
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class DiamondActor : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private CircleCollider2D triggerCollider;

        private static readonly int HitTrigger = Animator.StringToHash("Hit");

        private IPublisher<DiamondCollected> _publisher;

        public int SpawnPointIndex { get; private set; }
        public bool IsActive { get; private set; }

        public void Init(IPublisher<DiamondCollected> publisher)
        {
            _publisher = publisher;
        }

        public void Activate(Vector2 position, Quaternion rotation, int spawnPointIndex)
        {
            SpawnPointIndex = spawnPointIndex;
            IsActive = true;
            triggerCollider.enabled = true;
            transform.SetPositionAndRotation(position, rotation);
            gameObject.SetActive(true);
            animator.Play("Idle", 0, 0f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsActive) return;
            if (other.gameObject.layer != 9) return;

            IsActive = false;
            triggerCollider.enabled = false;
            animator.SetTrigger(HitTrigger);
        }

        public void OnHitAnimationComplete()
        {
            gameObject.SetActive(false);
            _publisher.Publish(new DiamondCollected { SpawnPointIndex = SpawnPointIndex });
        }
    }
}
