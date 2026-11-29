using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Crowns a man, but only if the move ENDS on the last row.
    // A man that only passes through the last row in the middle of a chain stays a man.
    public class PromotionStep : IMoveStep
    {
        // The row each color is trying to reach.
        private static readonly Dictionary<PlayerColor, int> LastRow = new Dictionary<PlayerColor, int>
        {
            { PlayerColor.White, 0 },
            { PlayerColor.Black, BoardModel.Size - 1 }
        };

        private readonly BoardModel _board;

        public PromotionStep(BoardModel board)
        {
            _board = board;
        }

        public void Execute(Move move)
        {
            Piece piece = _board.GetPiece(move.To);

            if (!piece.IsKing && move.To.Row == LastRow[piece.Color])
            {
                piece.Promote();
            }
        }
    }
}
