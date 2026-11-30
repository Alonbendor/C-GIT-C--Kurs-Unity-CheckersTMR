using System;
using Checkers.Controls;
using Checkers.Flow;
using Checkers.Models;
using Checkers.Rules;
using Checkers.UI;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Checkers.Presenter
{
    // Opens and closes the pause menu (Esc or the Pause button) and handles Resign.
    // While the menu is open the board ignores clicks (GamePause).
    public class PausePresenter : IInitializable, IDisposable
    {
        private readonly InputReader _input;
        private readonly PauseView _view;
        private readonly GamePause _pause;
        private readonly BoardReader _board;
        private readonly GameSession _session;
        private readonly GameFlow _gameFlow;

        public PausePresenter(
            InputReader input,
            PauseView view,
            GamePause pause,
            BoardReader board,
            GameSession session,
            GameFlow gameFlow)
        {
            _input = input;
            _view = view;
            _pause = pause;
            _board = board;
            _session = session;
            _gameFlow = gameFlow;
        }

        public void Initialize()
        {
            _input.PausePressed += OnPauseKey;
            _view.PauseClicked += Pause;
            _view.ResumeClicked += Resume;
            _view.ResignClicked += OnResign;
        }

        public void Dispose()
        {
            _input.PausePressed -= OnPauseKey;
            _view.PauseClicked -= Pause;
            _view.ResumeClicked -= Resume;
            _view.ResignClicked -= OnResign;
        }

        // Esc opens the menu, and closes it again.
        private void OnPauseKey()
        {
            if (_pause.IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        private void Pause()
        {
            if (_pause.IsPaused || _gameFlow.IsEnded)
            {
                return;
            }

            _pause.Pause();
            string name = _session.GetPlayerName(_board.GetCurrentTurn());
            _view.ShowMenu($"{name} resigns");
        }

        private void Resume()
        {
            if (!_pause.IsPaused || _gameFlow.IsEnded)
            {
                return;
            }

            _pause.Resume();
            _view.HideMenu();
        }

        // The player whose turn it is gives up. The game stays paused, so no click gets through before the End scene.
        private void OnResign()
        {
            PlayerColor loser = _board.GetCurrentTurn();
            _view.HideMenu();
            _gameFlow.Resign(loser).Forget();
        }
    }
}
