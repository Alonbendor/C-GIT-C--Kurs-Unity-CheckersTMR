using System.Collections.Generic;
using Checkers.Models;
using Checkers.Rules;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;

namespace Checkers.UI
{
    // Creates the 24 piece views through a pool and puts them on their start squares.
    public class PieceSpawner : IInitializable
    {
        private readonly BoardReader _board;
        private readonly BoardView _boardView;
        private readonly PieceViewFactory _factory;
        private readonly ObjectPool<PieceView> _pool;
        private readonly Dictionary<Position, PieceView> _views = new Dictionary<Position, PieceView>();

        public PieceSpawner(BoardReader board, BoardView boardView, PieceViewFactory factory)
        {
            _board = board;
            _boardView = boardView;
            _factory = factory;
            _pool = new ObjectPool<PieceView>(CreateView, OnGet, OnRelease);
        }

        public void Initialize()
        {
            SpawnAll();
        }

        public void SpawnAll()
        {
            foreach (var (position, piece) in _board.GetPieces())
            {
                PieceView view = _pool.Get();
                view.Show(piece.Color, _boardView.ToWorld(position));
                view.SetKing(piece.IsKing);
                _views[position] = view;
            }
        }

        public void ReleaseAll()
        {
            foreach (PieceView view in _views.Values)
            {
                _pool.Release(view);
            }
            _views.Clear();
        }

        // Shows an applied move: the piece goes to its new square, captured pieces go back to the pool.
        public void MovePiece(Move move)
        {
            PieceView view = _views[move.From];
            _views.Remove(move.From);

            foreach (Position captured in move.Captured)
            {
                _pool.Release(_views[captured]);
                _views.Remove(captured);
            }

            view.MoveTo(_boardView.ToWorld(move.To));
            view.SetKing(_board.GetPiece(move.To).IsKing);
            _views[move.To] = view;
        }

        private PieceView CreateView()
        {
            PieceView view = _factory.Create();
            view.transform.SetParent(_boardView.transform);
            return view;
        }

        private void OnGet(PieceView view) => view.gameObject.SetActive(true);
        private void OnRelease(PieceView view) => view.gameObject.SetActive(false);
    }
}
