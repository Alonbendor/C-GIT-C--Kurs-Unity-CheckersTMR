using Checkers.Models;

namespace Checkers.Rules
{
    // One reason a game can end. Returns Playing if THIS rule does not end the game,
    // otherwise the result (WhiteWon, BlackWon or Draw).
    public interface IEndRule
    {
        GameStatus Evaluate();
    }
}
