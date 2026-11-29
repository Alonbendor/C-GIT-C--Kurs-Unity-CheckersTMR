using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // What the shared end rules have in common: the result when a given color loses.
    public abstract class EndRuleBase : IEndRule
    {
        protected static readonly Dictionary<PlayerColor, GameStatus> StatusWhenLoses =
            new Dictionary<PlayerColor, GameStatus>
            {
                { PlayerColor.White, GameStatus.BlackWon },
                { PlayerColor.Black, GameStatus.WhiteWon }
            };

        public abstract GameStatus Evaluate();
    }
}
