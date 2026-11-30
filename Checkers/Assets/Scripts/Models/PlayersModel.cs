namespace Checkers.Models
{
    public class PlayersModel
    {
        // The names shown when nobody typed one. Black's pieces are red on the board, so the player is called Red.
        public const string DefaultWhiteName = "White";
        public const string DefaultBlackName = "Red";

        public Player White { get; }
        public Player Black { get; }

        public PlayersModel()
        {
            White = new Player(PlayerColor.White, DefaultWhiteName);
            Black = new Player(PlayerColor.Black, DefaultBlackName);
        }

        public Player GetByColor(PlayerColor color) => color == PlayerColor.White ? White : Black;
    }
}
