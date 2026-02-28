using FamSimDataAccessLibrary.Balance;
using FamSimDataAccessLibrary.Core; //not common enough.
using FarmSim.Domain.Services.Balance;
using FarmSim.Runtime; //not common enough.
using FarmSimServicesLibrary.Factories; //not common enough.
namespace FarmSimServicesLibrary.Extensions;
public static class ServiceExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection RegisterLevel10DemoFarmServices()
        {
            services.AddFarmSimRuntime()
                .AddSingleton<IFarmRulesProvider, FarmRulesDatabase>()
                .AddSingleton<IInventoryRepository, InventoryStockDatabase>()
                .AddSingleton<IStartFarmRegistry, StartFarmDatabase>()
                .AddSingleton<IInventoryFactory, InventoryFactory>()
                .AddSingleton<ITreeFactory, TreeFactory>()
                .AddSingleton<ICropFactory, CropFactory>()
                .AddSingleton<IAnimalFactory, AnimalFactory>()
                .AddSingleton<IWorkshopFactory, WorkshopFactory>()
                .AddSingleton<IWorksiteFactory, WorksiteFactory>()
                .AddSingleton<IWorkerFactory, WorkerFactory>()
                .AddSingleton<IQuestFactory, QuestFactory>()
                .AddSingleton<IScenarioFactory, ScenarioFactory>()
                .AddSingleton<IUpgradeFactory, UpgradeFactory>()
                .AddSingleton<IProgressionFactory, ProgressionFactory>()
                .AddSingleton<ICatalogFactory, CatalogFactory>()
                .AddSingleton<IStoreFactory, StoreFactory>()
                .AddSingleton<IItemFactory, ItemFactory>()
                .AddSingleton<IInstantUnlimitedFactory, InstantUnlimitedFactory>()
                .AddSingleton<ITimedBoostFactory, TimedBoostFactory>()
                .AddSingleton<IOutputAugmentationFactory, OutputAugmentationFactory>()
                .AddSingleton<IRentalFactory, RentalFactory>()
                .AddSingleton<IRandomChestFactory, RandomChestFactory>()
                .AddSingleton<IAchievementFactory, AchievementFactory>()
                .AddSingleton<IAdvancedSettingsFactory, AdvancedSettingsFactory>()
                .AddSingleton<IBaseBalanceProvider, BalanceProfileDatabase>()
                .AddSingleton<ITreeAutomationFactory, TreeFactory>()
                .AddSingleton<ICropAutomationFactory, CropFactory>()
                .AddSingleton<IAnimalAutomationFactory, AnimalFactory>()
                .AddSingleton<IWorkshopAutomationFactory, WorkshopFactory>()
                .AddSingleton<IWorksiteAutomationFactory, WorksiteFactory>()
                .AddSingleton<IAdvancedUpgradesAutomationFactory, AdvancedUpgradeAutomationFactory>()
                .AddSingleton<IGiftFactory, GiftFactory>()
                ;
            return services;
        }
    }
}