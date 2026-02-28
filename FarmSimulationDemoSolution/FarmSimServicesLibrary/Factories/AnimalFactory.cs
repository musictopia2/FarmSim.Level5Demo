namespace FarmSimServicesLibrary.Factories;
public class AnimalFactory : IAnimalFactory, IAnimalAutomationFactory
{
    private static IAnimalRecipes GetRecipes(FarmKey farm)
    {
        IAnimalRecipes output;
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            output = new FarmSim.Content.Country.DataAccess.AnimalRecipeRepository();
        }
        else if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            output = new FarmSim.Content.Tropical.DataAccess.AnimalRecipeRepository();
        }
        else
        {
            throw new CustomBasicException("Not Supported");
        }
        return output;
    }
    AnimalServicesContext IAnimalFactory.GetAnimalServices(FarmKey farm)
    {
        IAnimalRecipes recipes = GetRecipes(farm);
        AnimalInstanceDatabase instance = new(farm);
        AnimalServicesContext output = new()
        {
            AnimalRecipes = recipes,
            AnimalRepository = instance,
            AnimalUpgradeTierRule = new AnimalUpgradeLevelDatabase()
        };
        return output;
    }
    AnimalAutomationServicesContext IAnimalAutomationFactory.GetAnimalServices(FarmKey farm)
    {
        IAnimalRecipes recipes = GetRecipes(farm);
        AnimalAutomationServicesContext output = new()
        {
            AnimalRecipes = recipes,
            AnimalAutomationProfile = new AnimalAutomationStateDatabase(farm),
            AnimalBaseRulesProvider = new AnimalBaseRuleDatabase()
        };
        return output;
    }
}