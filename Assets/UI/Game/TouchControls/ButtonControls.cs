using UnityEngine.UIElements;

namespace Game.UI
{
    public class ButtonControls : ITouchControlsUI, Input.IInputProvider
    {
        public ControlType ControlType => ControlType.Buttons;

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
                    _leftHeld = false;
                    _rightHeld = false;
                    _jumpFlag = false;
                    MoveDirection = 0f;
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

        private bool _leftHeld;
        private bool _rightHeld;

        private readonly VisualElement _root;

        public ButtonControls(VisualElement root)
        {
            _root = root.Q("button-controls-root") ?? root;

            var btnLeft = _root.Q("btn-left");
            var btnRight = _root.Q("btn-right");
            var btnJump = _root.Q("btn-jump");

            btnLeft?.RegisterCallback<PointerDownEvent>(OnLeftDown);
            btnLeft?.RegisterCallback<PointerUpEvent>(OnLeftUp);
            btnRight?.RegisterCallback<PointerDownEvent>(OnRightDown);
            btnRight?.RegisterCallback<PointerUpEvent>(OnRightUp);
            btnJump?.RegisterCallback<PointerDownEvent>(OnJumpDown);
            btnJump?.RegisterCallback<PointerUpEvent>(OnJumpUp);
        }

        public void ApplyLayout(ControlHand hand)
        {
            _root?.EnableInClassList("layout-left-hand", hand == ControlHand.Left);
        }

        private void OnLeftDown(PointerDownEvent evt) { _leftHeld = true; UpdateMoveDirection(); HandlePress(evt); }
        private void OnLeftUp(PointerUpEvent evt) { _leftHeld = false; UpdateMoveDirection(); HandleRelease(evt); }
        private void OnRightDown(PointerDownEvent evt) { _rightHeld = true; UpdateMoveDirection(); HandlePress(evt); }
        private void OnRightUp(PointerUpEvent evt) { _rightHeld = false; UpdateMoveDirection(); HandleRelease(evt); }
        private void OnJumpDown(PointerDownEvent evt) { _jumpFlag = true; HandlePress(evt); }
        private void OnJumpUp(PointerUpEvent evt) { HandleRelease(evt); }

        private void UpdateMoveDirection()
        {
            MoveDirection = (_leftHeld ? -1f : 0f) + (_rightHeld ? 1f : 0f);
        }

        private static void HandlePress(PointerDownEvent evt)
        {
            var el = (VisualElement)evt.currentTarget;
            el.AddToClassList("pressed");
            el.CapturePointer(evt.pointerId);
            evt.StopPropagation();
        }

        private static void HandleRelease(PointerUpEvent evt)
        {
            var el = (VisualElement)evt.currentTarget;
            el.RemoveFromClassList("pressed");
            el.ReleasePointer(evt.pointerId);
            evt.StopPropagation();
        }
    }
}
