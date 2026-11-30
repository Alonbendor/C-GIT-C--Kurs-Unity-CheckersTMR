using Checkers.Presenter;
using Checkers.UI;
using UnityEngine;
using Zenject;

namespace Checkers.Installers
{
    // Lives in the End scene.
    public class EndSceneInstaller : MonoInstaller
    {
        [SerializeField] private EndView endView;

        public override void InstallBindings()
        {
            Container.Bind<EndView>().FromInstance(endView).AsSingle();
            Container.BindInterfacesAndSelfTo<EndPresenter>().AsSingle();
        }
    }
}
