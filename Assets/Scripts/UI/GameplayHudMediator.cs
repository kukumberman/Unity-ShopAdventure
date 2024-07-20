using System;
using System.Collections;
using Core;
using Game.Core;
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
        public bool DisplayNextLevelButton;
        public bool DisplayRestartLevelButton;
    }

    public interface IGameplayHudView : IHudWithModel<GameplayHudModel>
    {
        event Action OnPauseButtonClicked;
        event Action OnRestartButtonClicked;
        event Action OnNextLevelButtonClicked;

        void ShowLevelCompletedEmoji();
    }

    public sealed class GameplayHudMediator : Mediator<IGameplayHudView>
    {
        [Inject]
        private HudManager _hudManager;

        [Inject]
        private GameStateManagerAsync _gameStateManager;

        [Inject]
        private BuildingInteractionBehaviour _interactionBehaviour;

        [Inject]
        private LevelCollectionScriptableObject _levelCollection;

        [Inject]
        private PolyoshapesGameModel _gameModel;

        [Inject]
        private PolyoshapesStartBehaviour _game;

        [Inject]
        private Timer _timer;

        [Inject]
        private AudioManager _audioManager;

        private GameplayHudModel _viewModel;

        private PauseHudMediator _pauseHud;

        private bool _lastInteractionState;

        private readonly int _levelIndex;

        public GameplayHudMediator(int levelIndex)
        {
            _levelIndex = levelIndex;
        }

        protected override void Show()
        {
            _interactionBehaviour.OnLevelCompleted += InteractionBehaviour_OnLevelCompleted;
            _interactionBehaviour.OnSelected += InteractionBehaviour_OnSelected;

            _view.OnPauseButtonClicked += View_OnPauseButtonClicked;
            _view.OnRestartButtonClicked += View_OnRestartButtonClicked;
            _view.OnNextLevelButtonClicked += View_OnNextLevelButtonClicked;

            _viewModel = new GameplayHudModel()
            {
                //
                LevelIndex = _levelIndex,
                DisplayNextLevelButton = false,
                DisplayRestartLevelButton = false,
            };

            _view.Model = _viewModel;

            _timer.TICK += EditorOnly__Timer_TICK;
        }

        protected override void Hide()
        {
            _timer.TICK -= EditorOnly__Timer_TICK;

            _interactionBehaviour.OnLevelCompleted -= InteractionBehaviour_OnLevelCompleted;
            _interactionBehaviour.OnSelected -= InteractionBehaviour_OnSelected;

            _view.OnPauseButtonClicked -= View_OnPauseButtonClicked;
            _view.OnRestartButtonClicked -= View_OnRestartButtonClicked;
            _view.OnNextLevelButtonClicked -= View_OnNextLevelButtonClicked;

            UnsubscribeFromPauseHud();

            if (_hudManager.IsShowed<PauseHudMediator>())
            {
                _hudManager.HideAdditional<PauseHudMediator>();
            }
        }

        private void InteractionBehaviour_OnLevelCompleted()
        {
            _interactionBehaviour.enabled = false;

            _viewModel.DisplayNextLevelButton = HasNextLevel();
            _viewModel.DisplayRestartLevelButton = false;
            _viewModel.SetChanged();

            _view.ShowLevelCompletedEmoji();
            PlayParticleSystem();
            PlayLevelCompletedSound();

            var level = _levelCollection.Items[_levelIndex];
            if (!_gameModel.CompletedLevels.Contains(level.Id))
            {
                _gameModel.CompletedLevels.Add(level.Id);
                _gameModel.Save();
            }
        }

        private void InteractionBehaviour_OnSelected()
        {
            _viewModel.DisplayRestartLevelButton = true;
            _viewModel.SetChanged();
        }

        private void View_OnPauseButtonClicked()
        {
            _pauseHud = _hudManager.ShowAdditional<PauseHudMediator>();

            _pauseHud.OnResumeClicked += PauseHud_OnResumeClicked;
            _pauseHud.OnMainMenuClicked += PauseHud_OnMainMenuClicked;

            _lastInteractionState = _interactionBehaviour.enabled;
            _interactionBehaviour.enabled = false;
        }

        private void View_OnRestartButtonClicked()
        {
            var restarted = _interactionBehaviour.Restart();

            if (restarted)
            {
                _viewModel.DisplayRestartLevelButton = false;
                _viewModel.SetChanged();
            }
        }

        private void View_OnNextLevelButtonClicked()
        {
            if (!_interactionBehaviour.IsLevelCompleted())
            {
                return;
            }

            if (!HasNextLevel())
            {
                return;
            }

            var task = _gameStateManager.SwitchToStateAsync(new GameplayState(_levelIndex + 1));
            TaskUtility.Forget(task);
        }

        private void PauseHud_OnMainMenuClicked()
        {
            var task = _gameStateManager.SwitchToStateAsync(new MainMenuState());
            TaskUtility.Forget(task);
        }

        private void PauseHud_OnResumeClicked()
        {
            _interactionBehaviour.enabled = _lastInteractionState;

            UnsubscribeFromPauseHud();

            // Dima: delayed call to play click sound (otherwise subscribed sound event is not called)
            _audioManager.StartCoroutine(HidePauseHud());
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

        private bool HasNextLevel()
        {
            var nextLevelIndex = _levelIndex + 1;

            var validIndex = nextLevelIndex < _levelCollection.Items.Count;
            if (!validIndex)
            {
                return false;
            }

            var level = _levelCollection.Items[nextLevelIndex];
            if (level.Items.Count == 0)
            {
                return false;
            }

            return true;
        }

        private void EditorOnly__Timer_TICK()
        {
            if (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Space))
            {
                _view.ShowLevelCompletedEmoji();
                PlayParticleSystem();
                PlayLevelCompletedSound();
            }
        }

        private void PlayParticleSystem()
        {
            if (!_game.ResourceMap.TryGetValue("Level Particle System", out var obj))
            {
                return;
            }

            var particleSystem = (
                obj as UnityEngine.GameObject
            ).GetComponent<UnityEngine.ParticleSystem>();

            if (particleSystem == null)
            {
                return;
            }

            particleSystem.Play();
        }

        private void PlayLevelCompletedSound()
        {
            _audioManager.PlaySoundAudioClipById("level-completed");
        }

        private IEnumerator HidePauseHud()
        {
            yield return null;

            _hudManager.HideAdditional<PauseHudMediator>();
        }
    }
}
