using System.Collections.Generic;
using Game.Config;
using Game.Domain;

namespace Kukumberman.Polyoshapes
{
    public sealed class PolyoshapesGameModel : GameModel
    {
        public List<string> CompletedLevels;

        protected override void PopulateDefaultModel(GameConfig config)
        {
            CompletedLevels = new List<string>();
        }
    }
}
