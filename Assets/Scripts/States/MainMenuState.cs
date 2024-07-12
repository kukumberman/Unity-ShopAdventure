using System.Collections.Generic;
using Game.Managers;
using Game.States;
using Injection;
using Kukumberman.Polyoshapes.Enums;
using Kukumberman.Polyoshapes.UI;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class MainMenuState : GameState
    {
        [Inject]
        private PolyoshapesStartBehaviour _game;

        [Inject]
        private CameraBehaviour _cameraBehaviour;

        [Inject]
        private InventoryBehaviourDemo _inventoryBehaviour;

        [Inject]
        private LevelCollectionScriptableObject _levelCollection;

        [Inject]
        private HudManager _hudManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<MainMenuHudMediator>();

            _cameraBehaviour.SwitchToPoint(StateType.MainMenu);
            _cameraBehaviour.Setup();

            var level = GetMenuLevel();
            _inventoryBehaviour.SetLevel(level);
            _inventoryBehaviour.Create();
            _inventoryBehaviour.RandomizeInventory();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MainMenuHudMediator>();

            _inventoryBehaviour.Clear();
        }

        private LevelScriptableObject GetMenuLevel()
        {
            if (_game.OverrideInitialState)
            {
                return _levelCollection.Items[_game.DebugStartLevelIndex];
            }

            var levelsToRandomizeFrom = new List<LevelScriptableObject>(
                _levelCollection.Items.Count
            );

            for (int i = 0; i < _levelCollection.Items.Count; i++)
            {
                var level = _levelCollection.Items[i];

                if (level.Items.Count > 0)
                {
                    levelsToRandomizeFrom.Add(level);
                }
            }

            var randomIndex = UnityEngine.Random.Range(0, levelsToRandomizeFrom.Count);
            var randomLevel = levelsToRandomizeFrom[randomIndex];

            return randomLevel;
        }
    }
}
