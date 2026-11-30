using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // The code both generators (man and king) share: the board reader and the diagonal directions.
    public abstract class MoveGeneratorBase : IMoveGenerator
    {
        protected static readonly Position[] AllDirections =
        {
            new Position(-1, -1),
            new Position(-1, 1),
            new Position(1, -1),
            new Position(1, 1)
        };

        // White moves up the screen (row gets smaller), Black moves down (row gets bigger).
        protected static readonly Dictionary<PlayerColor, Position[]> ForwardDirections =
            new Dictionary<PlayerColor, Position[]>
            {
                { PlayerColor.White, new[] { new Position(-1, -1), new Position(-1, 1) } },
                { PlayerColor.Black, new[] { new Position(1, -1), new Position(1, 1) } }
            };

        protected readonly BoardReader Board;

        protected MoveGeneratorBase(BoardReader board)
        {
            Board = board;
        }

        public abstract PieceType PieceType { get; }

        public abstract List<Move> GetMoves(Position from);

        // True when the square is on the board and nobody stands on it.
        protected bool IsEmpty(Position position)
        {
            return Board.IsInside(position) && Board.GetPiece(position) == null;
        }
    }
}
