using System.Collections.Generic;
using System.Linq;
using Checkers.Models;

namespace Checkers.Rules
{
    // The click logic of a turn, with no views and no Unity: which piece is selected,
    // which move the player means, and the choice between chains that end on the same square.
    // The presenter feeds it clicks and draws what it says.
    public class MoveSelector
    {
        private readonly MoveFinder _moveFinder;

        private List<Move> _legalMoves = new List<Move>();

        // While the player picks a path: the moves that are still possible, and how many hops were chosen.
        private List<Move> _pendingMoves;
        private int _hop;

        public Position? Selected { get; private set; }

        public MoveSelector(MoveFinder moveFinder)
        {
            _moveFinder = moveFinder;
        }

        // Start of a turn: ask the rules for the legal moves and forget the old selection.
        public void StartTurn()
        {
            _legalMoves = _moveFinder.FindMoves();
            Selected = null;
            _pendingMoves = null;
        }

        // The pieces that are allowed to move (with forced capture, only those that must capture).
        public IEnumerable<Position> GetMovablePieces()
        {
            return _legalMoves.Select(move => move.From).Distinct();
        }

        // The squares to light up as targets: the next hops while choosing a path, otherwise where the selected piece can go.
        public IEnumerable<Position> GetTargets()
        {
            if (_pendingMoves != null)
            {
                return _pendingMoves.Where(move => move.Path.Count > _hop).Select(move => move.Path[_hop]).Distinct();
            }

            if (Selected.HasValue)
            {
                Position from = Selected.Value;
                return _legalMoves.Where(move => move.From == from).Select(move => move.To);
            }

            return Enumerable.Empty<Position>();
        }

        // The player clicked a square. Returns the move to play, or null if nothing is decided yet.
        public Move Click(Position square)
        {
            Move picked = null;

            if (Selected.HasValue
                && ((_pendingMoves != null && TryChooseHop(square, out picked))
                    || TryPickMoveEndingOn(square, out picked)))
            {
                return picked;
            }

            SelectOrClear(square);
            return null;
        }

        // While choosing a path: this click picks a hop. False = it was not one of the hops.
        private bool TryChooseHop(Position square, out Move picked)
        {
            picked = null;
            List<Move> matching = _pendingMoves.Where(move => move.Path.Count > _hop && move.Path[_hop] == square).ToList();

            if (matching.Count == 0)
            {
                return false;
            }

            if (matching.Count == 1)
            {
                picked = matching[0];
                return true;
            }

            _pendingMoves = matching;
            _hop++;
            return true;
        }

        // One move ends here: pick it. Several (different chains): start choosing the path. None: False.
        private bool TryPickMoveEndingOn(Position square, out Move picked)
        {
            picked = null;
            Position from = Selected.Value;
            List<Move> ending = _legalMoves.Where(move => move.From == from && move.To == square).ToList();

            if (ending.Count == 0)
            {
                return false;
            }

            if (ending.Count == 1)
            {
                picked = ending[0];
                return true;
            }

            _pendingMoves = ending;
            _hop = 0;
            return true;
        }

        // A click on a piece that can move selects it; a click anywhere else clears the selection.
        private void SelectOrClear(Position square)
        {
            _pendingMoves = null;
            Selected = _legalMoves.Any(move => move.From == square) ? square : (Position?)null;
        }
    }
}
