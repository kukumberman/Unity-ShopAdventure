using System;
using Game.Config;
using UnityEngine;

namespace Kukumberman.Polyoshapes.ScriptableObjects
{
    [CreateAssetMenu(
        fileName = "",
        menuName = "SO/" + nameof(PolyoshapesGameConfigScriptableObject)
    )]
    public sealed class PolyoshapesGameConfigScriptableObject : ScriptableObject
    {
        public PolyoshapesGameConfig Config;
    }

    [Serializable]
    public sealed class PolyoshapesGameConfig : GameConfig
    {
        [Tooltip("Value in seconds")]
        public float DisclaimerDuration;

        public string DisclaimerTitle;

        [TextArea(5, 10)]
        public string DisclaimerText;

        public int LevelsPerRow;
        public int LevelsPerPage;
    }
}
