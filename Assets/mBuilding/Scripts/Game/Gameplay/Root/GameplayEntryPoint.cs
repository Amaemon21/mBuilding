using BaCon;
using mBuilding.Scripts.Game.Gameplay.Root.View;
using mBuilding.Scripts.Game.Gameplay.Services;
using mBuilding.Scripts.Game.State;
using ObservableCollections;
using R3;
using UnityEngine;

namespace mBuilding.Scripts.Game.Gameplay.Root
{
    public class GameplayEntryPoint : MonoBehaviour
    {
        [SerializeField] private UIGameplayRootBinder _sceneUIRootPrefab;
        [SerializeField] private WorldGameplayRootBinder _worldRootBinder;
         
        public Observable<GameplayExitParams> Run(DIContainer gameplayContainer, GameplayEnterParams enterParams)
        {
            GameplayRegistrations.Register(gameplayContainer, enterParams);
            var gameplayViewModelsContainer = new DIContainer(gameplayContainer);
            GameplayViewModelsRegistration.Register(gameplayViewModelsContainer);
            
            var gameStateProvider = gameplayContainer.Resolve<IGameStateProvider>();
            
            //
            
            gameStateProvider.GameState.Buildings.ObserveAdd().Subscribe(e  =>
            {
                var building = e.Value;
                Debug.Log("Building placed. " +
                          $"TypeId: {building.TypeId} " +
                          $"Id: {building.Id} " +
                          $"Position: {building.Position.Value}");
            });

            var buildingService = gameplayContainer.Resolve<BuildingsService>();

            buildingService.PlaceBuildings("HOUSE", GetRandomPosition());
            buildingService.PlaceBuildings("FARM", GetRandomPosition());
            buildingService.PlaceBuildings("MINE", GetRandomPosition());
            
            //TEST
            _worldRootBinder.Bind(gameplayViewModelsContainer.Resolve<WorldGameplayRootViewModel>());
            gameplayViewModelsContainer.Resolve<UIGameplayRootViewModel>();
            
            var uiRoot = gameplayContainer.Resolve<UIRootView>();
            var uiScene = Instantiate(_sceneUIRootPrefab);
            uiRoot.AttachSceneUI(uiScene.gameObject);
            
            var exitSceneSignalSubject = new Subject<Unit>();
            uiScene.Bind(exitSceneSignalSubject);
            
            Debug.Log($"GAMEPLAY ENTER POINT: save file name: {enterParams.SaveFileName}");

            var mainMenuEnterParams = new MainMenuEnterParams("Fatality");
            var exitParams = new GameplayExitParams(mainMenuEnterParams);
            var exitToMainMenuSceneSignal = exitSceneSignalSubject.Select(_ => exitParams);
            
            return exitToMainMenuSceneSignal;
        }

        private Vector3Int GetRandomPosition()
        {
            var x = Random.Range(-5, 5);
            var y = Random.Range(-5, 5);
            
            return new Vector3Int(x, y, 0);
        }
    }
}