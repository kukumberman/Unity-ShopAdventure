using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Managers;
using Game.States;
using Injection;
using Kukumberman.Polyoshapes.Enums;
using Kukumberman.Polyoshapes.UI;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class MainMenuState : GameStateAsync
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

        [Inject]
        private ScreenTransitionBehaviour _screenTransition;

        [Inject]
        private LevelPropVisualBehaviour _levelPropVisual;

        [Inject]
        private AudioManager _audioManager;

        public override async Task Initialize()
        {
            _audioManager.CrossFadeToNextMusic();

            _levelPropVisual.ShowNext();

            _screenTransition.ToOpaqueImmediately();

            _hudManager.ShowAdditional<MainMenuHudMediator>();

            _cameraBehaviour.SwitchToPoint(StateType.MainMenu);
            _cameraBehaviour.Setup();

            var level = GetMenuLevel();
            _inventoryBehaviour.SetLevel(level);
            _inventoryBehaviour.Create();
            _inventoryBehaviour.RandomizeInventory();

            await _screenTransition.ToTransparentAsync();
            _screenTransition.SetNextTexture();
        }

        public override async Task Dispose()
        {
            await _screenTransition.ToOpaqueAsync();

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
