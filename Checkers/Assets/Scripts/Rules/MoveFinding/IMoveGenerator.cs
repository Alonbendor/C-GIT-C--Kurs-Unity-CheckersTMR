using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Finds the moves of ONE piece. Each kind of piece has its own generator.
    public interface IMoveGenerator
    {
        List<Move> GetMoves(Position from);
    }
}
