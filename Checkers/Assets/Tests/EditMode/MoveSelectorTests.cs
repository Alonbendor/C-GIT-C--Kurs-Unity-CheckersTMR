using System.Collections.Generic;
using System.Linq;
using Checkers.Models;
using Checkers.Rules;
using NUnit.Framework;

namespace Checkers.Tests
{
    public class MoveSelectorTests
    {
        private BoardModel _board;
        private MoveSelector _selector;

        [SetUp]
        public void SetUp()
        {
            _board = new BoardModel();
            var reader = new BoardReader(_board);
            var finder = new MoveFinder(reader, new List<IMoveGenerator> { new RegularPieceMoveGenerator(reader), new KingMoveGenerator(reader) });
            _selector = new MoveSelector(finder);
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

        [Test]
        public void ClickOnAPieceThatCanMove_SelectsIt()
        {
            _selector.StartTurn();

            Move picked = _selector.Click(new Position(5, 0));

            Assert.IsNull(picked);
            Assert.AreEqual(new Position(5, 0), _selector.Selected);
            CollectionAssert.AreEquivalent(new[] { new Position(4, 1) }, _selector.GetTargets());
        }

        [Test]
        public void ClickOnAPieceThatCannotMove_DoesNotSelectIt()
        {
            _selector.StartTurn();

            // (7,0) is boxed in by its own pieces at the start
            _selector.Click(new Position(7, 0));

            Assert.IsFalse(_selector.Selected.HasValue);
        }

        [Test]
        public void ClickOnAnEmptySquare_ClearsTheSelection()
        {
            _selector.StartTurn();
            _selector.Click(new Position(5, 0));

            _selector.Click(new Position(3, 3));

            Assert.IsFalse(_selector.Selected.HasValue);
            Assert.IsEmpty(_selector.GetTargets().ToList());
        }

        [Test]
        public void ClickOnATarget_ReturnsTheMove()
        {
            _selector.StartTurn();
            _selector.Click(new Position(5, 0));

            Move picked = _selector.Click(new Position(4, 1));

            Assert.IsNotNull(picked);
            Assert.AreEqual(new Position(5, 0), picked.From);
            Assert.AreEqual(new Position(4, 1), picked.To);
        }

        [Test]
        public void StartTurn_ForgetsTheOldSelection()
        {
            _selector.StartTurn();
            _selector.Click(new Position(5, 0));

            _selector.StartTurn();

            Assert.IsFalse(_selector.Selected.HasValue);
        }

        [Test]
        public void ForcedCapture_OnlyThePieceThatMustCaptureIsMovable()
        {
            ClearBoard();
            PutMan(PlayerColor.White, 5, 2);   // can capture (4,3)
            PutMan(PlayerColor.White, 5, 6);   // could only step, so it is not allowed
            PutMan(PlayerColor.Black, 4, 3);
            _selector.StartTurn();

            CollectionAssert.AreEquivalent(new[] { new Position(5, 2) }, _selector.GetMovablePieces());
        }

        // Two different chains that end on the same square (here: the start square, going round the ring clockwise or not).
        private void SetUpRing()
        {
            ClearBoard();
            PutMan(PlayerColor.White, 6, 3);
            PutMan(PlayerColor.Black, 5, 2);
            PutMan(PlayerColor.Black, 3, 2);
            PutMan(PlayerColor.Black, 3, 4);
            PutMan(PlayerColor.Black, 5, 4);
            _selector.StartTurn();
        }

        [Test]
        public void TwoChainsEndingOnTheSameSquare_PlayerChoosesThePath()
        {
            SetUpRing();
            var start = new Position(6, 3);

            // select the piece, then click the square both chains end on
            _selector.Click(start);
            Move picked = _selector.Click(start);

            Assert.IsNull(picked, "nothing is played yet, the player must choose the path");
            CollectionAssert.AreEquivalent(new[] { new Position(4, 1), new Position(4, 5) }, _selector.GetTargets());

            // choose the first hop: only one chain is left, so it is played
            picked = _selector.Click(new Position(4, 1));

            Assert.IsNotNull(picked);
            Assert.AreEqual(new Position(4, 1), picked.Path[0]);
            Assert.AreEqual(4, picked.Captured.Count);
        }

        [Test]
        public void ClickElsewhereWhileChoosingAPath_CancelsTheChoice()
        {
            SetUpRing();
            var start = new Position(6, 3);
            _selector.Click(start);
            _selector.Click(start);

            Move picked = _selector.Click(new Position(0, 1));

            Assert.IsNull(picked);
            Assert.IsFalse(_selector.Selected.HasValue);
            Assert.IsEmpty(_selector.GetTargets().ToList());
        }
    }
}
