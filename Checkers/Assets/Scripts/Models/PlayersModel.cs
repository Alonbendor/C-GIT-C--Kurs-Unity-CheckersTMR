namespace Checkers.Models
{
    public class PlayersModel
    {
        public Player White { get; }
        public Player Black { get; }

        public PlayersModel()
        {
            White = new Player(PlayerColor.White, "White");
            Black = new Player(PlayerColor.Black, "Black");
        }

        public Player GetByColor(PlayerColor color) => color == PlayerColor.White ? White : Black;
    }
}
