using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Read-only view of the board for everyone who only needs to look (move generators, UI spawner, rules).
    public class BoardReader
    {
        private readonly BoardModel _board;

        public BoardReader(BoardModel board)
        {
            _board = board;
        }

        public PlayerColor GetCurrentTurn()
        {
            return _board.CurrentTurn;
        }

        public bool IsInside(Position position)
        {
            return _board.IsInside(position);
        }

        // The piece on the square, or null if the square is empty.
        public Piece GetPiece(Position position)
        {
            return _board.GetPiece(position);
        }

        // Every piece on the board together with the square it stands on.
        public List<(Position Position, Piece Piece)> GetPieces()
        {
            var pieces = new List<(Position Position, Piece Piece)>();

            for (int row = 0; row < BoardModel.Size; row++)
            {
                for (int col = 0; col < BoardModel.Size; col++)
                {
                    var position = new Position(row, col);
                    Piece piece = _board.GetPiece(position);
                    if (piece != null)
                    {
                        pieces.Add((position, piece));
                    }
                }
            }

            return pieces;
        }
    }
}
