using System.Collections.Generic;
using Checkers.Models;

namespace Checkers.Rules
{
    // Moves of a flying king: slides any distance along a diagonal and, when capturing,
    // jumps one enemy and may land on ANY free square behind it. Chains are allowed.
    public class KingMoveGenerator : MoveGeneratorBase
    {
        public KingMoveGenerator(BoardReader board) : base(board)
        {
        }

        public override PieceType PieceType => PieceType.King;

        public override List<Move> GetMoves(Position from)
        {
            var moves = new List<Move>();
            Piece piece = Board.GetPiece(from);

            AddSlides(from, moves);
            SearchCaptures(piece, from, from, new List<Position>(), new List<Position>(), moves);

            return moves;
        }

        // One move for every free square along each of the 4 diagonals, until something blocks the way.
        private void AddSlides(Position from, List<Move> moves)
        {
            foreach (Position direction in AllDirections)
            {
                Position to = from + direction;
                while (IsEmpty(to))
                {
                    moves.Add(new Move(from, new[] { to }, new Position[0]));
                    to = to + direction;
                }
            }
        }

        private void SearchCaptures(Piece piece, Position start, Position current,
            List<Position> path, List<Position> captured, List<Move> results)
        {
            bool jumped = false;

            foreach (Position direction in AllDirections)
            {
                // 1. Slide over free squares until we meet something.
                Position enemy = current + direction;
                while (IsFree(enemy, start))
                {
                    enemy = enemy + direction;
                }

                // 2. It must be a piece on the board: an enemy that was not jumped yet in this turn.
                if (!Board.IsInside(enemy) || captured.Contains(enemy))
                {
                    continue;
                }

                Piece target = Board.GetPiece(enemy);
                if (target.Color == piece.Color)
                {
                    continue;
                }

                // 3. Every free square right behind the enemy is a possible landing.
                Position landing = enemy + direction;
                while (IsFree(landing, start))
                {
                    jumped = true;
                    path.Add(landing);
                    captured.Add(enemy);

                    SearchCaptures(piece, start, landing, path, captured, results);

                    path.RemoveAt(path.Count - 1);
                    captured.RemoveAt(captured.Count - 1);

                    landing = landing + direction;
                }
            }

            if (!jumped && captured.Count > 0)
            {
                results.Add(new Move(start, path.ToArray(), captured.ToArray()));
            }
        }

        // The king itself is still on its start square in the model, so that square counts as free.
        private bool IsFree(Position position, Position start)
        {
            return Board.IsInside(position) && (position == start || Board.GetPiece(position) == null);
        }
    }
}
