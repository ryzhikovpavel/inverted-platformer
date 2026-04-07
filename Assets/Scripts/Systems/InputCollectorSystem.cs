using System.Collections.Generic;
using Game.Input;
using UnityEngine;

namespace Game.Systems
{
    public class UserInputSystem
    {
        private readonly IReadOnlyList<IInputProvider> _providers;
        private readonly UserInputModel _input;

        public UserInputSystem(UserInputModel input, IReadOnlyList<IInputProvider> providers)
        {
            _input = input;
            _providers = providers;
        }

        public void FixedUpdate()
        {
            float move = 0f;
            bool jump = false;

            for (int i = 0; i < _providers.Count; i++)
            {
                var provider = _providers[i];
                float providerMove = provider.MoveDirection;
                if (Mathf.Abs(providerMove) > Mathf.Abs(move))
                    move = providerMove;
                jump |= provider.JumpPressed;
            }

            _input.MoveDirection = move;
            _input.JumpPressed = jump;
        }
    }
}
