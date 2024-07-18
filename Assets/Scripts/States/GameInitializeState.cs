using Game.Core.UI;
using Game.Domain;
using Game.Managers;
using Game.States;
using Injection;
using UnityEngine;
using Kukumberman.Polyoshapes.Enums;
using Kukumberman.Polyoshapes.ScriptableObjects;
using Kukumberman.Polyoshapes.UI;

namespace Kukumberman.Polyoshapes.States
{
    public sealed class GameInitializeState : GameState
    {
        [Inject]
        private PolyoshapesStartBehaviour _game;

        [Inject]
        private Context _context;

        [Inject]
        private PolyoshapesGameConfigScriptableObject _gameConfig;

        [Inject]
        private LevelVisualBehaviour _levelVisual;

        public override void Initialize()
        {
            var gameModel = GameModel.Load<PolyoshapesGameModel>(_gameConfig.Config);
            _context.Install(gameModel);

            var hudManager = _context.GetByName("HudManager_UITK") as HudManager;

            hudManager.Orientation = Game.Enums.HudOrientation.Default;
            if (hudManager.HudFactory is HudFactoryUITK hudFactory)
            {
                hudFactory.Bind(typeof(IDisclaimerHudView), () => new DisclaimerHudViewUITK());
                hudFactory.Bind(typeof(IMainMenuHudView), () => new MainMenuHudViewUITK());
                hudFactory.Bind(typeof(IGameplayHudView), () => new GameplayHudViewUITK());
                hudFactory.Bind(typeof(IPauseHudView), () => new PauseHudViewUITK());
            }

            var gameStateManager = new GameStateManagerAsync();

            _context.Install(hudManager);
            _context.Install(gameStateManager);
            _context.ApplyInstall();

            var nextState = GetNextState();
            var task = gameStateManager.SwitchToStateAsync(nextState);
            TaskUtility.Forget(task);

            _levelVisual.SetCurrentIndex(gameModel.IndexOfSelectedMaterial);
        }

        public override void Dispose()
        {
            //
        }

        private GameStateAsync GetNextState()
        {
            if (!_game.OverrideInitialState)
            {
                return new DisclaimerState();
            }

            switch (_game.InitialState)
            {
                case StateType.Disclaimer:
                    return new DisclaimerState();
                case StateType.MainMenu:
                    return new MainMenuState();
                case StateType.Gameplay:
                    return new GameplayState(_game.DebugStartLevelIndex);
                default:
                    Debug.LogWarning(
                        $"Initial switch for state [{_game.InitialState}] is not implemented"
                    );
                    return new MainMenuState();
            }
        }
    }
}
