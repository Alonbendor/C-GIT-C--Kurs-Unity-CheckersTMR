using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Finds the moves of ONE piece. Each kind of piece has its own generator.
    public interface IMoveGenerator
    {
        // Which kind of piece this generator handles. MoveFinder uses it to pick the right generator.
        PieceType PieceType { get; }

        List<Move> GetMoves(Position from);
    }
}
