using BaCon;
using mBuilding.Scripts.Game.Gameplay.Services;

namespace mBuilding.Scripts.Game.Gameplay.Root.View
{
    public static class GameplayViewModelsRegistration
    {
        public static void Register(DIContainer container)
        {
            container.RegisterFactory(c => new UIGameplayRootViewModel()).AsSingle();
            container.RegisterFactory(c => new WorldGameplayRootViewModel(container.Resolve<BuildingsService>())).AsSingle();
        }
    }
}