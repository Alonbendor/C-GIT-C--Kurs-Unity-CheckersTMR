using System.Collections.Generic;
using Checkers.Models;
using Checkers.Rules;
using NUnit.Framework;

namespace Checkers.Tests
{
    public class MoveApplierTests
    {
        private BoardModel _board;
        private GameSession _session;
        private MoveApplier _applier;

        [SetUp]
        public void SetUp()
        {
            _board = new BoardModel();
            _session = new GameSession(new PlayersModel());
            _applier = new MoveApplier(new List<IMoveStep>
            {
                new MovePieceStep(_board),
                new RemoveCapturedStep(_board),
                new PromotionStep(_board),
                new ScoreStep(_board, _session),
                new SwitchTurnStep(_board)
            });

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

        private static Move Step(Position from, Position to)
        {
            return new Move(from, new[] { to }, new Position[0]);
        }

        [Test]
        public void Step_MovesThePiece()
        {
            PutMan(PlayerColor.White, 5, 2);

            _applier.Apply(Step(new Position(5, 2), new Position(4, 3)));

            Assert.IsNull(_board.GetPiece(new Position(5, 2)));
            Assert.IsNotNull(_board.GetPiece(new Position(4, 3)));
        }

        [Test]
        public void Capture_RemovesTheCapturedPiece()
        {
            PutMan(PlayerColor.White, 5, 2);
            PutMan(PlayerColor.Black, 4, 3);
            var capture = new Move(new Position(5, 2), new[] { new Position(3, 4) }, new[] { new Position(4, 3) });

            _applier.Apply(capture);

            Assert.IsNull(_board.GetPiece(new Position(4, 3)));
            Assert.IsNotNull(_board.GetPiece(new Position(3, 4)));
        }

        [Test]
        public void ManEndingOnTheLastRow_IsCrowned()
        {
            PutMan(PlayerColor.White, 1, 2);

            _applier.Apply(Step(new Position(1, 2), new Position(0, 1)));

            Assert.IsTrue(_board.GetPiece(new Position(0, 1)).IsKing);
        }

        [Test]
        public void ManOnlyPassingThroughTheLastRow_IsNotCrowned()
        {
            PutMan(PlayerColor.White, 2, 1);
            PutMan(PlayerColor.Black, 1, 2);
            PutMan(PlayerColor.Black, 1, 4);
            var chain = new Move(
                new Position(2, 1),
                new[] { new Position(0, 3), new Position(2, 5) },
                new[] { new Position(1, 2), new Position(1, 4) });

            _applier.Apply(chain);

            Assert.IsFalse(_board.GetPiece(new Position(2, 5)).IsKing);
        }

        [Test]
        public void Capture_AddsOnePointPerCapturedPiece()
        {
            PutMan(PlayerColor.White, 2, 1);
            PutMan(PlayerColor.Black, 1, 2);
            PutMan(PlayerColor.Black, 1, 4);
            var chain = new Move(
                new Position(2, 1),
                new[] { new Position(0, 3), new Position(2, 5) },
                new[] { new Position(1, 2), new Position(1, 4) });

            _applier.Apply(chain);

            Assert.AreEqual(2, _session.GetScore(PlayerColor.White));
            Assert.AreEqual(0, _session.GetScore(PlayerColor.Black));
        }

        [Test]
        public void TurnSwitchesAfterTheMove()
        {
            PutMan(PlayerColor.White, 5, 2);

            _applier.Apply(Step(new Position(5, 2), new Position(4, 3)));

            Assert.AreEqual(PlayerColor.Black, _board.CurrentTurn);
        }

        [Test]
        public void Events_Fire()
        {
            PutMan(PlayerColor.White, 5, 2);
            PutMan(PlayerColor.Black, 4, 3);
            Move applied = null;
            int scoreChanged = 0;
            _applier.MoveApplied += move => applied = move;
            _applier.ScoreChanged += () => scoreChanged++;
            var capture = new Move(new Position(5, 2), new[] { new Position(3, 4) }, new[] { new Position(4, 3) });

            _applier.Apply(capture);

            Assert.AreSame(capture, applied);
            Assert.AreEqual(1, scoreChanged);
        }

        [Test]
        public void PlainStep_DoesNotRaiseScoreChanged()
        {
            PutMan(PlayerColor.White, 5, 2);
            int scoreChanged = 0;
            _applier.ScoreChanged += () => scoreChanged++;

            _applier.Apply(Step(new Position(5, 2), new Position(4, 3)));

            Assert.AreEqual(0, scoreChanged);
        }
    }
}
