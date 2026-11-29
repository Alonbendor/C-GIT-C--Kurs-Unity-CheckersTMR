using Checkers.Models;

namespace Checkers.Rules
{
    // The player whose turn it is has pieces but no legal move (all blocked): they lose.
    public class NoMovesRule : EndRuleBase
    {
        private readonly BoardReader _board;
        private readonly MoveFinder _moveFinder;

        public NoMovesRule(BoardReader board, MoveFinder moveFinder)
        {
            _board = board;
            _moveFinder = moveFinder;
        }

        public override GameStatus Evaluate()
        {
            bool hasMoves = _moveFinder.FindMoves().Count > 0;

            return hasMoves ? GameStatus.Playing : StatusWhenLoses[_board.GetCurrentTurn()];
        }
    }
}
