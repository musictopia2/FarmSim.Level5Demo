namespace FarmSimServicesLibrary.Factories;
public class WorkshopFactory : IWorkshopFactory, IWorkshopAutomationFactory
{
    private static IWorkshopRecipes GetRecipes(FarmKey farm)
    {
        IWorkshopRecipes output;
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            output = new FarmSim.Content.Country.DataAccess.WorkshopRecipeRepository();
        }
        else if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            output = new FarmSim.Content.Tropical.DataAccess.WorkshopRecipeRepository();
        }
        else
        {
            throw new CustomBasicException("Not Supported");
        }
        return output;
    }
    WorkshopServicesContext IWorkshopFactory.GetWorkshopServices(FarmKey farm)
    {
        IWorkshopRecipes recipes = GetRecipes(farm);
        WorkshopInstanceDatabase instance = new(farm);
        WorkshopServicesContext output = new()
        {
            WorkshopRecipes = recipes,
            WorkshopRespository = instance
        };
        return output;
    }
    WorkshopAutomationServicesContext IWorkshopAutomationFactory.GetWorkshopServices(FarmKey farm)
    {
        IWorkshopRecipes recipes = GetRecipes(farm);
        WorkshopAutomationServicesContext output = new()
        {
            WorkshopRecipes = recipes,
            WorkshopAutomationProfile = new WorkshopAutomationBuildingLaneStateDatabase(farm),
            WorkshopBaseRulesProvider = new WorkshopBaseRuleDatabase()
        };
        return output;
    }
}