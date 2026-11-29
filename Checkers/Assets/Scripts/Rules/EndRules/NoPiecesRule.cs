using Checkers.Models;

namespace Checkers.Rules
{
    // The player whose turn it is has no pieces left: they lose.
    public class NoPiecesRule : EndRuleBase
    {
        private readonly BoardReader _board;

        public NoPiecesRule(BoardReader board)
        {
            _board = board;
        }

        public override GameStatus Evaluate()
        {
            PlayerColor turn = _board.GetCurrentTurn();
            bool hasPieces = _board.GetPieces().Exists(pair => pair.Piece.Color == turn);

            return hasPieces ? GameStatus.Playing : StatusWhenLoses[turn];
        }
    }
}
