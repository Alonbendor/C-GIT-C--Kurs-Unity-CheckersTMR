using Checkers.Models;

namespace Checkers.Rules
{
    // The player who just moved gets one point for every captured piece.
    // It must run BEFORE SwitchTurnStep, because it reads whose turn it is.
    public class ScoreStep : IMoveStep
    {
        private readonly BoardModel _board;
        private readonly GameSession _session;

        public ScoreStep(BoardModel board, GameSession session)
        {
            _board = board;
            _session = session;
        }

        public void Execute(Move move)
        {
            _session.AddScore(_board.CurrentTurn, move.Captured.Count);
        }
    }
}
