using Game.Managers;
using Game.States;
using Injection;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class DisclaimerState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        [Inject]
        private GameStateManager _gameStateManager;

        public override void Initialize()
        {
            //_hudManager.ShowAdditional<MainMenuHudMediator>();

            _gameStateManager.SwitchToState(new MainMenuState());
        }

        public override void Dispose()
        {
            //_hudManager.HideAdditional<MainMenuHudMediator>();
        }
    }
}
