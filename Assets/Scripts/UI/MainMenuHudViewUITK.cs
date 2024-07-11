using System;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class MainMenuHudViewUITK
        : BaseHudWithModelUITK<MainMenuHudModel>,
            IMainMenuHudView
    {
        public event Action OnPlayButtonClicked;
        public event Action OnCreditsButtonClicked;
        public event Action OnQuitButtonClicked;
        public event Action<int> OnLevelButtonClicked;

        private Button _btnPlay;

        protected override void OnEnable()
        {
            _btnPlay = this.Q<Button>("btn-play");

            Debug.Assert(_btnPlay != null);

            _btnPlay.clicked += BtnPlay_clicked;
        }

        protected override void OnDisable()
        {
            _btnPlay.clicked -= BtnPlay_clicked;

            _btnPlay = null;
        }

        protected override void OnApplyModel(MainMenuHudModel model)
        {
            //
        }

        protected override void OnModelChanged(MainMenuHudModel model)
        {
            //
        }

        private void BtnPlay_clicked()
        {
            throw new NotImplementedException();
        }
    }
}
