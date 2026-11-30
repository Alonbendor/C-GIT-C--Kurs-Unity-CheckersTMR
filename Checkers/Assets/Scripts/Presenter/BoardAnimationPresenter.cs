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
    // lets the animator play it, sends the captured pieces to the pile, tidies up, then turns the camera. TurnPresenter only awaits it.
    public class BoardAnimationPresenter
    {
        private readonly PieceSpawner _pieces;
        private readonly BoardView _boardView;
        private readonly BoardReader _board;
        private readonly MoveAnimator _animator;
        private readonly CapturedPileView _pile;
        private readonly CameraView _camera;

        public BoardAnimationPresenter(PieceSpawner pieces, BoardView boardView, BoardReader board, MoveAnimator animator, CapturedPileView pile, CameraView camera)
        {
            _pieces = pieces;
            _boardView = boardView;
            _board = board;
            _animator = animator;
            _pile = pile;
            _camera = camera;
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

            await FlyCapturedToPile(move);

            piece.SetKing(_board.GetPiece(move.To).IsKing);
            _pieces.Put(move.To, piece);

            await TurnCameraToCurrentPlayer();
        }

        // The rules already switched the turn. If the camera faces the other player, turn it around.
        private async UniTask TurnCameraToCurrentPlayer()
        {
            PlayerColor current = _board.GetCurrentTurn();
            if (_camera.Facing == current)
            {
                return;
            }

            await _animator.TurnAround(_camera.transform, _boardView.Center);
            _camera.Facing = current;
        }

        // The captured pieces fly (all together) to the pile of the player who captured them.
        private async UniTask FlyCapturedToPile(Move move)
        {
            PlayerColor captor = _board.GetPiece(move.To).Color;

            var flights = new List<UniTask>();
            foreach (Position captured in move.Captured)
            {
                PieceView view = _pieces.Take(captured);
                flights.Add(_animator.FlyToPile(view, _pile.NextSlot(captor)));
            }

            await UniTask.WhenAll(flights);
        }
    }
}
