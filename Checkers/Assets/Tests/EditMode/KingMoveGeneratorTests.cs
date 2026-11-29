using Checkers.Models;
using Checkers.Rules;
using NUnit.Framework;

namespace Checkers.Tests
{
    public class KingMoveGeneratorTests
    {
        private BoardModel _board;
        private KingMoveGenerator _generator;

        [SetUp]
        public void SetUp()
        {
            _board = new BoardModel();
            _generator = new KingMoveGenerator(new BoardReader(_board));
            ClearBoard();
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
        public void King_SlidesAlongAllFourDiagonals()
        {
            PutKing(PlayerColor.White, 4, 3);

            var moves = _generator.GetMoves(new Position(4, 3));

            // up-left 3 + up-right 4 + down-left 3 + down-right 3
            Assert.AreEqual(13, moves.Count);
            Assert.IsFalse(moves.Exists(m => m.IsCapture));
        }

        [Test]
        public void King_SlideStopsBeforeOwnPiece()
        {
            PutKing(PlayerColor.White, 4, 3);
            PutMan(PlayerColor.White, 2, 1);

            var moves = _generator.GetMoves(new Position(4, 3));

            // up-left now only reaches (3,2): 13 - 2 squares
            Assert.AreEqual(11, moves.Count);
        }

        [Test]
        public void King_CapturesFromADistance_AndLandsOnAnyFreeSquareBehind()
        {
            PutKing(PlayerColor.White, 6, 1);
            PutMan(PlayerColor.Black, 4, 3);

            var moves = _generator.GetMoves(new Position(6, 1));

            var captures = moves.FindAll(m => m.IsCapture);
            Assert.AreEqual(4, captures.Count); // (3,4) (2,5) (1,6) (0,7)
            Assert.IsTrue(captures.TrueForAll(m => m.Captured[0] == new Position(4, 3)));
            Assert.IsTrue(captures.Exists(m => m.To == new Position(0, 7)));
        }

        [Test]
        public void King_CannotJumpTwoPiecesInARow()
        {
            PutKing(PlayerColor.White, 6, 1);
            PutMan(PlayerColor.Black, 4, 3);
            PutMan(PlayerColor.Black, 3, 4);

            var moves = _generator.GetMoves(new Position(6, 1));

            Assert.IsFalse(moves.Exists(m => m.IsCapture));
        }

        [Test]
        public void King_ChainOfTwoCaptures()
        {
            PutKing(PlayerColor.White, 7, 0);
            PutMan(PlayerColor.Black, 5, 2);
            PutMan(PlayerColor.Black, 2, 3);

            var moves = _generator.GetMoves(new Position(7, 0));

            // jump (5,2), land on (3,4), then jump (2,3) and land on (1,2) or (0,1)
            var chains = moves.FindAll(m => m.Captured.Count == 2);
            Assert.AreEqual(2, chains.Count);
            Assert.IsTrue(chains.TrueForAll(m => m.Path[0] == new Position(3, 4)));
        }
    }
}
