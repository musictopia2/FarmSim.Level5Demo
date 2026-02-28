namespace FarmSimServicesLibrary.Factories;
public class WorksiteFactory : IWorksiteFactory, IWorksiteAutomationFactory
{
    private static IWorksiteRecipes GetRecipes(FarmKey farm)
    {
        IWorksiteRecipes output;
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            output = new FarmSim.Content.Country.DataAccess.WorksiteRecipeRepository();
        }
        else if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            output = new FarmSim.Content.Tropical.DataAccess.WorksiteRecipeRepository();
        }
        else
        {
            throw new CustomBasicException("Not Supported");
        }
        return output;
    }
    WorksiteServicesContext IWorksiteFactory.GetWorksiteServices(FarmKey farm)
    {
        WorksiteInstanceDatabase instance = new(farm);
        IWorksiteRecipes recipes = GetRecipes(farm);
        WorksiteServicesContext output = new()
        {
            WorksiteRecipes = recipes,
            WorksiteRepository = instance
        };
        return output;
    }
    WorksiteAutomationServicesContext IWorksiteAutomationFactory.GetWorksiteServices(FarmKey farm)
    {
        IWorksiteRecipes recipes = GetRecipes(farm);
        WorksiteAutomationServicesContext output = new()
        {
            WorksiteRecipes = recipes,
            WorksiteAutomationProfile = new WorksiteAutomationStateDatabase(farm),
            WorksiteBaseRulesProvider = new WorksiteBaseRuleDatabase()
        };
        return output;
    }
}