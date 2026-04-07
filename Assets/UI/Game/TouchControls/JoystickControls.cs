using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    public class JoystickControls : ITouchControlsUI, Input.IInputProvider
    {
        private const float JoystickRadius = 100f;
        private const float DeadZone = 0.15f;

        public ControlType ControlType => ControlType.Joystick;

        private bool _isActive;
        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                if (_root == null) return;
                _root.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
                if (!value)
                {
                    _isDragging = false;
                    _activePointerId = -1;
                    _jumpFlag = false;
                    MoveDirection = 0f;
                    if (_joystickHandle != null)
                        _joystickHandle.style.translate = new Translate(0, 0);
                }
            }
        }

        public Input.IInputProvider InputProvider => this;
        public float MoveDirection { get; private set; }

        private bool _jumpFlag;
        public bool JumpPressed
        {
            get
            {
                if (_jumpFlag) { _jumpFlag = false; return true; }
                return false;
            }
        }

        private bool _isDragging;
        private int _activePointerId = -1;
        private Vector2 _joystickCenter;

        private readonly VisualElement _root;
        private readonly VisualElement _joystickZone;
        private readonly VisualElement _joystickHandle;
        private readonly VisualElement _btnJump;

        public JoystickControls(VisualElement root)
        {
            _root = root.Q("joystick-controls-root") ?? root;
            _joystickZone = _root.Q("joystick-zone");
            _joystickHandle = _root.Q("joystick-handle");
            _btnJump = _root.Q("btn-jump");

            _joystickZone?.RegisterCallback<PointerDownEvent>(OnJoystickDown);
            _joystickZone?.RegisterCallback<PointerMoveEvent>(OnJoystickMove);
            _joystickZone?.RegisterCallback<PointerUpEvent>(OnJoystickUp);
            _btnJump?.RegisterCallback<PointerDownEvent>(OnJumpDown);
            _btnJump?.RegisterCallback<PointerUpEvent>(OnJumpUp);
        }

        public void ApplyLayout(ControlHand hand)
        {
            _root?.EnableInClassList("layout-left-hand", hand == ControlHand.Left);
        }

        private void OnJoystickDown(PointerDownEvent evt)
        {
            _activePointerId = evt.pointerId;
            _isDragging = true;
            _joystickZone.CapturePointer(evt.pointerId);
            _joystickCenter = _joystickZone.worldBound.center;
            if (_joystickHandle != null) _joystickHandle.AddToClassList("active");
            ProcessJoystick(evt.position);
            evt.StopPropagation();
        }

        private void OnJoystickMove(PointerMoveEvent evt)
        {
            if (!_isDragging || evt.pointerId != _activePointerId) return;
            ProcessJoystick(evt.position);
            evt.StopPropagation();
        }

        private void OnJoystickUp(PointerUpEvent evt)
        {
            if (evt.pointerId != _activePointerId) return;
            _isDragging = false;
            _activePointerId = -1;
            _joystickZone.ReleasePointer(evt.pointerId);
            if (_joystickHandle != null)
            {
                _joystickHandle.style.translate = new Translate(0, 0);
                _joystickHandle.RemoveFromClassList("active");
            }
            MoveDirection = 0f;
            evt.StopPropagation();
        }

        private void ProcessJoystick(Vector3 pointerPosition)
        {
            Vector2 delta = (Vector2)pointerPosition - _joystickCenter;
            if (delta.magnitude > JoystickRadius)
                delta = delta.normalized * JoystickRadius;

            if (_joystickHandle != null)
                _joystickHandle.style.translate = new Translate(delta.x, delta.y);

            float normalizedX = delta.x / JoystickRadius;
            if (Mathf.Abs(normalizedX) < DeadZone)
                normalizedX = 0f;

            MoveDirection = Mathf.Clamp(normalizedX, -1f, 1f);
        }

        private void OnJumpDown(PointerDownEvent evt) { _jumpFlag = true; _btnJump.AddToClassList("pressed"); _btnJump.CapturePointer(evt.pointerId); evt.StopPropagation(); }
        private void OnJumpUp(PointerUpEvent evt) { _btnJump.RemoveFromClassList("pressed"); _btnJump.ReleasePointer(evt.pointerId); evt.StopPropagation(); }
    }
}
