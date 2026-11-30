using Checkers.Models;
using Checkers.Rules;
using Cysharp.Threading.Tasks;

namespace Checkers.Flow
{
    // What happens when the game is over: remember the result, give the player a moment
    // to look at the final board, then go to the End scene. Lives in the Game scene.
    public class GameFlow
    {
        private const int SecondsBeforeEndScreen = 2;

        private readonly GameSession _session;
        private readonly GameStateService _gameState;
        private readonly SceneLoader _sceneLoader;

        public bool IsEnded { get; private set; }

        public GameFlow(GameSession session, GameStateService gameState, SceneLoader sceneLoader)
        {
            _session = session;
            _gameState = gameState;
            _sceneLoader = sceneLoader;
        }

        // A player gave up. The resign rule decides who won, like any other end of the game.
        public UniTask Resign(PlayerColor loser)
        {
            _session.Resign(loser);
            return EndGame(_gameState.Evaluate());
        }

        public async UniTask EndGame(GameStatus result)
        {
            if (IsEnded)
            {
                return;   // the game can only end once
            }

            IsEnded = true;
            _session.SetResult(result);
            await UniTask.Delay(SecondsBeforeEndScreen * 1000);
            _sceneLoader.Load(SceneName.End);
        }
    }
}
