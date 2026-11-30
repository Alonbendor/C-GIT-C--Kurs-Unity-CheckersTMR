using Checkers.Animation;
using Checkers.Controls;
using Checkers.Flow;
using Checkers.Models;
using Checkers.Presenter;
using Checkers.Rules;
using Checkers.UI;
using UnityEngine;
using Zenject;

namespace Checkers.Installers
{
    // Lives in the Game scene: everything here is created fresh each time the scene loads,
    // so reloading the scene is a new game.
    public class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private BoardView boardView;
        [SerializeField] private PieceView piecePrefab;
        [SerializeField] private HighlightView highlightView;
        [SerializeField] private CapturedPileView capturedPileView;
        [SerializeField] private ScoreView scoreView;
        [SerializeField] private CameraView cameraView;
        [SerializeField] private PauseView pauseView;

        public override void InstallBindings()
        {
            InstallModels();
            InstallMoveFinding();
            InstallMoveApplying();
            InstallEndRules();
            InstallViews();
            InstallInput();
            InstallPresenters();
        }

        private void InstallModels()
        {
            Container.Bind<BoardModel>().AsSingle();
            Container.Bind<BoardReader>().AsSingle();
        }

        private void InstallMoveFinding()
        {
            Container.Bind<IMoveGenerator>().To<RegularPieceMoveGenerator>().AsSingle();
            Container.Bind<IMoveGenerator>().To<KingMoveGenerator>().AsSingle();
            Container.Bind<MoveFinder>().AsSingle();
            Container.Bind<MoveSelector>().AsSingle();
        }

        // The order of these lines is the order the steps run in.
        private void InstallMoveApplying()
        {
            Container.Bind<IMoveStep>().To<MovePieceStep>().AsSingle();
            Container.Bind<IMoveStep>().To<RemoveCapturedStep>().AsSingle();
            Container.Bind<IMoveStep>().To<PromotionStep>().AsSingle();
            Container.Bind<IMoveStep>().To<ScoreStep>().AsSingle();
            Container.Bind<IMoveStep>().To<SwitchTurnStep>().AsSingle();
            Container.Bind<MoveApplier>().AsSingle();
        }

        // The order of these lines is the order the rules are asked in.
        private void InstallEndRules()
        {
            Container.Bind<IEndRule>().To<ResignRule>().AsSingle();
            Container.Bind<IEndRule>().To<NoPiecesRule>().AsSingle();
            Container.Bind<IEndRule>().To<NoMovesRule>().AsSingle();
            Container.Bind<GameStateService>().AsSingle();
        }

        private void InstallViews()
        {
            Container.Bind<BoardView>().FromInstance(boardView).AsSingle();
            Container.BindFactory<PieceView, PieceViewFactory>().FromComponentInNewPrefab(piecePrefab);
            Container.BindInterfacesAndSelfTo<PieceSpawner>().AsSingle();
            Container.Bind<MoveAnimator>().AsSingle();
            Container.Bind<HighlightView>().FromInstance(highlightView).AsSingle();
            Container.Bind<CapturedPileView>().FromInstance(capturedPileView).AsSingle();
            Container.Bind<ScoreView>().FromInstance(scoreView).AsSingle();
            Container.Bind<CameraView>().FromInstance(cameraView).AsSingle();
            Container.Bind<PauseView>().FromInstance(pauseView).AsSingle();
        }

        private void InstallInput()
        {
            Container.BindInterfacesAndSelfTo<InputReader>().AsSingle();
            Container.BindInterfacesAndSelfTo<BoardInput>().AsSingle();
        }

        private void InstallPresenters()
        {
            Container.Bind<GameFlow>().AsSingle();
            Container.Bind<GamePause>().AsSingle();
            Container.BindInterfacesAndSelfTo<PausePresenter>().AsSingle();
            Container.Bind<BoardAnimationPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScorePresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<TurnPresenter>().AsSingle();
        }
    }
}
