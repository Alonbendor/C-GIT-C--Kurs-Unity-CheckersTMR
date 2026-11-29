using Checkers.Models;

namespace Checkers.Rules
{
    // A player pressed Resign: they lose.
    public class ResignRule : EndRuleBase
    {
        private readonly GameSession _session;

        public ResignRule(GameSession session)
        {
            _session = session;
        }

        public override GameStatus Evaluate()
        {
            foreach (var pair in StatusWhenLoses)
            {
                if (_session.HasResigned(pair.Key))
                {
                    return pair.Value;
                }
            }

            return GameStatus.Playing;
        }
    }
}
