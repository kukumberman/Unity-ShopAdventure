using System;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;
using Kukumberman.Polyoshapes.ScriptableObjects;
using Kukumberman.Polyoshapes.States;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class MainMenuHudModel : Observable
    {
        public enum State
        {
            Menu,
            LevelSelection,
            Credits,
        }

        public State CurrentState;
        public int LevelsPerRow;
        public int LevelsPerPage;
        public int PageIndex;
        public int PageCount;

        public int VisibleLevelCount;
        public LevelButtonVisualElementModel[] LevelButtonModels;

        public int MaterialIndex;
        public int MaterialsCount;

        public CreditsItemVisualElementModel[] CreditsElementModels;
    }

    public interface IMainMenuHudView : IHudWithModel<MainMenuHudModel>
    {
        event Action OnPlayButtonClicked;
        event Action OnCreditsButtonClicked;
        event Action OnQuitButtonClicked;
        event Action<int> OnLevelButtonClicked;
        event Action OnPreviousPageClicked;
        event Action OnNextPageClicked;
        event Action OnBackButtonClicked;

        event Action<int> OnMaterialButtonClicked;

        event Action OnCreditsBackButtonClicked;
    }

    public sealed class MainMenuHudMediator : Mediator<IMainMenuHudView>
    {
        [Inject]
        private GameStateManagerAsync _gameStateManager;

        [Inject]
        private PolyoshapesGameConfigScriptableObject _gameConfig;

        [Inject]
        private LevelCollectionScriptableObject _levelCollection;

        [Inject]
        private PolyoshapesGameModel _gameModel;

        [Inject]
        private LevelVisualBehaviour _levelVisual;

        private MainMenuHudModel _viewModel;

        private Pagination _pagination;

        protected override void Show()
        {
            _pagination = new()
            {
                PageSize = _gameConfig.Config.LevelsPerPage,
                Length = _levelCollection.Items.Count,
            };

            _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
            _view.OnCreditsButtonClicked += View_OnCreditsButtonClicked;
            _view.OnQuitButtonClicked += View_OnQuitButtonClicked;
            _view.OnLevelButtonClicked += View_OnLevelButtonClicked;
            _view.OnPreviousPageClicked += View_OnPreviousPageClicked;
            _view.OnNextPageClicked += View_OnNextPageClicked;
            _view.OnBackButtonClicked += View_OnBackButtonClicked;
            _view.OnMaterialButtonClicked += View_OnMaterialButtonClicked;
            _view.OnCreditsBackButtonClicked += View_OnCreditsBackButtonClicked;

            _viewModel = new MainMenuHudModel()
            {
                CurrentState = MainMenuHudModel.State.Menu,
                LevelsPerRow = _gameConfig.Config.LevelsPerRow,
                LevelsPerPage = _gameConfig.Config.LevelsPerPage,
                PageIndex = 0,
                PageCount = _pagination.GetPageCount(),
                VisibleLevelCount = 0,
                LevelButtonModels = new LevelButtonVisualElementModel[_pagination.PageSize],
                MaterialIndex = _gameModel.IndexOfSelectedMaterial,
                MaterialsCount = _levelVisual.Count,
                CreditsElementModels = new CreditsItemVisualElementModel[]
                {
                    // todo: place inside config
                    new CreditsItemVisualElementModel()
                    {
                        Position = "Generalist Programmer",
                        Name = "Dima Pepino"
                    },
                    new CreditsItemVisualElementModel()
                    {
                        Position = "Music Composer",
                        Name = "AEA"
                    },
                }
            };

            for (int i = 0; i < _viewModel.LevelButtonModels.Length; i++)
            {
                _viewModel.LevelButtonModels[i] = new LevelButtonVisualElementModel();
            }

            FillLevelButtonModels();

            _view.Model = _viewModel;
        }

        protected override void Hide()
        {
            _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
            _view.OnCreditsButtonClicked -= View_OnCreditsButtonClicked;
            _view.OnQuitButtonClicked -= View_OnQuitButtonClicked;
            _view.OnLevelButtonClicked -= View_OnLevelButtonClicked;
            _view.OnPreviousPageClicked -= View_OnPreviousPageClicked;
            _view.OnNextPageClicked -= View_OnNextPageClicked;
            _view.OnBackButtonClicked -= View_OnBackButtonClicked;
            _view.OnMaterialButtonClicked -= View_OnMaterialButtonClicked;
            _view.OnCreditsBackButtonClicked -= View_OnCreditsBackButtonClicked;
        }

        private void View_OnPlayButtonClicked()
        {
            _viewModel.CurrentState = MainMenuHudModel.State.LevelSelection;
            _viewModel.PageIndex = 0;
            FillLevelButtonModels();
            _viewModel.SetChanged();
        }

        private void View_OnCreditsButtonClicked()
        {
            _viewModel.CurrentState = MainMenuHudModel.State.Credits;
            _viewModel.SetChanged();
        }

        private void View_OnQuitButtonClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
            //
#else
            Application.Quit();
#endif
        }

        private void View_OnLevelButtonClicked(int levelIndex)
        {
            var level = _levelCollection.Items[levelIndex];

            if (level.Items.Count == 0)
            {
                return;
            }

            var task = _gameStateManager.SwitchToStateAsync(new GameplayState(levelIndex));
            TaskUtility.Forget(task);
        }

        private void View_OnPreviousPageClicked()
        {
            if (_viewModel.PageIndex == 0)
            {
                return;
            }

            _viewModel.PageIndex -= 1;
            FillLevelButtonModels();
            _viewModel.SetChanged();
        }

        private void View_OnNextPageClicked()
        {
            if ((_viewModel.PageIndex + 1) == _viewModel.PageCount)
            {
                return;
            }

            _viewModel.PageIndex += 1;
            FillLevelButtonModels();
            _viewModel.SetChanged();
        }

        private void View_OnBackButtonClicked()
        {
            _viewModel.CurrentState = MainMenuHudModel.State.Menu;
            _viewModel.SetChanged();
        }

        private void View_OnMaterialButtonClicked(int index)
        {
            _levelVisual.SetCurrentIndex(index);

            _gameModel.IndexOfSelectedMaterial = _levelVisual.CurrentIndex;
            _gameModel.Save();

            _viewModel.MaterialIndex = _levelVisual.CurrentIndex;
            _viewModel.SetChanged();
        }

        private void View_OnCreditsBackButtonClicked()
        {
            _viewModel.CurrentState = MainMenuHudModel.State.Menu;
            _viewModel.SetChanged();
        }

        private void FillLevelButtonModels()
        {
            _pagination.GetPage(_viewModel.PageIndex, out var startIndex, out var count);

            _viewModel.VisibleLevelCount = count;

            for (int i = 0; i < count; i++)
            {
                var levelIndex = i + startIndex;

                var model = _viewModel.LevelButtonModels[i];
                model.LevelIndex = levelIndex;

                var level = _levelCollection.Items[levelIndex];
                if (level.Items.Count > 0)
                {
                    if (_gameModel.CompletedLevels.Contains(level.Id))
                    {
                        model.CurrentState = LevelButtonVisualElementModel.State.Completed;
                    }
                    else
                    {
                        model.CurrentState = LevelButtonVisualElementModel.State.Default;
                    }
                }
                else
                {
                    model.CurrentState = LevelButtonVisualElementModel.State.Locked;
                }

                model.SetChanged();
            }
        }
    }
}
