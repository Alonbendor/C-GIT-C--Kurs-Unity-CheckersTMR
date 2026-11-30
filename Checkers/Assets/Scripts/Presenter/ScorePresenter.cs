using System;
using Checkers.Models;
using Checkers.Rules;
using Checkers.UI;
using Zenject;

namespace Checkers.Presenter
{
    // Keeps the score board in sync: it reads the names and scores from the session
    // and redraws them whenever the rules say the score changed.
    public class ScorePresenter : IInitializable, IDisposable
    {
        private readonly MoveApplier _moveApplier;
        private readonly GameSession _session;
        private readonly ScoreView _view;

        public ScorePresenter(MoveApplier moveApplier, GameSession session, ScoreView view)
        {
            _moveApplier = moveApplier;
            _session = session;
            _view = view;
        }

        public void Initialize()
        {
            _moveApplier.ScoreChanged += Redraw;
            Redraw();
        }

        public void Dispose()
        {
            _moveApplier.ScoreChanged -= Redraw;
        }

        private void Redraw()
        {
            Show(PlayerColor.White);
            Show(PlayerColor.Black);
        }

        private void Show(PlayerColor color)
        {
            _view.Show(color, _session.GetPlayerName(color), _session.GetScore(color));
        }
    }
}
