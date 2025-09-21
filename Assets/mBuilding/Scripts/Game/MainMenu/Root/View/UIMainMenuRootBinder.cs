using R3;
using UnityEngine;

namespace mBuilding.Scripts.Game.Gameplay.Root.View
{
    public class UIMainMenuRootBinder : MonoBehaviour
    {
        private Subject<Unit> _exitSceneSignalSubject;
        
        public void Bind(Subject<Unit> exitSceneSignalSubject)
        {
            _exitSceneSignalSubject = exitSceneSignalSubject;
        }
        
        public void HandleGoToGameplayButtonClick()
        {
            _exitSceneSignalSubject.OnNext(Unit.Default);
        }
    }
}