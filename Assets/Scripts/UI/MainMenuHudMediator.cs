using System;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;
using Kukumberman.Polyoshapes.States;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class MainMenuHudModel : Observable
    {
        //
    }

    public interface IMainMenuHudView : IHudWithModel<MainMenuHudModel>
    {
        event Action OnPlayButtonClicked;
        event Action OnCreditsButtonClicked;
        event Action OnQuitButtonClicked;
        event Action<int> OnLevelButtonClicked;
    }

    public sealed class MainMenuHudMediator : Mediator<IMainMenuHudView>
    {
        [Inject]
        private GameStateManager _gameStateManager;

        private MainMenuHudModel _viewModel;

        protected override void Show()
        {
            _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
            _view.OnCreditsButtonClicked += View_OnCreditsButtonClicked;
            _view.OnQuitButtonClicked += View_OnQuitButtonClicked;
            _view.OnLevelButtonClicked += View_OnLevelButtonClicked;

            _viewModel = new MainMenuHudModel()
            {
                //
            };

            _view.Model = _viewModel;
        }

        protected override void Hide()
        {
            _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
            _view.OnCreditsButtonClicked -= View_OnCreditsButtonClicked;
            _view.OnQuitButtonClicked -= View_OnQuitButtonClicked;
            _view.OnLevelButtonClicked -= View_OnLevelButtonClicked;
        }

        private void View_OnPlayButtonClicked()
        {
            throw new NotImplementedException();
        }

        private void View_OnCreditsButtonClicked()
        {
            throw new NotImplementedException();
        }

        private void View_OnQuitButtonClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
            Application.OpenURL(webplayerQuitURL);
#else
            Application.Quit();
#endif
        }

        private void View_OnLevelButtonClicked(int levelIndex)
        {
            _gameStateManager.SwitchToState(new GameplayState(levelIndex));
        }
    }
}
