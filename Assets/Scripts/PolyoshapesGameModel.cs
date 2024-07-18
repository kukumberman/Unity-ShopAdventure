using System.Collections.Generic;
using Game.Config;
using Game.Domain;

namespace Kukumberman.Polyoshapes
{
    public sealed class PolyoshapesGameModel : GameModel
    {
        public int IndexOfSelectedMaterial;
        public List<string> CompletedLevels;

        protected override void PopulateDefaultModel(GameConfig config)
        {
            IndexOfSelectedMaterial = 0;
            CompletedLevels = new List<string>();
        }
    }
}
