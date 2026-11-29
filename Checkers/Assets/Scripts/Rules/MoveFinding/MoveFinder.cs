using System;
using System.Collections.Generic;
using System.Linq;
using Checkers.Models;

namespace Checkers.Rules
{
    // Finds ALL legal moves of the player whose turn it is:
    // asks the right generator for every piece, then narrows the list with the move rules.
    public class MoveFinder
    {
        private readonly BoardReader _board;
        private readonly Dictionary<PieceType, IMoveGenerator> _generators;
        private readonly List<Func<List<Move>, List<Move>>> _moveRules;

        public MoveFinder(BoardReader board, RegularPieceMoveGenerator manGenerator, KingMoveGenerator kingGenerator)
        {
            _board = board;
            _generators = new Dictionary<PieceType, IMoveGenerator>
            {
                { PieceType.Man, manGenerator },
                { PieceType.King, kingGenerator }
            };

            // The rules run in this order. A new rule = one new method and one new line here.
            _moveRules = new List<Func<List<Move>, List<Move>>>
            {
                KeepOnlyCapturesIfAnyExist,
                KeepOnlyLongestCaptures
            };
        }

        public List<Move> FindMoves()
        {
            PlayerColor turn = _board.GetCurrentTurn();
            var moves = new List<Move>();

            foreach (var (position, piece) in _board.GetPieces())
            {
                if (piece.Color != turn)
                {
                    continue;
                }

                moves.AddRange(_generators[piece.Type].GetMoves(position));
            }

            foreach (var rule in _moveRules)
            {
                moves = rule(moves);
            }

            return moves;
        }

        // Forced capture: if any capture exists, plain steps are not allowed.
        private static List<Move> KeepOnlyCapturesIfAnyExist(List<Move> moves)
        {
            List<Move> captures = moves.FindAll(move => move.IsCapture);
            return captures.Count > 0 ? captures : moves;
        }

        // Longest capture: of all the captures, only those that take the most pieces.
        private static List<Move> KeepOnlyLongestCaptures(List<Move> moves)
        {
            List<Move> captures = moves.FindAll(move => move.IsCapture);
            if (captures.Count == 0)
            {
                return moves;
            }

            int most = captures.Max(move => move.Captured.Count);
            return moves.FindAll(move => !move.IsCapture || move.Captured.Count == most);
        }
    }
}