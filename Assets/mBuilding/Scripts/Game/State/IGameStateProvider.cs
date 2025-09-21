using mBuilding.Scripts.Game.State.Root;
using R3;

namespace mBuilding.Scripts.Game.State
{
    public interface IGameStateProvider
    {
        public GameStateProxy GameState { get; }
        public GameSettingsStateProxy GameSettingsState { get; }
        
        public Observable<GameStateProxy> LoadGameState();
        public Observable<GameStateProxy> LoadSettingsState();
        public Observable<bool> SaveGameState();
        public Observable<bool> SaveSettingsState();
        public Observable<bool> ResetGameState();
        public Observable<bool> ResetSettingsState();
    }
}