using System.Collections.Generic;
using Checkers.Models;
using Checkers.Rules;
using NUnit.Framework;

namespace Checkers.Tests
{
    public class GameStateServiceTests
    {
        private BoardModel _board;
        private GameSession _session;
        private GameStateService _service;

        [SetUp]
        public void SetUp()
        {
            _board = new BoardModel();
            _session = new GameSession(new PlayersModel());

            var reader = new BoardReader(_board);
            var moveFinder = new MoveFinder(reader, new List<IMoveGenerator> { new RegularPieceMoveGenerator(reader), new KingMoveGenerator(reader) });

            _service = new GameStateService(new List<IEndRule>
            {
                new ResignRule(_session),
                new NoPiecesRule(reader),
                new NoMovesRule(reader, moveFinder)
            });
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
        public void StartPosition_IsStillPlaying()
        {
            Assert.AreEqual(GameStatus.Playing, _service.Evaluate());
        }

        [Test]
        public void WhiteToMoveWithNoPieces_BlackWins()
        {
            ClearBoard();
            PutMan(PlayerColor.Black, 2, 1);

            Assert.AreEqual(GameStatus.BlackWon, _service.Evaluate());
        }

        [Test]
        public void BlackToMoveWithNoPieces_WhiteWins()
        {
            ClearBoard();
            PutMan(PlayerColor.White, 5, 2);
            _board.CurrentTurn = PlayerColor.Black;

            Assert.AreEqual(GameStatus.WhiteWon, _service.Evaluate());
        }

        [Test]
        public void StuckWhiteMan_HasNoMovesAndLoses()
        {
            ClearBoard();
            PutMan(PlayerColor.White, 7, 0);
            PutMan(PlayerColor.Black, 6, 1);
            PutMan(PlayerColor.Black, 5, 2);

            Assert.AreEqual(GameStatus.BlackWon, _service.Evaluate());
        }

        [Test]
        public void WhiteResigns_BlackWins()
        {
            _session.Resign(PlayerColor.White);

            Assert.AreEqual(GameStatus.BlackWon, _service.Evaluate());
        }

        [Test]
        public void BlackResigns_WhiteWins()
        {
            _session.Resign(PlayerColor.Black);

            Assert.AreEqual(GameStatus.WhiteWon, _service.Evaluate());
        }
    }
}
