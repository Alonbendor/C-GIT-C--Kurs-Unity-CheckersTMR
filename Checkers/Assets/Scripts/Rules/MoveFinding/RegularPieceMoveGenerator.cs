using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Moves of a man. For now only plain steps (captures come in stage 3b).
    public class RegularPieceMoveGenerator : MoveGeneratorBase
    {
        public RegularPieceMoveGenerator(BoardReader board) : base(board)
        {
        }

        public override List<Move> GetMoves(Position from)
        {
            var moves = new List<Move>();
            Piece piece = Board.GetPiece(from);

            foreach (Position direction in ForwardDirections[piece.Color])
            {
                Position to = from + direction;
                if (IsEmpty(to))
                {
                    moves.Add(new Move(from, new[] { to }, new Position[0]));
                }
            }

            return moves;
        }
    }
}
