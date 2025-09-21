using BaCon;

namespace mBuilding.Scripts.Game.MainMenu.Root.View
{
    public static class MainMenuViewModelsRegistration
    {
        public static void Register(DIContainer container)
        {
            container.RegisterFactory(_ => new UIMainMenuRootViewModel()).AsSingle();
        }
    }
}