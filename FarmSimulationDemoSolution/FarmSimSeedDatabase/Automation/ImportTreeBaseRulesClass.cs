namespace FarmSimSeedDatabase.Automation;
public static class ImportTreeBaseRulesClass
{
    public static async Task ImportTreesAsync()
    {
        BasicList<TreeBaseRuleDocument> list = [];
        IDocumentImporter<TreeBaseRuleDocument> db = new TreeBaseRuleDatabase();
        TreeBaseRuleDocument document = new()
        {
            Rules = GetCountryTrees(),
            Theme = BuiltInThemesClass.Country
        };
        list.Add(document);
        document = new()
        {
            Rules = GetTropicalTrees(),
            Theme = BuiltInThemesClass.Tropical
        };
        list.Add(document);
        await db.ImportAsync(list);
    }
    private static BasicList<TreeBaseRuleModel> GetCountryTrees()
    {
        BasicList<TreeBaseRuleModel> output = [];
        TreeBaseRuleModel rule = new()
        {
            TreeName = CountryTreeListClass.Apple,
            StartingQueueCount = 150
        };
        output.Add(rule);
        rule = new()
        {
            TreeName = CountryTreeListClass.Peach,
            StartingQueueCount = 10,
        };
        output.Add(rule);
        return output;
    }
    private static BasicList<TreeBaseRuleModel> GetTropicalTrees()
    {
        BasicList<TreeBaseRuleModel> output = [];
        TreeBaseRuleModel rule = new()
        {
            TreeName = TropicalTreeListClass.Coconut,
            StartingQueueCount = 30
        };
        output.Add(rule);
        rule = new()
        {
            TreeName = TropicalTreeListClass.Mango,
            StartingQueueCount = 20
        };
        output.Add(rule);
        rule = new()
        {
            TreeName = TropicalTreeListClass.Lime,
            StartingQueueCount = 10
        };
        output.Add(rule);
        return output;
    }
}