using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Moves of a man: plain steps (forward only) and captures (all four directions, chains allowed).
    // Forced capture and "longest capture" are decided later, in MoveFinder.
    public class RegularPieceMoveGenerator : MoveGeneratorBase
    {
        public RegularPieceMoveGenerator(BoardReader board) : base(board)
        {
        }

        public override PieceType PieceType => PieceType.Man;

        public override List<Move> GetMoves(Position from)
        {
            var moves = new List<Move>();
            Piece piece = Board.GetPiece(from);

            AddSteps(piece, from, moves);
            SearchCaptures(piece, from, from, new List<Position>(), new List<Position>(), moves);

            return moves;
        }

        private void AddSteps(Piece piece, Position from, List<Move> moves)
        {
            foreach (Position direction in ForwardDirections[piece.Color])
            {
                Position to = from + direction;
                if (IsEmpty(to))
                {
                    moves.Add(new Move(from, new[] { to }, new Position[0]));
                }
            }
        }

        // Tries every jump from 'current'. Each jump goes one level deeper (recursion).
        // When no further jump is possible and we captured something, the chain is a finished move.
        private void SearchCaptures(Piece piece, Position start, Position current,
            List<Position> path, List<Position> captured, List<Move> results)
        {
            bool jumped = false;

            foreach (Position direction in AllDirections)
            {
                Position enemy = current + direction;
                Position landing = enemy + direction;

                if (!CanJump(piece, start, enemy, landing, captured))
                {
                    continue;
                }

                jumped = true;
                path.Add(landing);
                captured.Add(enemy);

                SearchCaptures(piece, start, landing, path, captured, results);

                path.RemoveAt(path.Count - 1);
                captured.RemoveAt(captured.Count - 1);
            }

            if (!jumped && captured.Count > 0)
            {
                results.Add(new Move(start, path.ToArray(), captured.ToArray()));
            }
        }

        private bool CanJump(Piece piece, Position start, Position enemy, Position landing, List<Position> captured)
        {
            if (!Board.IsInside(landing))
            {
                return false;
            }

            // A piece already captured in this turn stays on the board, but it cannot be jumped twice.
            if (captured.Contains(enemy))
            {
                return false;
            }

            Piece target = Board.GetPiece(enemy);
            if (target == null || target.Color == piece.Color)
            {
                return false;
            }

            // The moving piece is still on its start square in the model, so landing there is allowed.
            return landing == start || Board.GetPiece(landing) == null;
        }
    }
}
