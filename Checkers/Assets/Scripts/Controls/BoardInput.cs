using System;
using Checkers.Flow;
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
        private readonly GamePause _pause;

        public BoardInput(InputReader input, BoardView boardView, GamePause pause)
        {
            _input = input;
            _boardView = boardView;
            _pause = pause;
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
            if (_pause.IsPaused)
            {
                return;   // the pause menu is open: clicks belong to the menu
            }

            if (_boardView.TryGetSquare(screenPosition, out Position square))
            {
                SquareClicked?.Invoke(square);
            }
        }
    }
}
