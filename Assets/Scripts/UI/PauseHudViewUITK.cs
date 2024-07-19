using System;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class PauseHudViewUITK : BaseHudUITK, IPauseHudView
    {
        public event Action OnResumeButtonClicked;
        public event Action OnMainMenuButtonClicked;

        private Button _btnResume;
        private Button _btnMainMenu;

        protected override void OnEnable()
        {
            _btnResume = this.Q<Button>("btn-resume");
            _btnMainMenu = this.Q<Button>("btn-main-menu");

            Debug.Assert(_btnResume != null);
            Debug.Assert(_btnMainMenu != null);

            _btnResume.clicked += BtnResume_clicked;
            _btnMainMenu.clicked += BtnMainMenu_clicked;

            PolyoshapesUI.RegisterSoundClassNamesForElements(_btnResume, _btnMainMenu);

            VisualElementAudioUtility.RootRegisterSoundOnClickEvent(this);
            VisualElementAudioUtility.RootRegisterSoundOnMouseEnterEvent(this);
        }

        protected override void OnDisable()
        {
            VisualElementAudioUtility.RootUnregisterSoundOnClickEvent(this);
            VisualElementAudioUtility.RootUnregisterSoundOnMouseEnterEvent(this);

            _btnResume = null;
            _btnMainMenu = null;
        }

        private void BtnResume_clicked()
        {
            OnResumeButtonClicked.SafeInvoke();
        }

        private void BtnMainMenu_clicked()
        {
            OnMainMenuButtonClicked.SafeInvoke();
        }
    }
}
