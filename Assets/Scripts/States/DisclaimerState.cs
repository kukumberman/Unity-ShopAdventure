using System.Threading.Tasks;
using Game.Managers;
using Game.States;
using Injection;
using Kukumberman.Polyoshapes.UI;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class DisclaimerState : GameStateAsync
    {
        [Inject]
        private HudManager _hudManager;

        [Inject]
        private GameStateManagerAsync _gameStateManager;

        [Inject]
        private ScreenTransitionBehaviour _screenTransition;

        private DisclaimerHudMediator _hud;

        public override async Task Initialize()
        {
            _screenTransition.SetNextTexture();
            _screenTransition.ToOpaqueImmediately();

            _hud = _hudManager.ShowAdditional<DisclaimerHudMediator>();

            _hud.OnCompleted += Hud_OnCompleted;

            await _screenTransition.ToTransparentAsync();
        }

        public override async Task Dispose()
        {
            await _screenTransition.ToOpaqueAsync();

            _hudManager.HideAdditional<DisclaimerHudMediator>();

            _hud.OnCompleted -= Hud_OnCompleted;

            _hud = null;
        }

        private void Hud_OnCompleted()
        {
            var task = _gameStateManager.SwitchToStateAsync(new MainMenuState());
            TaskUtility.Forget(task);
        }
    }
}
