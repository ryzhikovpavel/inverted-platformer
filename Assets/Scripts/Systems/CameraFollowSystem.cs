using UnityEngine;

namespace Game.Systems
{
    public class CameraFollowSystem
    {
        private const float SmoothSpeed = 5f;
        private const float ZOffset = -10f;

        private readonly Transform _camera;
        private readonly Transform _target;

        public CameraFollowSystem(Transform camera, Transform target)
        {
            _camera = camera;
            _target = target;
        }

        public void LateUpdate()
        {
            if (_target == null) return;

            Vector3 desired = new Vector3(_target.position.x, _target.position.y, ZOffset);
            _camera.position = Vector3.Lerp(_camera.position, desired, SmoothSpeed * Time.deltaTime);
        }
    }
}
