using Game.Managers;
using Game.States;
using Injection;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class GameplayState : GameState
    {
        [Inject]
        private InventoryBehaviourDemo _inventoryBehaviour;

        [Inject]
        private BuildingInteractionBehaviour _interactionBehaviour;

        [Inject]
        private LevelCollectionScriptableObject _levelCollection;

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

            var level = _levelCollection.Items[_levelIndex];
            _inventoryBehaviour.SetLevel(level);
            _inventoryBehaviour.Create();

            _interactionBehaviour.enabled = true;
        }

        public override void Dispose()
        {
            _inventoryBehaviour.Clear();

            _interactionBehaviour.enabled = false;

            //_hudManager.HideAdditional<GameplayHudMediator>();
        }
    }
}
