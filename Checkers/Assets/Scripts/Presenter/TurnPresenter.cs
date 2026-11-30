using System;
using Checkers.Controls;
using Checkers.Models;
using Checkers.Rules;
using Checkers.UI;
using UnityEngine;
using Zenject;

namespace Checkers.Presenter
{
    // The glue of a turn. It listens to the player (clicks), asks the MoveSelector what the click means,
    // tells the views what to show and the rules what to apply. The rules and the views never talk to each other.
    public class TurnPresenter : IInitializable, IDisposable
    {
        private readonly BoardInput _boardInput;
        private readonly HighlightView _highlight;
        private readonly MoveSelector _selector;
        private readonly MoveApplier _moveApplier;
        private readonly GameStateService _gameState;
        private readonly GameSession _session;

        private bool _gameOver;

        public TurnPresenter(
            BoardInput boardInput,
            HighlightView highlight,
            MoveSelector selector,
            MoveApplier moveApplier,
            GameStateService gameState,
            GameSession session)
        {
            _boardInput = boardInput;
            _highlight = highlight;
            _selector = selector;
            _moveApplier = moveApplier;
            _gameState = gameState;
            _session = session;
        }

        public void Initialize()
        {
            _boardInput.SquareClicked += OnSquareClicked;
            _moveApplier.MoveApplied += OnMoveApplied;
            StartTurn();
        }

        public void Dispose()
        {
            _boardInput.SquareClicked -= OnSquareClicked;
            _moveApplier.MoveApplied -= OnMoveApplied;
        }

        private void StartTurn()
        {
            _selector.StartTurn();
            Redraw();
        }

        private void OnSquareClicked(Position square)
        {
            if (_gameOver)
            {
                return;
            }

            Move picked = _selector.Click(square);
            if (picked != null)
            {
                _moveApplier.Apply(picked);
                return;
            }

            Redraw();
        }

        // Draw what the selector says: movable pieces, the selected piece, and its targets.
        private void Redraw()
        {
            _highlight.Clear();
            _highlight.Show(_selector.GetMovablePieces(), HighlightKind.Movable);

            if (_selector.Selected.HasValue)
            {
                _highlight.Show(new[] { _selector.Selected.Value }, HighlightKind.Selected);
                _highlight.Show(_selector.GetTargets(), HighlightKind.Target);
            }
        }

        // The rules already changed the board (and the piece views reacted on their own). Did the game end?
        private void OnMoveApplied(Move move)
        {
            GameStatus status = _gameState.Evaluate();
            if (status != GameStatus.Playing)
            {
                _gameOver = true;
                _session.SetResult(status);
                _highlight.Clear();
                Debug.Log($"Game over: {status}");
                return;
            }

            StartTurn();
        }
    }
}
