using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using Kukumberman.Polyoshapes.States;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class GameplayHudModel : Observable
    {
        public int LevelIndex;
    }

    public interface IGameplayHudView : IHudWithModel<GameplayHudModel>
    {
        event Action OnPauseButtonClicked;
        event Action OnRestartButtonClicked;
        event Action OnNextLevelButtonClicked;
    }

    public sealed class GameplayHudMediator : Mediator<IGameplayHudView>
    {
        [Inject]
        private HudManager _hudManager;

        [Inject]
        private GameStateManager _gameStateManager;

        private GameplayHudModel _viewModel;

        private PauseHudMediator _pauseHud;

        private readonly int _levelIndex;

        public GameplayHudMediator(int levelIndex)
        {
            _levelIndex = levelIndex;
        }

        protected override void Show()
        {
            _view.OnPauseButtonClicked += View_OnPauseButtonClicked;
            _view.OnRestartButtonClicked += View_OnRestartButtonClicked;
            _view.OnNextLevelButtonClicked += View_OnNextLevelButtonClicked;

            _viewModel = new GameplayHudModel()
            {
                //
                LevelIndex = _levelIndex,
            };

            _view.Model = _viewModel;
        }

        protected override void Hide()
        {
            _view.OnPauseButtonClicked -= View_OnPauseButtonClicked;
            _view.OnRestartButtonClicked -= View_OnRestartButtonClicked;
            _view.OnNextLevelButtonClicked -= View_OnNextLevelButtonClicked;

            UnsubscribeFromPauseHud();

            if (_hudManager.IsShowed<PauseHudMediator>())
            {
                _hudManager.HideAdditional<PauseHudMediator>();
            }
        }

        private void View_OnPauseButtonClicked()
        {
            _pauseHud = _hudManager.ShowAdditional<PauseHudMediator>();

            _pauseHud.OnResumeClicked += PauseHud_OnResumeClicked;
            _pauseHud.OnMainMenuClicked += PauseHud_OnMainMenuClicked;
        }

        private void View_OnRestartButtonClicked()
        {
            throw new NotImplementedException();
        }

        private void View_OnNextLevelButtonClicked()
        {
            throw new NotImplementedException();
        }

        private void PauseHud_OnMainMenuClicked()
        {
            _gameStateManager.SwitchToState(new MainMenuState());
        }

        private void PauseHud_OnResumeClicked()
        {
            UnsubscribeFromPauseHud();

            _hudManager.HideAdditional<PauseHudMediator>();
        }

        private void UnsubscribeFromPauseHud()
        {
            if (_pauseHud != null)
            {
                _pauseHud.OnResumeClicked -= PauseHud_OnResumeClicked;
                _pauseHud.OnMainMenuClicked -= PauseHud_OnMainMenuClicked;

                _pauseHud = null;
            }
        }
    }
}
