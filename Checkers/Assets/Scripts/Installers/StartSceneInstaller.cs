using Checkers.Presenter;
using Checkers.UI;
using UnityEngine;
using Zenject;

namespace Checkers.Installers
{
    // Lives in the Start scene.
    public class StartSceneInstaller : MonoInstaller
    {
        [SerializeField] private StartView startView;

        public override void InstallBindings()
        {
            Container.Bind<StartView>().FromInstance(startView).AsSingle();
            Container.BindInterfacesAndSelfTo<StartPresenter>().AsSingle();
        }
    }
}
