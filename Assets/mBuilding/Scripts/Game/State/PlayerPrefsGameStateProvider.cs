using System.Collections.Generic;
using mBuilding.Scripts.Game.State.Entities.Buildings;
using mBuilding.Scripts.Game.State.Root;
using R3;
using UnityEngine;

namespace mBuilding.Scripts.Game.State
{
    public class PlayerPrefsGameStateProvider : IGameStateProvider
    {
        public const string GAME_STATE_KEY = nameof(GAME_STATE_KEY);
        public const string GAME_SETTINGS_STATE_KEY = nameof(GAME_SETTINGS_STATE_KEY);
        
        public GameStateProxy GameState { get; private set; }
        public GameSettingsStateProxy GameSettingsState { get; private set; }

        private GameState _gameStateOrigin;
        private GameSettingsState _gameSettingsStateOrigin;
        
        public Observable<GameStateProxy> LoadGameState()
        {
            if (!PlayerPrefs.HasKey(GAME_STATE_KEY))
            {
                GameState = CreateGameStateFromSettings();
                
                Debug.Log("Game Sate created from settings: " + JsonUtility.ToJson(_gameStateOrigin, true));
                
                SaveGameState();
            }
            else
            {
                var json = PlayerPrefs.GetString(GAME_STATE_KEY);
                _gameStateOrigin = JsonUtility.FromJson<GameState>(json);
                GameState = new GameStateProxy(_gameStateOrigin); 
                Debug.Log("Game State loaded: " + json);
            }
            
            return Observable.Return(GameState);
        }

        public Observable<GameStateProxy> LoadSettingsState()
        {
            if (!PlayerPrefs.HasKey(GAME_SETTINGS_STATE_KEY))
            {
                GameSettingsState = CreateGameSettingsStateFromSettings();
                
                Debug.Log("Game Settings Sate created from settings: " + JsonUtility.ToJson(_gameSettingsStateOrigin, true));
                
                SaveSettingsState();
            }
            else
            {
                var json = PlayerPrefs.GetString(GAME_SETTINGS_STATE_KEY);
                _gameSettingsStateOrigin = JsonUtility.FromJson<GameSettingsState>(json);
                GameSettingsState = new GameSettingsStateProxy(_gameSettingsStateOrigin);
                Debug.Log("Game Settings State loaded: " + json);
            }
            
            return Observable.Return(GameState);
        }

        public Observable<bool> SaveGameState()
        {
            var json = JsonUtility.ToJson(GameState, true);
            PlayerPrefs.SetString(GAME_STATE_KEY, json);
            
            return Observable.Return(true);
        }

        public Observable<bool> SaveSettingsState()
        {
            var json = JsonUtility.ToJson(GameSettingsState, true);
            PlayerPrefs.SetString(GAME_SETTINGS_STATE_KEY, json);
            
            return Observable.Return(true);
        }

        public Observable<bool> ResetGameState()
        {
            GameState = CreateGameStateFromSettings();
            SaveGameState();
            
            return Observable.Return(true);
        }

        public Observable<bool> ResetSettingsState()
        {
            GameSettingsState = CreateGameSettingsStateFromSettings();
            SaveSettingsState();
            
            return Observable.Return(true);
        }

        private GameStateProxy CreateGameStateFromSettings()
        {
            _gameStateOrigin = new GameState
            {
                Buildings = new List<BuildingEntity>
                {
                    new()
                    {
                        TypeId = "PRO100"
                    },
                    new()
                    {
                        TypeId = "PRO101"
                    }
                }
            };
            
            return new GameStateProxy(_gameStateOrigin);
        }
        
        private GameSettingsStateProxy CreateGameSettingsStateFromSettings()
        {
            _gameSettingsStateOrigin = new GameSettingsState
            {
                MusicVolume = 5,
                SFXVolume = 5
            };
            
            return new GameSettingsStateProxy(_gameSettingsStateOrigin);
        }        
    }
}