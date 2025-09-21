using BaCon;
using mBuilding.Scripts.Game.Gameplay.Root;
using mBuilding.Scripts.Game.Gameplay.Root.View;
using mBuilding.Scripts.Game.MainMenu.Root.View;
using R3;
using UnityEngine;

namespace mBuilding.Scripts.Game.MainMenu.Root
{
    public class MainMenuEntryPoint : MonoBehaviour
    {
        [SerializeField] private UIMainMenuRootBinder _sceneUIRootPrefab;
        
        public Observable<MainMenuExitParams> Run(DIContainer mainMenuContainer, MainMenuEnterParams enterParams)
        {
            MainMenuRegistration.Register(mainMenuContainer, enterParams);
            var mainMenuViewModelsContainer = new DIContainer(mainMenuContainer);
            MainMenuViewModelsRegistration.Register(mainMenuViewModelsContainer);
            
            //

            mainMenuViewModelsContainer.Resolve<UIMainMenuRootViewModel>();
            
            var uiRoot = mainMenuContainer.Resolve<UIRootView>();
            var uiScene = Instantiate(_sceneUIRootPrefab);
            uiRoot.AttachSceneUI(uiScene.gameObject);
            
            var exitSignalSubj = new Subject<Unit>();
            uiScene.Bind(exitSignalSubj);
            
            Debug.Log($"MAIN MENU ENTER POINT: Run main menu scene. Result: {enterParams?.Result}");

            var saveFileName = "SAVE.sv";

            var gameplayEnterParams = new GameplayEnterParams(saveFileName);
            var mainMenuExitParam = new MainMenuExitParams(gameplayEnterParams);
            var exitToGameplaySceneSignal = exitSignalSubj.Select(_ => mainMenuExitParam);
            
            return exitToGameplaySceneSignal;
        }
    }
}