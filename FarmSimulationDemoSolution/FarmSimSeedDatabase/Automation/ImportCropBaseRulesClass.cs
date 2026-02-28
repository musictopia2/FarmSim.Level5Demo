namespace FarmSimSeedDatabase.Automation;
public static class ImportCropBaseRulesClass
{
    public static async Task ImportCropsAsync()
    {
        BasicList<CropBaseRuleDocument> list = [];
        IDocumentImporter<CropBaseRuleDocument> db = new CropBaseRuleDatabase();
        CropBaseRuleDocument document = new()
        {
            Rules = GetCountryCrops(),
            Theme = BuiltInThemesClass.Country
        };
        list.Add(document);
        document = new()
        {
            Rules = GetTropicalCrops(),
            Theme = BuiltInThemesClass.Tropical
        };
        list.Add(document);
        await db.ImportAsync(list);
    }
    private static BasicList<CropBaseRuleModel> GetCountryCrops()
    {
        BasicList<CropBaseRuleModel> output = [];
        CropBaseRuleModel rule = new()
        {
            CropName = CountryItemList.Wheat,
            StartingQueueCount = 150
        };
        output.Add(rule);
        rule = new()
        {
            CropName = CountryItemList.Corn,
            StartingQueueCount = 60
        };
        output.Add(rule);
        rule = new()
        {
            CropName = CountryItemList.Carrot,
            StartingQueueCount = 45
        };
        output.Add(rule);
        rule = new()
        {
            CropName = CountryItemList.Strawberry,
            StartingQueueCount = 24
        };
        output.Add(rule);
        rule = new()
        {
            CropName = CountryItemList.Tomato,
            StartingQueueCount = 36
        };
        output.Add(rule);
        rule = new()
        {
            CropName = CountryItemList.HoneyComb,
            StartingQueueCount = 30
        };
        output.Add(rule);
        return output;
    }
    private static BasicList<CropBaseRuleModel> GetTropicalCrops()
    {
        BasicList<CropBaseRuleModel> output = [];
        CropBaseRuleModel rule = new()
        {
            CropName = TropicalItemList.Pineapple,
            StartingQueueCount = 120
        };
        output.Add(rule);
        rule = new()
        {
            CropName = TropicalItemList.Rice,
            StartingQueueCount = 100
        };
        output.Add(rule);
        rule = new()
        {
            CropName = TropicalItemList.Orchid,
            StartingQueueCount = 45
        };
        output.Add(rule);
        rule = new()
        {
            CropName = TropicalItemList.SugarCane,
            StartingQueueCount = 33
        };
        output.Add(rule);
        rule = new()
        {
            CropName = TropicalItemList.Tapioca,
            StartingQueueCount = 33
        };
        output.Add(rule);
        return output;
    }
}
