using System;
using System.Collections.Generic;
using System.Linq;
using Checkers.Controls;
using Checkers.Models;
using Checkers.Rules;
using Checkers.UI;
using UnityEngine;
using Zenject;

namespace Checkers.Presenter
{
    // The glue of a turn. It listens to the player (clicks), asks the rules what is legal,
    // tells the views what to show. The rules and the views never talk to each other.
    public class TurnPresenter : IInitializable, IDisposable
    {
        private readonly InputReader _input;
        private readonly BoardView _boardView;
        private readonly HighlightView _highlight;
        private readonly PieceSpawner _pieces;
        private readonly MoveFinder _moveFinder;
        private readonly MoveApplier _moveApplier;
        private readonly GameStateService _gameState;
        private readonly GameSession _session;

        private List<Move> _legalMoves = new List<Move>();
        private Position? _selected;
        private bool _gameOver;

        public TurnPresenter(
            InputReader input,
            BoardView boardView,
            HighlightView highlight,
            PieceSpawner pieces,
            MoveFinder moveFinder,
            MoveApplier moveApplier,
            GameStateService gameState,
            GameSession session)
        {
            _input = input;
            _boardView = boardView;
            _highlight = highlight;
            _pieces = pieces;
            _moveFinder = moveFinder;
            _moveApplier = moveApplier;
            _gameState = gameState;
            _session = session;
        }

        public void Initialize()
        {
            _input.Clicked += OnClicked;
            _moveApplier.MoveApplied += OnMoveApplied;
            StartTurn();
        }

        public void Dispose()
        {
            _input.Clicked -= OnClicked;
            _moveApplier.MoveApplied -= OnMoveApplied;
        }

        // Start of a turn: ask the rules for the legal moves and light up the pieces that can move.
        private void StartTurn()
        {
            _selected = null;
            _legalMoves = _moveFinder.FindMoves();
            ShowMovablePieces();
        }

        private void OnClicked(Vector2 screenPosition)
        {
            Debug.Log($"[DEBUG] click at screen {screenPosition}");
            if (_gameOver || !_boardView.TryGetSquare(screenPosition, out Position square))
            {
                Debug.Log("[DEBUG] click missed the board (or game over)");
                return;
            }
            Debug.Log($"[DEBUG] square {square}, selected {_selected}, legal moves from here: {_legalMoves.Count(m => m.From == square)}");

            // A piece is selected and the click is on one of its targets: play that move.
            if (_selected.HasValue)
            {
                Position from = _selected.Value;
                Move chosen = _legalMoves.FirstOrDefault(move => move.From == from && move.To == square);
                if (chosen != null)
                {
                    _moveApplier.Apply(chosen);
                    return;
                }
            }

            // Otherwise: a click on a piece that can move selects it, anything else clears the selection.
            if (_legalMoves.Any(move => move.From == square))
            {
                Select(square);
            }
            else
            {
                _selected = null;
                ShowMovablePieces();
            }
        }

        private void Select(Position square)
        {
            _selected = square;
            ShowMovablePieces();
            _highlight.Show(new[] { square }, HighlightKind.Selected);
            _highlight.Show(
                _legalMoves.Where(move => move.From == square).Select(move => move.To),
                HighlightKind.Target);
        }

        private void ShowMovablePieces()
        {
            _highlight.Clear();
            _highlight.Show(_legalMoves.Select(move => move.From).Distinct(), HighlightKind.Movable);
        }

        // The rules already changed the board. Now show it, then check whether the game ended.
        private void OnMoveApplied(Move move)
        {
            _pieces.MovePiece(move);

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
