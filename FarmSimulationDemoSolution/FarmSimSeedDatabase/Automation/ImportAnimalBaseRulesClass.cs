namespace FarmSimSeedDatabase.Automation;
public static class ImportAnimalBaseRulesClass
{
    public static async Task ImportAnimalsAsync()
    {
        BasicList<AnimalBaseRuleDocument> list = [];
        IDocumentImporter<AnimalBaseRuleDocument> db = new AnimalBaseRuleDatabase();
        AnimalBaseRuleDocument document = new()
        {
            Rules = GetCountryAnimals(),
            Theme = BuiltInThemesClass.Country
        };
        list.Add(document);
        document = new()
        {
            Rules = GetTropicalAnimals(),
            Theme = BuiltInThemesClass.Tropical
        };
        list.Add(document);
        await db.ImportAsync(list);
    }
    private static BasicList<AnimalBaseRuleModel> GetCountryAnimals()
    {
        BasicList<AnimalBaseRuleModel> output = [];
        AnimalBaseRuleModel rule = new()
        {
            AnimalName = CountryAnimalListClass.Cow,
            StartingQueueCount = 90
        };
        output.Add(rule);
        rule = new()
        {
            AnimalName = CountryAnimalListClass.Chicken,
            StartingQueueCount = 45
        };
        output.Add(rule);
        rule = new()
        {
            AnimalName = CountryAnimalListClass.Goat,
            StartingQueueCount = 60
        };
        output.Add(rule);
        rule = new()
        {
            AnimalName = CountryAnimalListClass.Sheep,
            StartingQueueCount = 12
        };
        output.Add(rule);
        return output;
    }
    private static BasicList<AnimalBaseRuleModel> GetTropicalAnimals()
    {
        BasicList<AnimalBaseRuleModel> output = [];
        AnimalBaseRuleModel rule = new()
        {
            AnimalName = TropicalAnimalListClass.Dolphin,
            StartingQueueCount = 150
        };
        output.Add(rule);
        rule = new()
        {
            AnimalName = TropicalAnimalListClass.Chicken,
            StartingQueueCount = 45
        };
        output.Add(rule);
        rule = new()
        {
            AnimalName = TropicalAnimalListClass.Boar,
            StartingQueueCount = 30
        };
        output.Add(rule);
        return output;
    }
}