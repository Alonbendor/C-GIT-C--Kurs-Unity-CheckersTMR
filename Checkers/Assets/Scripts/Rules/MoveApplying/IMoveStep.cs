using Checkers.Models;

namespace Checkers.Rules
{
    // One small job that is part of applying a move (move the piece, remove captured pieces, ...).
    // MoveApplier runs the steps in order.
    public interface IMoveStep
    {
        void Execute(Move move);
    }
}
