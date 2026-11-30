using Checkers.Flow;
using Checkers.Models;
using Checkers.Rules;
using Zenject;

namespace Checkers.Installers
{
    // Lives in the ProjectContext: everything here exists for the whole app, across all scenes.
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<PlayersModel>().AsSingle();
            Container.Bind<GameSession>().AsSingle();
            Container.Bind<SceneLoader>().AsSingle();
        }
    }
}
