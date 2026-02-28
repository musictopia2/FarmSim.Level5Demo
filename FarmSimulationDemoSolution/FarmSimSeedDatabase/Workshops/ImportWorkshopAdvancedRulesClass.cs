namespace FarmSimSeedDatabase.Workshops;
public static class ImportWorkshopAdvancedRulesClass
{
    public static async Task ImportWorkshopsAsync()
    {
        BasicList<WorkshopAdvancedUpgradeRuleDocument> list = [];
        list.AddRange(GetCountryRules());
        list.AddRange(GetTropicalRules());
        IDocumentImporter<WorkshopAdvancedUpgradeRuleDocument> db = new WorkshopAdvancedUpgradeRuleDatabase();
        await db.ImportAsync(list);
    }
    private static BasicList<WorkshopAdvancedUpgradeRuleDocument> GetCountryRules()
    {
        BasicList<WorkshopAdvancedUpgradeRuleDocument> output = [];
        BasicList<int> levels =
            [
                24, 27, 30, 33, 36
            ];
        output.Add(new()
        {
            BuildingName = CountryWorkshopList.Windmill,
            Theme = BuiltInThemesClass.Country,
            TierLevelRequired = levels
        });
        levels =
            [
                25, 28, 31, 34, 37
            ];
        output.Add(new()
        {
            BuildingName = CountryWorkshopList.PastryOven,
            Theme = BuiltInThemesClass.Country,
            TierLevelRequired = levels
        });
        levels =
            [
                26, 29, 32, 35, 38
            ];
        output.Add(new()
        {
            BuildingName = CountryWorkshopList.Dairy,
            Theme = BuiltInThemesClass.Country,
            TierLevelRequired = levels
        });
        levels =
            [
                27, 30, 33, 36, 39
            ];
        //needs 35 levels now.
        output.Add(new()
        {
            BuildingName = CountryWorkshopList.StovetopOven,
            Theme = BuiltInThemesClass.Country,
            TierLevelRequired = levels
        });
        levels =
            [
                28, 31, 34, 37, 40
            ];
        output.Add(new()
        {
            BuildingName = CountryWorkshopList.Loom,
            Theme = BuiltInThemesClass.Country,
            TierLevelRequired = levels
        });
        return output;
    }
    private static BasicList<WorkshopAdvancedUpgradeRuleDocument> GetTropicalRules()
    {
        BasicList<WorkshopAdvancedUpgradeRuleDocument> output = [];
        BasicList<int> levels =
            [
                24, 27, 30, 33, 36
            ];
        output.Add(new()
        {
            BuildingName = TropicalWorkshopList.HuluHit,
            Theme = BuiltInThemesClass.Tropical,
            TierLevelRequired = levels
        });
        levels =
            [
                25, 28, 31, 34, 37
            ];
        output.Add(new()
        {
            BuildingName = TropicalWorkshopList.SushiStand,
            Theme = BuiltInThemesClass.Tropical,
            TierLevelRequired = levels
        });
        levels =
            [
                26, 29, 32, 35, 38
            ];
        output.Add(new()
        {
            BuildingName = TropicalWorkshopList.Grill,
            Theme = BuiltInThemesClass.Tropical,
            TierLevelRequired = levels
        });


        levels =
            [
                27, 30, 33, 36, 39
            ];
        output.Add(new()
        {
            BuildingName = TropicalWorkshopList.ArtisanWorkshop,
            Theme = BuiltInThemesClass.Tropical,
            TierLevelRequired = levels
        });

        levels =
            [
                28, 31, 34, 37, 40
            ];
        output.Add(new()
        {
            BuildingName = TropicalWorkshopList.BeachfrontKitchen,
            Theme = BuiltInThemesClass.Tropical,
            TierLevelRequired = levels
        });
        return output;
    }
}