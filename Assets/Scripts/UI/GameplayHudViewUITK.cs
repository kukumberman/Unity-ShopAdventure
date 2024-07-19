using System;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class GameplayHudViewUITK
        : BaseHudWithModelUITK<GameplayHudModel>,
            IGameplayHudView
    {
        private const string kEmojiClassNameHidden = "hidden";

        public event Action OnPauseButtonClicked;
        public event Action OnRestartButtonClicked;
        public event Action OnNextLevelButtonClicked;

        private VisualElement _veEmoji;
        private Label _labelLevelNumber;
        private GenericButtonVisualElement _btnPause;
        private GenericButtonVisualElement _btnRestart;
        private GenericButtonVisualElement _btnNextLevel;

        private UnityGifStorage _gifStorage;
        private Coroutine _coroutine;

        protected override void OnEnable()
        {
            _veEmoji = this.Q<VisualElement>(className: "emoji-level-completed");

            _labelLevelNumber = this.Q<Label>("label-level-number");
            _btnPause = this.Q<GenericButtonVisualElement>("btn-pause");
            _btnRestart = this.Q<GenericButtonVisualElement>("btn-restart");
            _btnNextLevel = this.Q<GenericButtonVisualElement>("btn-level-next");

            Debug.Assert(_veEmoji != null);
            Debug.Assert(_labelLevelNumber != null);
            Debug.Assert(_btnPause != null);
            Debug.Assert(_btnRestart != null);
            Debug.Assert(_btnNextLevel != null);

            _btnPause.RegisterCallback<ClickEvent>(BtnPause_clicked);
            _btnRestart.RegisterCallback<ClickEvent>(BtnRestart_clicked);
            _btnNextLevel.RegisterCallback<ClickEvent>(BtnNextLevel_clicked);

            _veEmoji.AddToClassList(kEmojiClassNameHidden);

            _gifStorage = UnityEngine.Object.FindObjectOfType<UnityGifStorage>();

            PolyoshapesUI.RegisterSoundClassNamesForElements(_btnPause, _btnRestart, _btnNextLevel);

            VisualElementAudioUtility.RootRegisterSoundOnClickEvent(this);
            VisualElementAudioUtility.RootRegisterSoundOnMouseEnterEvent(this);
        }

        protected override void OnDisable()
        {
            VisualElementAudioUtility.RootUnregisterSoundOnClickEvent(this);
            VisualElementAudioUtility.RootUnregisterSoundOnMouseEnterEvent(this);

            if (_coroutine != null)
            {
                _gifStorage.StopCoroutine(_coroutine);
            }

            _btnPause.UnregisterCallback<ClickEvent>(BtnPause_clicked);
            _btnRestart.UnregisterCallback<ClickEvent>(BtnRestart_clicked);
            _btnNextLevel.UnregisterCallback<ClickEvent>(BtnNextLevel_clicked);

            _veEmoji = null;
            _labelLevelNumber = null;
            _btnPause = null;
            _btnRestart = null;
        }

        protected override void OnModelChanged(GameplayHudModel model)
        {
            _labelLevelNumber.text = string.Format("Level {0}", model.LevelIndex + 1);

            _btnNextLevel.EnableInClassList("hidden", !model.DisplayNextLevelButton);
            _btnRestart.EnableInClassList("hidden", !model.DisplayRestartLevelButton);
        }

        public void ShowLevelCompletedEmoji()
        {
            _veEmoji.EnableInClassList(kEmojiClassNameHidden, false);

            var gif = _gifStorage.GetByName(_veEmoji.name);

            var routine = UnityGifUtility.Play(
                gif,
                (sprite) =>
                {
                    _veEmoji.style.backgroundImage = Background.FromSprite(sprite);
                },
                () =>
                {
                    _veEmoji.EnableInClassList(kEmojiClassNameHidden, true);
                }
            );

            _coroutine = _gifStorage.StartCoroutine(routine);
        }

        private void BtnPause_clicked(ClickEvent evt)
        {
            OnPauseButtonClicked.SafeInvoke();
        }

        private void BtnRestart_clicked(ClickEvent evt)
        {
            OnRestartButtonClicked.SafeInvoke();
        }

        private void BtnNextLevel_clicked(ClickEvent evt)
        {
            OnNextLevelButtonClicked.SafeInvoke();
        }
    }
}
