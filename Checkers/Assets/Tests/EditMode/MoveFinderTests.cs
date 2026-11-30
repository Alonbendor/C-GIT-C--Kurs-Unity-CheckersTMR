using System.Collections.Generic;
using Checkers.Models;
using Checkers.Rules;
using NUnit.Framework;

namespace Checkers.Tests
{
    public class MoveFinderTests
    {
        private BoardModel _board;
        private MoveFinder _finder;

        [SetUp]
        public void SetUp()
        {
            _board = new BoardModel();
            var reader = new BoardReader(_board);
            _finder = new MoveFinder(reader, new List<IMoveGenerator> { new RegularPieceMoveGenerator(reader), new KingMoveGenerator(reader) });
        }

        private void ClearBoard()
        {
            for (int row = 0; row < BoardModel.Size; row++)
            {
                for (int col = 0; col < BoardModel.Size; col++)
                {
                    _board.SetPiece(new Position(row, col), null);
                }
            }
        }

        private void PutMan(PlayerColor color, int row, int col)
        {
            _board.SetPiece(new Position(row, col), new Piece(color));
        }

        private void PutKing(PlayerColor color, int row, int col)
        {
            _board.SetPiece(new Position(row, col), new Piece(color, PieceType.King));
        }

        [Test]
        public void StartPosition_WhiteHasSevenMoves()
        {
            var moves = _finder.FindMoves();

            // the edge man has 1 step, the other three front men have 2 each
            Assert.AreEqual(7, moves.Count);
        }

        [Test]
        public void OnlyThePlayerWhoseTurnItIsMoves()
        {
            _board.CurrentTurn = PlayerColor.Black;

            var moves = _finder.FindMoves();

            Assert.AreEqual(7, moves.Count);
            Assert.IsTrue(moves.TrueForAll(m => _board.GetPiece(m.From).Color == PlayerColor.Black));
        }

        [Test]
        public void ForcedCapture_RemovesPlainSteps()
        {
            ClearBoard();
            PutMan(PlayerColor.White, 5, 2);   // can capture (4,3)
            PutMan(PlayerColor.White, 5, 6);   // could only step
            PutMan(PlayerColor.Black, 4, 3);

            var moves = _finder.FindMoves();

            Assert.AreEqual(1, moves.Count);
            Assert.IsTrue(moves[0].IsCapture);
        }

        [Test]
        public void LongestCapture_IsTheOnlyOneAllowed()
        {
            ClearBoard();
            PutMan(PlayerColor.White, 3, 0);   // can capture 1 piece
            PutMan(PlayerColor.Black, 2, 1);
            PutMan(PlayerColor.White, 7, 6);   // can capture 2 pieces in a chain
            PutMan(PlayerColor.Black, 6, 5);
            PutMan(PlayerColor.Black, 4, 5);

            var moves = _finder.FindMoves();

            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual(2, moves[0].Captured.Count);
            Assert.AreEqual(new Position(7, 6), moves[0].From);
        }

        [Test]
        public void KingMovesComeFromTheKingGenerator()
        {
            ClearBoard();
            PutKing(PlayerColor.White, 4, 3);

            var moves = _finder.FindMoves();

            Assert.AreEqual(13, moves.Count);
        }

        [Test]
        public void BlockedPlayer_HasNoMoves()
        {
            ClearBoard();
            PutMan(PlayerColor.White, 7, 0);
            PutMan(PlayerColor.Black, 6, 1);
            PutMan(PlayerColor.Black, 5, 2);

            var moves = _finder.FindMoves();

            Assert.AreEqual(0, moves.Count);
        }
    }
}
