using System.Collections.Generic;
using System.Linq;
using Checkers.Models;

namespace Checkers.Rules
{
    // Finds ALL legal moves of the player whose turn it is.
    // Applies the two rules that need to see every piece at once: forced capture and longest capture.
    public class MoveFinder
    {
        private readonly BoardReader _board;
        private readonly Dictionary<PieceType, IMoveGenerator> _generators;

        public MoveFinder(BoardReader board, RegularPieceMoveGenerator manGenerator, KingMoveGenerator kingGenerator)
        {
            _board = board;
            _generators = new Dictionary<PieceType, IMoveGenerator>
            {
                { PieceType.Man, manGenerator },
                { PieceType.King, kingGenerator }
            };
        }

        public List<Move> FindMoves()
        {
            PlayerColor turn = _board.GetCurrentTurn();
            var allMoves = new List<Move>();

            foreach (var (position, piece) in _board.GetPieces())
            {
                if (piece.Color != turn)
                {
                    continue;
                }

                allMoves.AddRange(_generators[piece.Type].GetMoves(position));
            }

            return KeepMandatoryMoves(allMoves);
        }

        private static List<Move> KeepMandatoryMoves(List<Move> moves)
        {
            List<Move> captures = moves.FindAll(move => move.IsCapture);

            // Forced capture: if any capture exists, plain steps are not allowed.
            if (captures.Count == 0)
            {
                return moves;
            }

            // Longest capture: only the captures that take the most pieces.
            int most = captures.Max(move => move.Captured.Count);
            return captures.FindAll(move => move.Captured.Count == most);
        }
    }
}
