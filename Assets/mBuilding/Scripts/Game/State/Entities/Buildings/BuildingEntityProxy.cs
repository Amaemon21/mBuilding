using R3;
using UnityEngine;

namespace mBuilding.Scripts.Game.State.Entities.Buildings
{
    public class BuildingEntityProxy
    {
        public int Id { get; }
        public string TypeId { get; }
        public BuildingEntity Origin { get; }
        
        public ReactiveProperty<Vector3Int> Position { get; }
        public ReactiveProperty<int> Level { get; }

        public BuildingEntityProxy(BuildingEntity entity)
        {
            Origin = entity;
            
            Id = Origin.Id;
            TypeId = Origin.TypeId;
            Position = new ReactiveProperty<Vector3Int>(Origin.Position);
            Level = new ReactiveProperty<int>(Origin.Level);

            Position.Skip(1).Subscribe(value => Origin.Position = value);
            Level.Skip(1).Subscribe(value => Origin.Level = value);
        }
    }
}