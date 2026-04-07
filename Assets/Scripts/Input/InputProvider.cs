using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Input
{
    public class InputProvider : IInputProvider, IDisposable
    {
        private readonly InputActionAsset _inputActions;
        private readonly InputAction _moveAction;
        private readonly InputAction _jumpAction;
        private bool _jumpPressed;

        public float MoveDirection => _moveAction.ReadValue<float>();

        public bool JumpPressed
        {
            get
            {
                if (_jumpPressed)
                {
                    _jumpPressed = false;
                    return true;
                }
                return false;
            }
        }

        public InputProvider()
        {
            _inputActions = ScriptableObject.CreateInstance<InputActionAsset>();

            var playerMap = _inputActions.AddActionMap("Player");

            _moveAction = playerMap.AddAction("Move", InputActionType.Value);
            _moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d");
            _moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/rightArrow");

            _jumpAction = playerMap.AddAction("Jump", InputActionType.Button);
            _jumpAction.AddBinding("<Keyboard>/space");

            _inputActions.Enable();
            _jumpAction.performed += OnJumpPerformed;
        }

        public void Dispose()
        {
            _jumpAction.performed -= OnJumpPerformed;
            _inputActions.Disable();
            UnityEngine.Object.Destroy(_inputActions);
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            _jumpPressed = true;
        }
    }
}
