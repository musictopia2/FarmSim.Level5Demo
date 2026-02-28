namespace FarmSimServicesLibrary.Factories;
public class TreeFactory : ITreeFactory, ITreeAutomationFactory
{
    TreeServicesContext ITreeFactory.GetTreeServices(FarmKey farm)
    {
        ITreeRecipes recipes = GetRecipes(farm);
        
        TreeInstanceDatabase instance = new(farm);
        TreeServicesContext output = new()
        {
            TreeRecipes = recipes,
            TreeRepository = instance,
            TreesCollecting = new DefaultTreesCollected(),
            UpgradeTierRules = new TreeUpgradeLevelDatabase()
        };
        return output;
    }
    private static ITreeRecipes GetRecipes(FarmKey farm)
    {
        ITreeRecipes output;
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            output = new FarmSim.Content.Country.DataAccess.TreeRecipeRepository();
        }
        else if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            output = new FarmSim.Content.Tropical.DataAccess.TreeRecipeRepository();
        }
        else
        {
            throw new CustomBasicException("Not Supported");
        }
        return output;
    }
    TreeAutomationServicesContext ITreeAutomationFactory.GetTreeServices(FarmKey farm)
    {
        ITreeRecipes recipes = GetRecipes(farm);
        TreeAutomationServicesContext output = new()
        {
            TreeRecipes = recipes,
            TreeBaseRulesProvider = new TreeBaseRuleDatabase(),
            TreesCollecting = new DefaultTreesCollected(),
            Profile = new TreeAutomationTreeStateDatabase(farm)
        };
        return output;
    }
}