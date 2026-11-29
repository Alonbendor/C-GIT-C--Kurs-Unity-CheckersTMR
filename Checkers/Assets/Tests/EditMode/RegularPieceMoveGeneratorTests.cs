using Checkers.Models;
using Checkers.Rules;
using NUnit.Framework;

namespace Checkers.Tests
{
    public class RegularPieceMoveGeneratorTests
    {
        private BoardModel _board;
        private RegularPieceMoveGenerator _generator;

        [SetUp]
        public void SetUp()
        {
            _board = new BoardModel();
            _generator = new RegularPieceMoveGenerator(new BoardReader(_board));
        }

        // Removes every piece, so a test can build exactly the position it needs.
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

        private void Put(PlayerColor color, int row, int col)
        {
            _board.SetPiece(new Position(row, col), new Piece(color));
        }

        [Test]
        public void StartPosition_EdgeManHasOneStep()
        {
            var moves = _generator.GetMoves(new Position(5, 0));

            Assert.AreEqual(1, moves.Count);
            Assert.AreEqual(new Position(4, 1), moves[0].To);
            Assert.IsFalse(moves[0].IsCapture);
        }

        [Test]
        public void StartPosition_MiddleManHasTwoSteps()
        {
            var moves = _generator.GetMoves(new Position(5, 2));

            Assert.AreEqual(2, moves.Count);
        }

        [Test]
        public void StartPosition_BackRowManIsBlocked()
        {
            var moves = _generator.GetMoves(new Position(7, 0));

            Assert.AreEqual(0, moves.Count);
        }

        [Test]
        public void SingleCapture_IsFound()
        {
            ClearBoard();
            Put(PlayerColor.White, 5, 2);
            Put(PlayerColor.Black, 4, 3);

            var moves = _generator.GetMoves(new Position(5, 2));

            Move capture = moves.Find(m => m.IsCapture);
            Assert.IsNotNull(capture);
            Assert.AreEqual(new Position(3, 4), capture.To);
            Assert.AreEqual(1, capture.Captured.Count);
            Assert.AreEqual(new Position(4, 3), capture.Captured[0]);
        }

        [Test]
        public void ManCapturesBackward()
        {
            ClearBoard();
            Put(PlayerColor.White, 4, 3);
            Put(PlayerColor.Black, 5, 4);

            var moves = _generator.GetMoves(new Position(4, 3));

            Move capture = moves.Find(m => m.IsCapture);
            Assert.IsNotNull(capture);
            Assert.AreEqual(new Position(6, 5), capture.To);
        }

        [Test]
        public void TwoJumpChain_IsOneMove()
        {
            ClearBoard();
            Put(PlayerColor.White, 5, 2);
            Put(PlayerColor.Black, 4, 3);
            Put(PlayerColor.Black, 2, 3);

            var moves = _generator.GetMoves(new Position(5, 2));

            Move chain = moves.Find(m => m.IsCapture);
            Assert.IsNotNull(chain);
            Assert.AreEqual(2, chain.Path.Count);
            Assert.AreEqual(new Position(3, 4), chain.Path[0]);
            Assert.AreEqual(new Position(1, 2), chain.Path[1]);
            Assert.AreEqual(2, chain.Captured.Count);
        }

        [Test]
        public void OwnPiece_BlocksStepAndCapture()
        {
            ClearBoard();
            Put(PlayerColor.White, 5, 2);
            Put(PlayerColor.White, 4, 3);

            var moves = _generator.GetMoves(new Position(5, 2));

            // Only the other diagonal (4,1) is free.
            Assert.AreEqual(1, moves.Count);
            Assert.IsFalse(moves[0].IsCapture);
        }

        [Test]
        public void EnemyOnEdge_CannotBeJumped()
        {
            ClearBoard();
            Put(PlayerColor.White, 4, 1);
            Put(PlayerColor.Black, 3, 0);

            var moves = _generator.GetMoves(new Position(4, 1));

            Assert.IsFalse(moves.Exists(m => m.IsCapture));
        }

        [Test]
        public void CirclingChain_NoPieceIsJumpedTwice()
        {
            // Four black pieces around a square: the man can go all the way round
            // and land on its own start square, but may not jump any piece twice.
            ClearBoard();
            Put(PlayerColor.White, 5, 2);
            Put(PlayerColor.Black, 4, 3);
            Put(PlayerColor.Black, 2, 3);
            Put(PlayerColor.Black, 2, 1);
            Put(PlayerColor.Black, 4, 1);

            var moves = _generator.GetMoves(new Position(5, 2));

            // One route clockwise, one counterclockwise, each captures all four.
            Assert.AreEqual(2, moves.Count);
            Assert.IsTrue(moves.TrueForAll(m => m.Captured.Count == 4));
            Assert.IsTrue(moves.TrueForAll(m => m.To == new Position(5, 2)));
        }
    }
}
