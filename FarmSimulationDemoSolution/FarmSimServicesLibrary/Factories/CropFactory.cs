namespace FarmSimServicesLibrary.Factories;
public class CropFactory : ICropFactory, ICropAutomationFactory
{
    private static ICropRecipes GetRecipes(FarmKey farm)
    {
        ICropRecipes output;
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            output = new FarmSim.Content.Country.DataAccess.CropRecipeRepository();
        }
        else if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            output = new FarmSim.Content.Tropical.DataAccess.CropRecipeRepository();
        }
        else
        {
            throw new CustomBasicException("Not Supported");
        }
        return output;
    }
    CropServicesContext ICropFactory.GetCropServices(FarmKey farm)
    {
        ICropRecipes recipes = GetRecipes(farm);
        CropInstanceDatabase db = new(farm);
        CropServicesContext output = new()
        {
            CropRecipes = recipes,
            CropRepository = db,
            CropUpgradeTierRules = new CropUpgradeLevelDatabase()
        };
        return output;
    }
    CropAutomationServicesContext ICropAutomationFactory.GetCropServices(FarmKey farm)
    {
        ICropRecipes recipes = GetRecipes(farm);
        CropAutomationServicesContext output = new()
        {
            CropRecipes = recipes,
            CropAutomationProfile = new CropAutomationStateDatabase(farm),
            CropBaseRulesProvider = new CropBaseRuleDatabase()
        };
        return output;
    }
}