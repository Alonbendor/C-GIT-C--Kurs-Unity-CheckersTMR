using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Asks every end rule, in order, whether the game is over.
    public class GameStateService
    {
        private readonly List<IEndRule> _rules;

        public GameStateService(List<IEndRule> rules)
        {
            _rules = rules;
        }

        public GameStatus Evaluate()
        {
            foreach (IEndRule rule in _rules)
            {
                GameStatus status = rule.Evaluate();
                if (status != GameStatus.Playing)
                {
                    return status;
                }
            }

            return GameStatus.Playing;
        }
    }
}
