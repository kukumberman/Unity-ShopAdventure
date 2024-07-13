using System.Collections.Generic;
using UnityEngine;
using Kukumberman.Polyoshapes.Enums;
using AYellowpaper.SerializedCollections;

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

        [SerializeField]
        private SerializedDictionary<string, Object> _resourceMap;

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;

        public StateType InitialState => _initialState;

        public int DebugStartLevelIndex => _debugStartLevelIndex;

        public IDictionary<string, Object> ResourceMap => _resourceMap;
    }
}
