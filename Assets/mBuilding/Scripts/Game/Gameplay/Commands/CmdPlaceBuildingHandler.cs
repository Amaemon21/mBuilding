using mBuilding.Scripts.Game.State.cmd;
using mBuilding.Scripts.Game.State.Entities.Buildings;
using mBuilding.Scripts.Game.State.Root;

namespace mBuilding.Scripts.Game.Gameplay.Commands
{
    public class CmdPlaceBuildingHandler : ICommandHandler<CmdPlaceBuilding>
    {
        private readonly GameStateProxy _gameStateProxy;

        public CmdPlaceBuildingHandler(GameStateProxy gameStateProxy)
        {
            _gameStateProxy = gameStateProxy;
        }
        
        public bool Handle(CmdPlaceBuilding command)
        {
            var entityId = _gameStateProxy.GetEntityId();
            var newBuildingEntity = new BuildingEntity
            {
                Id = entityId,
                Position = command.Position,
                TypeId = command.BuildingTypeId
            };
            
            var newBuildingEnityProxy = new BuildingEntityProxy(newBuildingEntity);
            
            _gameStateProxy.Buildings.Add(newBuildingEnityProxy);
            
            return true;
        }
    }
}