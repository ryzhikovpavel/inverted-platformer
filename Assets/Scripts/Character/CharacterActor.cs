using UnityEngine;

namespace Game.Character
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class CharacterActor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 8f;

        [Header("Ground Check")]
        [SerializeField] private float groundCheckRadius = 0.3f;
        [SerializeField] private float groundCheckDistance = 0.35f;
        [SerializeField] private LayerMask groundLayer;

        [Header("Dependencies")]
        [SerializeField] private Rigidbody2D rb;

        private RigidbodyInterpolation2D _savedInterpolation;
        private bool _interpolationRestored;

        private void Awake()
        {
            _savedInterpolation = rb.interpolation;
            rb.interpolation = RigidbodyInterpolation2D.None;
            rb.position = transform.position;
            rb.rotation = transform.eulerAngles.z;
        }

        private void FixedUpdate()
        {
            if (!_interpolationRestored)
            {
                _interpolationRestored = true;
                rb.interpolation = _savedInterpolation;
            }
        }

        public Rigidbody2D Rigidbody => rb;
        public float MoveSpeed => moveSpeed;
        public float JumpForce => jumpForce;
        public float GroundCheckRadius => groundCheckRadius;
        public float GroundCheckDistance => groundCheckDistance;
        public LayerMask GroundLayer => groundLayer;
        public float Speed { get; set; }
        public bool IsGrounded { get; set; }
        public float VerticalVelocity { get; set; }
        public bool FacingRight { get; set; } = true;
        public Vector2 GravityDirection { get; set; }
        public Vector2 SurfaceNormal { get; set; }
        public Vector2 GravityVelocity { get; set; }
        public Vector2 NormalVelocity { get; set; }
        public Vector2 RawGravityDirection { get; set; }
        public Vector2 RawSurfaceNormal { get; set; }
        public bool InvertControls { get; set; }
        public bool Jumped { get; set; }

    }
}
