using System;
using Game.Core.UI;
using Game.UI.Hud;

namespace Kukumberman.Polyoshapes.UI
{
    public interface IPauseHudView : IHud
    {
        event Action OnResumeButtonClicked;
        event Action OnMainMenuButtonClicked;
    }

    public sealed class PauseHudMediator : Mediator<IPauseHudView>
    {
        public event Action OnResumeClicked;
        public event Action OnMainMenuClicked;

        protected override void Show()
        {
            _view.OnResumeButtonClicked += View_OnResumeButtonClicked;
            _view.OnMainMenuButtonClicked += View_OnMainMenuButtonClicked;
        }

        protected override void Hide()
        {
            _view.OnResumeButtonClicked -= View_OnResumeButtonClicked;
            _view.OnMainMenuButtonClicked -= View_OnMainMenuButtonClicked;
        }

        private void View_OnResumeButtonClicked()
        {
            OnResumeClicked.SafeInvoke();
        }

        private void View_OnMainMenuButtonClicked()
        {
            OnMainMenuClicked.SafeInvoke();
        }
    }
}
