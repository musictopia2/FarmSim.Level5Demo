namespace FarmSimSeedDatabase.Animals;
public static class ImportAnimalLevelClass
{
    public static async Task ImportAnimalsAsync()
    {
        BasicList<AnimalUpgradeLevelDocument> list = [];

        var farms = FarmHelperClass.GetAllCompleteFarms();
        foreach (var farm in farms)
        {
            BasicList<AnimalUpgradeTierRule> rules;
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
        IDocumentImporter<AnimalUpgradeLevelDocument> db = new AnimalUpgradeLevelDatabase();
        await db.ImportAsync(list);
    }
    private static BasicList<AnimalUpgradeTierRule> GetCountryRules()
    {
        BasicList<AnimalUpgradeTierRule> output = [];
        BasicList<int> levels =
            [
                30, 33, 36
            ];

        AnimalUpgradeTierRule rule = new()
        {
            AnimalName = CountryAnimalListClass.Cow,
            TierLevels = levels
        };
        output.Add(rule);


        levels =
           [
               33, 36, 39
           ];
        rule = new()
        {
            AnimalName = CountryAnimalListClass.Chicken,
            TierLevels = levels
        };
        output.Add(rule);

        levels =
            [
                35, 38, 41
            ];
        rule = new()
        {
            AnimalName = CountryAnimalListClass.Goat,
            TierLevels = levels
        };
        output.Add(rule);

        levels =
            [
                40, 43, 46
            ];
        rule = new()
        {
            AnimalName = CountryAnimalListClass.Sheep,
            TierLevels = levels,
        };
        output.Add(rule);
        return output;
    }
    private static BasicList<AnimalUpgradeTierRule> GetTropicalRules()
    {
        BasicList<AnimalUpgradeTierRule> output = [];
        BasicList<int> levels =
            [
                30, 33, 36
            ];

        AnimalUpgradeTierRule rule = new()
        {
            AnimalName = TropicalAnimalListClass.Dolphin,
            TierLevels = levels
        };
        output.Add(rule);

        levels =
            [
                35, 38, 41
            ];
        rule = new()
        {
            AnimalName = TropicalAnimalListClass.Chicken,
            TierLevels = levels
        };
        output.Add(rule);

        levels =
            [
                38, 41, 44
            ];
        rule = new()
        {
            AnimalName = TropicalAnimalListClass.Boar,
            TierLevels = levels,
        };
        output.Add(rule);
        return output;
    }
}
