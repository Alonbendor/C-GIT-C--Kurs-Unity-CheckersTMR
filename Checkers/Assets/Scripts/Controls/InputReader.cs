using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Checkers.Controls
{
    // The only class that talks to the Input System. Everyone else listens to its two events.
    // It knows nothing about squares or pieces: it just says "the player clicked HERE (screen position)".
    public class InputReader : IInitializable, IDisposable
    {
        public event Action<Vector2> Clicked;
        public event Action PausePressed;

        private readonly CheckersInput _input = new CheckersInput();

        public void Initialize()
        {
            _input.Game.Click.performed += OnClick;
            _input.Game.Pause.performed += OnPause;
            _input.Game.Enable();
        }

        public void Dispose()
        {
            _input.Game.Click.performed -= OnClick;
            _input.Game.Pause.performed -= OnPause;
            _input.Game.Disable();
            _input.Dispose();
        }

        private void OnClick(InputAction.CallbackContext context)
        {
            Clicked?.Invoke(_input.Game.Point.ReadValue<Vector2>());
        }

        private void OnPause(InputAction.CallbackContext context)
        {
            PausePressed?.Invoke();
        }
    }
}
