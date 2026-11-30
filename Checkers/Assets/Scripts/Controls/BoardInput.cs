using System;
using Checkers.Models;
using Checkers.UI;
using UnityEngine;
using Zenject;

namespace Checkers.Controls
{
    // Turns "the player clicked at pixel (x, y)" into "the player clicked square (row, col)".
    // InputReader only knows the device, BoardView only knows the board; this class connects the two.
    public class BoardInput : IInitializable, IDisposable
    {
        public event Action<Position> SquareClicked;

        private readonly InputReader _input;
        private readonly BoardView _boardView;

        public BoardInput(InputReader input, BoardView boardView)
        {
            _input = input;
            _boardView = boardView;
        }

        public void Initialize()
        {
            _input.Clicked += OnClicked;
        }

        public void Dispose()
        {
            _input.Clicked -= OnClicked;
        }

        private void OnClicked(Vector2 screenPosition)
        {
            if (_boardView.TryGetSquare(screenPosition, out Position square))
            {
                SquareClicked?.Invoke(square);
            }
        }
    }
}
