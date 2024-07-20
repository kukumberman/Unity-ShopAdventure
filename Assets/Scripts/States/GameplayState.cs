using System.Threading.Tasks;
using Game.Managers;
using Game.States;
using Injection;
using Kukumberman.Polyoshapes.Enums;
using Kukumberman.Polyoshapes.UI;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class GameplayState : GameStateAsync
    {
        [Inject]
        private CameraBehaviour _cameraBehaviour;

        [Inject]
        private InventoryBehaviourDemo _inventoryBehaviour;

        [Inject]
        private BuildingInteractionBehaviour _interactionBehaviour;

        [Inject]
        private LevelCollectionScriptableObject _levelCollection;

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private ScreenTransitionBehaviour _screenTransition;

        [Inject]
        private AudioManager _audioManager;

        private readonly int _levelIndex;

        public GameplayState(int levelIndex)
        {
            _levelIndex = levelIndex;
        }

        public override async Task Initialize()
        {
            _audioManager.PlayMusicIfNotPlaying();

            _screenTransition.ToOpaqueImmediately();

            _hudManager.ShowAdditional(new GameplayHudMediator(_levelIndex));

            _cameraBehaviour.SwitchToPoint(StateType.Gameplay);

            var level = _levelCollection.Items[_levelIndex];
            _inventoryBehaviour.SetLevel(level);
            _inventoryBehaviour.Create();

            await _screenTransition.ToTransparentAsync();
            _screenTransition.SetNextTexture();

            _interactionBehaviour.enabled = true;
        }

        public override async Task Dispose()
        {
            await _screenTransition.ToOpaqueAsync();

            _inventoryBehaviour.Clear();

            _interactionBehaviour.enabled = false;

            _hudManager.HideAdditional<GameplayHudMediator>();
        }
    }
}
