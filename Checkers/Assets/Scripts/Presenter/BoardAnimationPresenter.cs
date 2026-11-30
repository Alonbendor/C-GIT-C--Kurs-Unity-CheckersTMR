using System.Collections.Generic;
using Checkers.Animation;
using Checkers.Models;
using Checkers.Rules;
using Checkers.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Checkers.Presenter
{
    // Glue between a move (squares) and the piece views (world points): it finds the view,
    // lets the animator play it, then tidies up. TurnPresenter only awaits it.
    public class BoardAnimationPresenter
    {
        private readonly PieceSpawner _pieces;
        private readonly BoardView _boardView;
        private readonly BoardReader _board;
        private readonly MoveAnimator _animator;

        public BoardAnimationPresenter(PieceSpawner pieces, BoardView boardView, BoardReader board, MoveAnimator animator)
        {
            _pieces = pieces;
            _boardView = boardView;
            _board = board;
            _animator = animator;
        }

        // Call this AFTER the rules applied the move. The task finishes when the piece landed and the board looks right.
        public async UniTask PlayMove(Move move)
        {
            PieceView piece = _pieces.Take(move.From);

            var points = new List<Vector3>();
            foreach (Position square in move.Path)
            {
                points.Add(_boardView.ToWorld(square));
            }

            await _animator.Play(piece, points, move.IsCapture);

            foreach (Position captured in move.Captured)
            {
                _pieces.Release(captured);
            }

            piece.SetKing(_board.GetPiece(move.To).IsKing);
            _pieces.Put(move.To, piece);
        }
    }
}
