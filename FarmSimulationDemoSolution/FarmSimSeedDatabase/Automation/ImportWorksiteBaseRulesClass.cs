namespace FarmSimSeedDatabase.Automation;
public static class ImportWorksiteBaseRulesClass
{
    public static async Task ImportWorksitesAsync()
    {
        BasicList<WorksiteBaseRuleDocument> list = [];
        IDocumentImporter<WorksiteBaseRuleDocument> db = new WorksiteBaseRuleDatabase();
        WorksiteBaseRuleDocument document = new()
        {
            Rules = GetCountryWorksites(),
            Theme = BuiltInThemesClass.Country
        };
        list.Add(document);
        document = new()
        {
            Rules = GetTropicalWorksites(),
            Theme = BuiltInThemesClass.Tropical
        };
        list.Add(document);
        await db.ImportAsync(list);
    }
    private static BasicList<WorksiteBaseRuleModel> GetCountryWorksites()
    {
        BasicList<WorksiteBaseRuleModel> output = [];
        WorksiteBaseRuleModel rule = new()
        {
            Location = CountryWorksiteListClass.GrandmasGlade,
            StartingQueueCount = 18
        };
        output.Add(rule);
        rule = new()
        {
            Location = CountryWorksiteListClass.Pond,
            StartingQueueCount = 6
        };
        output.Add(rule);
        rule = new()
        {
            Location = CountryWorksiteListClass.Mines,
            StartingQueueCount = 12
        };
        output.Add(rule);
        return output;
    }
    private static BasicList<WorksiteBaseRuleModel> GetTropicalWorksites()
    {
        BasicList<WorksiteBaseRuleModel> output = [];
        WorksiteBaseRuleModel rule = new()
        {
            Location = TropicalWorksiteListClass.CorelReef,
            StartingQueueCount = 18
        };
        output.Add(rule);
        rule = new()
        {
            Location = TropicalWorksiteListClass.HotSprings,
            StartingQueueCount = 12
        };
        output.Add(rule);
        rule = new()
        {
            Location = TropicalWorksiteListClass.SmugglersCave,
            StartingQueueCount = 14
        };
        output.Add(rule);
        return output;
    }
}