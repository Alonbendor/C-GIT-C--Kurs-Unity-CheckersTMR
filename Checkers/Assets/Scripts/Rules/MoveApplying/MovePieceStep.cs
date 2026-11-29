using Checkers.Models;

namespace Checkers.Rules
{
    // Takes the piece off its start square and puts it on the last square of the path.
    public class MovePieceStep : IMoveStep
    {
        private readonly BoardModel _board;

        public MovePieceStep(BoardModel board)
        {
            _board = board;
        }

        public void Execute(Move move)
        {
            Piece piece = _board.GetPiece(move.From);

            // Empty the start square first: in a circling chain the end square IS the start square.
            _board.SetPiece(move.From, null);
            _board.SetPiece(move.To, piece);
        }
    }
}
