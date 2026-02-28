namespace FarmSimSeedDatabase.Inventory;
public static class ImportInventoryStockClass
{
    private static CropProgressionPlanDatabase _cropProgression = null!;
    private static ProgressionProfileDatabase _levelProfile = null!;
    public static async Task ImportBeginningInventoryAmountsAsync()
    {
        BasicList<InventoryStockDocument> list = [];
        var farms = FarmHelperClass.GetAllBaselineFarms();
        _levelProfile = new();
        _cropProgression = new();
        foreach (var farm in farms)
        {
            list.Add(await GetBaselineInventoryAsync(farm));
        }
        farms = FarmHelperClass.GetAllCoinFarms();
        BasicList<CropRecipe> country;
        BasicList<CropRecipe> tropical;
        ICropRecipes first = new FarmSim.Content.Country.DataAccess.CropRecipeRepository();
        country = await first.GetCropsAsync();
        first = new FarmSim.Content.Tropical.DataAccess.CropRecipeRepository();
        tropical = await first.GetCropsAsync();
        foreach (var farm in farms)
        {
            if (farm.Theme == BuiltInThemesClass.Tropical)
            {
                list.Add(GetCoinInventory(farm, tropical));
            }
            else if (farm.Theme == BuiltInThemesClass.Country)
            {
                list.Add(GetCoinInventory(farm, country));
            }
            else
            {
                throw new CustomBasicException("Not Supported");
            }
        }
        IDocumentImporter<InventoryStockDocument> db = new InventoryStockDatabase();
        await db.ImportAsync(list);
    }
    private static InventoryStockDocument GetCoinInventory(FarmKey farm, BasicList<CropRecipe> recipes)
    {
        Dictionary<string, int> amounts = [];
        recipes.ForEach(recipe =>
        {
            amounts.Add(recipe.Item, 10);
        });
        //if i give extras, decide how many i get for the scenario.
        amounts.Add(CurrencyKeys.SpeedSeed, 10);
        amounts.Add(CurrencyKeys.FinishSingleWorksite, 3); //choose wisely when to use it.
        amounts.Add(CurrencyKeys.FinishSingleWorkshop, 3);
        amounts.Add(CurrencyKeys.FinishAllWorksites, 1);
        amounts.Add(CurrencyKeys.FinishAllWorkshops, 1);
        amounts.Add(CurrencyKeys.PowerGloveWorkshop, 5);
        amounts.Add(CurrencyKeys.PowerGloveWorksite, 5);
        return new()
        {
            Farm = farm,
            Baseline = amounts,
            Current = amounts
        };
    }
    private static async Task<InventoryStockDocument> GetBaselineInventoryAsync(FarmKey farm)
    {
        Dictionary<string, int> amounts = [];

        var p = await _levelProfile.GetProfileAsync(farm);
        int level = p.Level;
        CropProgressionPlanDocument crop = await _cropProgression.GetPlanAsync(farm);
        //var firsts = crop.UnlockRules.Where(x => level => x.LevelRequired)

        crop.UnlockRules.ForConditionalItems(x => level >= x.LevelRequired, rule =>
        {
            amounts.Add(rule.ItemName, 10);
        });

        //since i am getting serious about balance, should start out bare now.
        //amounts.Add(CurrencyKeys.Coin, 2000); //forced in manual mode to track down another bug

        //amounts.Add(CurrencyKeys.SpeedSeed, 40); //to get you up until you are able to use them.
        //amounts.Add(CurrencyKeys.PowerGloveWorkshop, 10);
        //amounts.Add(CurrencyKeys.PowerGloveWorksite, 2);
        //amounts.Add(CurrencyKeys.FinishSingleWorkshop, 4);
        //amounts.Add(CurrencyKeys.FinishSingleWorksite, 2);
        //amounts.Add(CurrencyKeys.FinishAllWorksites, 1);
        //amounts.Add(CurrencyKeys.FinishAllWorkshops, 2);
        //amounts.Add(CurrencyKeys.Chest, 200); //so i can test something.  will later take this out.
        return new()
        {
            Farm = farm,
            Current = amounts
        };
    }
}