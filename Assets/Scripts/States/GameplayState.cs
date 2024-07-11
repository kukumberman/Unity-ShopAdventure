using Game.Managers;
using Game.States;
using Injection;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class GameplayState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        private readonly int _levelIndex;

        public GameplayState(int levelIndex)
        {
            _levelIndex = levelIndex;
        }

        public override void Initialize()
        {
            //_hudManager.ShowAdditional<GameplayHudMediator>();
        }

        public override void Dispose()
        {
            //_hudManager.HideAdditional<GameplayHudMediator>();
        }
    }
}
