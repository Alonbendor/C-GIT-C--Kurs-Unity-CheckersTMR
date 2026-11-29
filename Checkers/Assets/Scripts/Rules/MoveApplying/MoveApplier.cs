using System;
using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Applies one chosen move: runs the steps in order, then tells the listeners (the UI) what happened.
    public class MoveApplier
    {
        private readonly List<IMoveStep> _steps;

        public event Action<Move> MoveApplied;
        public event Action ScoreChanged;

        public MoveApplier(List<IMoveStep> steps)
        {
            _steps = steps;
        }

        public void Apply(Move move)
        {
            foreach (IMoveStep step in _steps)
            {
                step.Execute(move);
            }

            if (move.IsCapture)
            {
                ScoreChanged?.Invoke();
            }

            MoveApplied?.Invoke(move);
        }
    }
}
