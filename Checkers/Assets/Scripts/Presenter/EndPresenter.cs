using System;
using System.Collections.Generic;
using Checkers.Flow;
using Checkers.Models;
using Checkers.Rules;
using Checkers.UI;
using Zenject;

namespace Checkers.Presenter
{
    // The End scene: shows the result from the session and sends the player on.
    public class EndPresenter : IInitializable, IDisposable
    {
        private readonly EndView _view;
        private readonly GameSession _session;
        private readonly SceneLoader _sceneLoader;

        public EndPresenter(EndView view, GameSession session, SceneLoader sceneLoader)
        {
            _view = view;
            _session = session;
            _sceneLoader = sceneLoader;
        }

        public void Initialize()
        {
            string white = _session.GetPlayerName(PlayerColor.White);
            string black = _session.GetPlayerName(PlayerColor.Black);

            var titles = new Dictionary<GameStatus, string>
            {
                [GameStatus.WhiteWon] = $"{white} wins!",
                [GameStatus.BlackWon] = $"{black} wins!",
                [GameStatus.Draw] = "It's a draw!",
                [GameStatus.Playing] = string.Empty
            };

            _view.ShowTitle(titles[_session.GetResult()]);
            _view.ShowWhite($"{white}: {_session.GetScore(PlayerColor.White)}");
            _view.ShowBlack($"{black}: {_session.GetScore(PlayerColor.Black)}");

            _view.PlayAgainClicked += OnPlayAgain;
            _view.MainMenuClicked += OnMainMenu;
        }

        public void Dispose()
        {
            _view.PlayAgainClicked -= OnPlayAgain;
            _view.MainMenuClicked -= OnMainMenu;
        }

        // Same names, fresh scores.
        private void OnPlayAgain()
        {
            _session.Reset();
            _sceneLoader.Load(SceneName.Game);
        }

        private void OnMainMenu()
        {
            _session.Reset();
            _sceneLoader.Load(SceneName.Start);
        }
    }
}
