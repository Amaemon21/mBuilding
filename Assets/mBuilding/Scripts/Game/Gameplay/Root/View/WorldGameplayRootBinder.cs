using System;
using System.Collections.Generic;
using mBuilding.Scripts.Game.Gameplay.View.Buildings;
using ObservableCollections;
using R3;
using UnityEngine;

namespace mBuilding.Scripts.Game.Gameplay.Root.View
{
    public class WorldGameplayRootBinder : MonoBehaviour
    {
        [SerializeField] private BuildingBinder _buildingPrefab;
        
        private readonly Dictionary<int, BuildingBinder> _createdBuildingsMap = new();
        
        private readonly CompositeDisposable _disposable = new();
        
        public void Bind(WorldGameplayRootViewModel viewModel)
        {
            foreach (var building in viewModel.AllBuildings)
            {
                CreateBuildingViewModel(building);
            }
            
            _disposable.Add(viewModel.AllBuildings.ObserveAdd().Subscribe(e =>
            {
                CreateBuildingViewModel(e.Value);
            }));
            
            _disposable.Add(viewModel.AllBuildings.ObserveRemove().Subscribe(e =>
            {
                DestoryBuildingViewModel(e.Value);
            }));
        }

        private void CreateBuildingViewModel(BuildingViewModel buildingViewModel)
        {
            BuildingBinder createdBuilding = Instantiate(_buildingPrefab);
            createdBuilding.Bind(buildingViewModel);
            
            _createdBuildingsMap[buildingViewModel.BuildingEntityId] = createdBuilding;
        }
        
        private void DestoryBuildingViewModel(BuildingViewModel buildingViewModel)
        {
            if (_createdBuildingsMap.TryGetValue(buildingViewModel.BuildingEntityId, out BuildingBinder createdBuilding))
            {
                Destroy(createdBuilding.gameObject);
                _createdBuildingsMap.Remove(buildingViewModel.BuildingEntityId);
            }
        }

        private void OnDestroy()
        {
            _disposable?.Dispose();
        }
    }
}