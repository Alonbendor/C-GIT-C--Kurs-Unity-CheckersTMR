using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Gives the turn to the other player.
    public class SwitchTurnStep : IMoveStep
    {
        private static readonly Dictionary<PlayerColor, PlayerColor> Opponent = new Dictionary<PlayerColor, PlayerColor>
        {
            { PlayerColor.White, PlayerColor.Black },
            { PlayerColor.Black, PlayerColor.White }
        };

        private readonly BoardModel _board;

        public SwitchTurnStep(BoardModel board)
        {
            _board = board;
        }

        public void Execute(Move move)
        {
            _board.CurrentTurn = Opponent[_board.CurrentTurn];
        }
    }
}
