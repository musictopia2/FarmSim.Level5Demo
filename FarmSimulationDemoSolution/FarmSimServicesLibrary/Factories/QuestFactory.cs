namespace FarmSimServicesLibrary.Factories;
public class QuestFactory : IQuestFactory
{
    QuestServicesContext IQuestFactory.GetQuestServices(FarmKey farm, ICropManager cropManager,
        ITreeManager treeManager, IAnimalManager animalManager,
        IWorkshopManager workshopManager, ItemManager itemManager, RulesManager rulesManager
        )
    {

        IQuestGenerationService generation;
        if (rulesManager.AutomationEnabled)
        {
            generation = new AutomaticRandomQuestGenerationService(cropManager, treeManager, animalManager, workshopManager, itemManager);
        }
        else
        {
            generation = new ManualRandomQuestGenerationService(cropManager, treeManager, animalManager, workshopManager, itemManager);
        }

        return new()
        {
            QuestProfile = new QuestProfileDatabase(farm),
            QuestGenerationService = generation,
            OrderBoardSizeProvider = new OrderBoardProvider()
        };
    }
}