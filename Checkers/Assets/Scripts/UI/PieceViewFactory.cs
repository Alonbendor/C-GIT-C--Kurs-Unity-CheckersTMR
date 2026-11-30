using Zenject;

namespace Checkers.UI
{
    // Zenject builds a PieceView from the prefab (set in GameSceneInstaller).
    // Empty on purpose: PlaceholderFactory already has Create().
    public class PieceViewFactory : PlaceholderFactory<PieceView>
    {
    }
}
