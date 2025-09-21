using System.Linq;
using mBuilding.Scripts.Game.State.Entities.Buildings;
using ObservableCollections;
using R3;

namespace mBuilding.Scripts.Game.State.Root
{
    public class GameStateProxy
    {
        private readonly GameState _gameState;
        public ObservableList<BuildingEntityProxy> Buildings { get; } = new();

        public GameStateProxy(GameState gameState)
        {
            _gameState = gameState;
            _gameState.Buildings.ForEach(buildingOrigin => Buildings.Add(new BuildingEntityProxy(buildingOrigin)));

            Buildings.ObserveAdd().Subscribe(e =>
            {
                BuildingEntityProxy addedBuildingEntity = e.Value;
                _gameState.Buildings.Add(addedBuildingEntity.Origin);
            });
            
            Buildings.ObserveRemove().Subscribe(e =>
            {
                var removedBuildingEntityProxy = e.Value;
                var removeBuildingEntity = _gameState.Buildings.FirstOrDefault(b => b.Id == removedBuildingEntityProxy.Id);
                _gameState.Buildings.Remove(removeBuildingEntity);
            });
        }

        public int GetEntityId() => _gameState.GlobalEntityId++;
    }
}