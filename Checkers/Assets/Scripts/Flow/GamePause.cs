namespace Checkers.Flow
{
    // The one answer to "is the game paused?". Whoever shows the pause menu changes it,
    // whoever reacts to clicks only asks. Lives in the Game scene.
    public class GamePause
    {
        public bool IsPaused { get; private set; }

        public void Pause() => IsPaused = true;
        public void Resume() => IsPaused = false;
    }
}
