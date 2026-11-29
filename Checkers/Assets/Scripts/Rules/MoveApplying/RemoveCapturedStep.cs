using Checkers.Models;

namespace Checkers.Rules
{
    // Removes every captured piece. It runs after the piece has moved,
    // because during the chain the captured pieces still blocked the way.
    public class RemoveCapturedStep : IMoveStep
    {
        private readonly BoardModel _board;

        public RemoveCapturedStep(BoardModel board)
        {
            _board = board;
        }

        public void Execute(Move move)
        {
            foreach (Position captured in move.Captured)
            {
                _board.SetPiece(captured, null);
            }
        }
    }
}
