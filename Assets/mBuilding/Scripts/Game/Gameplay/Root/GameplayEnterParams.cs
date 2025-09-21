using mBuilding.Scripts.Game.GameRoot;

namespace mBuilding.Scripts.Game.Gameplay.Root
{
    public class GameplayEnterParams : SceneEnterParams
    {
        public string SaveFileName { get; }
        public int LevelNumber { get; }
        
        public GameplayEnterParams(string saveFileName) : base(Scenes.GAMEPLAY)
        {
            SaveFileName = saveFileName;
        }
    }
}