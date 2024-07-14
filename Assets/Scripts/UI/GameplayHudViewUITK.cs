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
        public event Action OnPauseButtonClicked;
        public event Action OnRestartButtonClicked;
        public event Action OnNextLevelButtonClicked;

        private Label _labelLevelNumber;
        private GenericButtonVisualElement _btnPause;
        private GenericButtonVisualElement _btnRestart;
        private GenericButtonVisualElement _btnNextLevel;

        protected override void OnEnable()
        {
            _labelLevelNumber = this.Q<Label>("label-level-number");
            _btnPause = this.Q<GenericButtonVisualElement>("btn-pause");
            _btnRestart = this.Q<GenericButtonVisualElement>("btn-restart");
            _btnNextLevel = this.Q<GenericButtonVisualElement>("btn-level-next");

            Debug.Assert(_labelLevelNumber != null);
            Debug.Assert(_btnPause != null);
            Debug.Assert(_btnRestart != null);
            Debug.Assert(_btnNextLevel != null);

            _btnPause.RegisterCallback<ClickEvent>(BtnPause_clicked);
            _btnRestart.RegisterCallback<ClickEvent>(BtnRestart_clicked);
            _btnNextLevel.RegisterCallback<ClickEvent>(BtnNextLevel_clicked);
        }

        protected override void OnDisable()
        {
            _btnPause.UnregisterCallback<ClickEvent>(BtnPause_clicked);
            _btnRestart.UnregisterCallback<ClickEvent>(BtnRestart_clicked);
            _btnNextLevel.UnregisterCallback<ClickEvent>(BtnNextLevel_clicked);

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
