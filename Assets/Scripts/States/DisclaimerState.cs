using Game.Managers;
using Game.States;
using Injection;
using Kukumberman.Polyoshapes.UI;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class DisclaimerState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        [Inject]
        private GameStateManager _gameStateManager;

        private DisclaimerHudMediator _hud;

        public override void Initialize()
        {
            _hud = _hudManager.ShowAdditional<DisclaimerHudMediator>();

            _hud.OnCompleted += Hud_OnCompleted;
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<DisclaimerHudMediator>();

            _hud.OnCompleted -= Hud_OnCompleted;

            _hud = null;
        }

        private void Hud_OnCompleted()
        {
            _gameStateManager.SwitchToState(new MainMenuState());
        }
    }
}
