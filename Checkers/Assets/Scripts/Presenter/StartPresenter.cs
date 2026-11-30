using System;
using Checkers.Flow;
using Checkers.Models;
using Checkers.Rules;
using Checkers.UI;
using Zenject;

namespace Checkers.Presenter
{
    // The Start scene: takes the typed names, saves them in the session and starts the game.
    public class StartPresenter : IInitializable, IDisposable
    {
        private const string DefaultWhiteName = "White";
        private const string DefaultBlackName = "Black";

        private readonly StartView _view;
        private readonly GameSession _session;
        private readonly SceneLoader _sceneLoader;

        public StartPresenter(StartView view, GameSession session, SceneLoader sceneLoader)
        {
            _view = view;
            _session = session;
            _sceneLoader = sceneLoader;
        }

        public void Initialize()
        {
            // Only a name someone really typed goes into the box. For a default name the box stays empty,
            // so the grey placeholder ("White name") is visible and disappears when the player types.
            _view.ShowNames(
                CustomNameOrEmpty(_session.GetPlayerName(PlayerColor.White), DefaultWhiteName),
                CustomNameOrEmpty(_session.GetPlayerName(PlayerColor.Black), DefaultBlackName));
            _view.StartClicked += OnStartClicked;
        }

        public void Dispose()
        {
            _view.StartClicked -= OnStartClicked;
        }

        private void OnStartClicked(string whiteName, string blackName)
        {
            _session.SetNames(NameOrDefault(whiteName, DefaultWhiteName), NameOrDefault(blackName, DefaultBlackName));
            _session.Reset();
            _sceneLoader.Load(SceneName.Game);
        }

        private static string CustomNameOrEmpty(string name, string defaultName)
        {
            return name == defaultName ? string.Empty : name;
        }

        // An empty box means "use the default name".
        private static string NameOrDefault(string typed, string fallback)
        {
            return string.IsNullOrWhiteSpace(typed) ? fallback : typed.Trim();
        }
    }
}
