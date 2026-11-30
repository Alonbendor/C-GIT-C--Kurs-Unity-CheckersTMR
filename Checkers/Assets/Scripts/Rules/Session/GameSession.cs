using Checkers.Models;

namespace Checkers.Rules
{
    // Owns the players (names, scores, resign flags) and the final result of the game.
    // Lives for the whole app, so the Start, Game and End scenes all read the same data.
    public class GameSession
    {
        private readonly PlayersModel _players;
        private GameStatus _result = GameStatus.Playing;

        public GameSession(PlayersModel players)
        {
            _players = players;
        }

        public void SetNames(string whiteName, string blackName)
        {
            _players.White.Name = whiteName;
            _players.Black.Name = blackName;
        }

        public string GetPlayerName(PlayerColor color)
        {
            return _players.GetByColor(color).Name;
        }

        public int GetScore(PlayerColor color)
        {
            return _players.GetByColor(color).Score;
        }

        public void AddScore(PlayerColor color, int points)
        {
            _players.GetByColor(color).Score += points;
        }

        public void Resign(PlayerColor color)
        {
            _players.GetByColor(color).Resigned = true;
        }

        public bool HasResigned(PlayerColor color)
        {
            return _players.GetByColor(color).Resigned;
        }

        // A new game with the same names: scores, resign flags and the result start again.
        public void Reset()
        {
            foreach (PlayerColor color in new[] { PlayerColor.White, PlayerColor.Black })
            {
                Player player = _players.GetByColor(color);
                player.Score = 0;
                player.Resigned = false;
            }

            _result = GameStatus.Playing;
        }

        public void SetResult(GameStatus result)
        {
            _result = result;
        }

        public GameStatus GetResult()
        {
            return _result;
        }
    }
}
