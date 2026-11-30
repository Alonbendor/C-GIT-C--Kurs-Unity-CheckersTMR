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
        private readonly SceneLoader _sceneLoader;

        public GameFlow(GameSession session, SceneLoader sceneLoader)
        {
            _session = session;
            _sceneLoader = sceneLoader;
        }

        public async UniTask EndGame(GameStatus result)
        {
            _session.SetResult(result);
            await UniTask.Delay(SecondsBeforeEndScreen * 1000);
            _sceneLoader.Load(SceneName.End);
        }
    }
}
