namespace FarmSimSeedDatabase.Crops;
public static class ImportCropLevelClass
{
    public static async Task ImportCropsAsync()
    {
        BasicList<CropUpgradeLevelDocument> list = [];

        var farms = FarmHelperClass.GetAllCompleteFarms();
        foreach (var farm in farms)
        {
            BasicList<CropUpgradeTierRule> rules;
            if (farm.Theme == BuiltInThemesClass.Country)
            {
                rules = GetCountryRules();
            }
            else if (farm.Theme == BuiltInThemesClass.Tropical)
            {
                rules = GetTropicalRules();
            }
            else
            {
                throw new CustomBasicException("Not Supported");
            }
            list.Add(new()
            {
                Farm = farm,
                Rules = rules
            });
        }
        IDocumentImporter<CropUpgradeLevelDocument> db = new CropUpgradeLevelDatabase();
        await db.ImportAsync(list);
    }
    private static BasicList<CropUpgradeTierRule> GetCountryRules()
    {
        BasicList<CropUpgradeTierRule> output = [];
        BasicList<int> levels =
           [
               27, 30, 33
           ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = CountryItemList.Wheat,
            TierLevels = levels,
        });
        levels =
            [
                28, 31, 34
            ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = CountryItemList.Corn,
            TierLevels = levels,
        });
        levels =
            [
                30, 33, 33
            ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = CountryItemList.Carrot,
            TierLevels = levels,
        });
        levels =
            [
                35, 38, 41
            ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = CountryItemList.Strawberry,
            TierLevels = levels,
        });
        levels =
            [
                36, 39, 42
            ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = CountryItemList.Tomato,
            TierLevels = levels,
        });
        levels =
            [
                39, 42, 45
            ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = CountryItemList.HoneyComb,
            TierLevels = levels,
        });

        return output;
    }
    private static BasicList<CropUpgradeTierRule> GetTropicalRules()
    {
        BasicList<CropUpgradeTierRule> output = [];
        BasicList<int> levels =
           [
               27, 30, 33
           ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = TropicalItemList.Pineapple,
            TierLevels = levels,
        });
        levels =
            [
                29, 32, 35
            ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = TropicalItemList.Rice,
            TierLevels = levels,
        });
        levels =
            [
                32, 35, 38
            ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = TropicalItemList.Orchid,
            TierLevels = levels,
        });
        levels =
            [
                36, 39, 42
            ];
        output.Add(new CropUpgradeTierRule
        {
            CropName = TropicalItemList.Tapioca,
            TierLevels = levels,
        });
        return output;
    }
}