using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Kukumberman.Polyoshapes.ScriptableObjects;

namespace Kukumberman.Polyoshapes.UI
{
    public sealed class DisclaimerHudModel : Observable
    {
        public string DisclaimerTitle;
        public string DisclaimerText;
    }

    public interface IDisclaimerHudView : IHudWithModel<DisclaimerHudModel>
    {
        float Duration { set; }

        event Action OnCompleted;
    }

    public sealed class DisclaimerHudMediator : Mediator<IDisclaimerHudView>
    {
        [Inject]
        private PolyoshapesGameConfigScriptableObject _gameConfig;

        public event Action OnCompleted;

        protected override void Show()
        {
            _view.OnCompleted += View_OnCompleted;

            _view.Duration = _gameConfig.Config.DisclaimerDuration;

            _view.Model = new DisclaimerHudModel
            {
                DisclaimerTitle = _gameConfig.Config.DisclaimerTitle,
                DisclaimerText = _gameConfig.Config.DisclaimerText,
            };
        }

        protected override void Hide()
        {
            _view.OnCompleted -= View_OnCompleted;
        }

        private void View_OnCompleted()
        {
            OnCompleted.SafeInvoke();
        }
    }
}
