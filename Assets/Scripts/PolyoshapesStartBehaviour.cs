using UnityEngine;
using Kukumberman.Polyoshapes.Enums;

namespace Kukumberman.Polyoshapes
{
    public sealed class PolyoshapesStartBehaviour : MonoBehaviour
    {
        [SerializeField]
        private bool _overrideInitialState;

        [SerializeField]
        private StateType _initialState;

        [SerializeField]
        private int _debugStartLevelIndex;

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;

        public StateType InitialState => _initialState;

        public int DebugStartLevelIndex => _debugStartLevelIndex;
    }
}
