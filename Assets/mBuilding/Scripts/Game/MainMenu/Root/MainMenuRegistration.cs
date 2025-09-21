using BaCon;
using mBuilding.Scripts.Game.Gameplay.Root;
using mBuilding.Scripts.Game.GameRoot.Services;
using mBuilding.Scripts.Game.MainMenu.Services;

namespace mBuilding.Scripts.Game.MainMenu.Root
{
    public static class MainMenuRegistration
    {
        public static void Register(DIContainer container, MainMenuEnterParams enterParams)
        {
            container.RegisterFactory(c => new SomeMainMenuService(c.Resolve<SomeCommonService>())).AsSingle();
        }
    }
}