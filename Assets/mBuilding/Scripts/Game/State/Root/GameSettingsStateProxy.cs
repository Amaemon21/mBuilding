using R3;

namespace mBuilding.Scripts.Game.State.Root
{
    public class GameSettingsStateProxy
    {
        public ReactiveProperty<int> MusicVolume;
        public ReactiveProperty<int> SFXVolume;

        public GameSettingsStateProxy(GameSettingsState gameSettingsState)
        {
            MusicVolume = new ReactiveProperty<int>(gameSettingsState.MusicVolume);
            SFXVolume = new ReactiveProperty<int>(gameSettingsState.SFXVolume);
            
            MusicVolume.Skip(1).Subscribe(value => MusicVolume.Value = value);
            SFXVolume.Skip(1).Subscribe(value => SFXVolume.Value = value);
        }
    }
}