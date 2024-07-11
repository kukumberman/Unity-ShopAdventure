using Game;
using UnityEngine;
using Kukumberman.Polyoshapes.States;

namespace Kukumberman.Polyoshapes
{
    public sealed class PolyoshapesInitialStateBehavirour : MonoBehaviour
    {
        [SerializeField]
        private GameStartBehaviour _gameStart;

        private void Awake()
        {
            _gameStart.InitialStateFunc = () =>
            {
                return new GameInitializeState();
            };
        }
    }
}
