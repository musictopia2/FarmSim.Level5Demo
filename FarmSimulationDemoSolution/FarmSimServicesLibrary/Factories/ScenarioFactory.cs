namespace FarmSimServicesLibrary.Factories;
public class ScenarioFactory : IScenarioFactory
{
    ScenarioServicesContext IScenarioFactory.GetScenarioServices(FarmKey farm, InstantUnlimitedManager instantUnlimitedManager,
        ICropManager cropManager,
        ITreeManager treeManager,
        IAnimalManager animalManager,
        IWorkshopManager workshopManager,
        IWorksiteManager worksiteManager,
        ItemManager itemManager
        )
    {
        return new()
        {
            ScenarioGeneration = new RandomScenarioGenerationService(cropManager, treeManager,
                animalManager, workshopManager, worksiteManager, itemManager
            ),
            ScenarioProfile = new ScenarioProfileDatabase(farm),
            InventoryStarterRepository = new InventoryStockDatabase()
        };
    }
}