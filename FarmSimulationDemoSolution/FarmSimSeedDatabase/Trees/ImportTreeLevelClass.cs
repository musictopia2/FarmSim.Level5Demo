namespace FarmSimSeedDatabase.Trees;
public static class ImportTreeLevelClass
{
    public static async Task ImportTreesAsync()
    {
        BasicList<TreeUpgradeLevelDocument> list = [];
        var farms = FarmHelperClass.GetAllCompleteFarms();
        foreach (var farm in farms)
        {
            BasicList<TreeUpgradeTierRule> rules;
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
        IDocumentImporter<TreeUpgradeLevelDocument> db = new TreeUpgradeLevelDatabase();
        await db.ImportAsync(list);
    }
    private static BasicList<TreeUpgradeTierRule> GetCountryRules()
    {
        BasicList<TreeUpgradeTierRule> output = [];
        BasicList<int> levels =
            [
                27, 30, 33
            ];
        TreeUpgradeTierRule tree = new()
        {
            TreeName = CountryTreeListClass.Apple,
            TierLevels = levels,
        };
        output.Add(tree);
        levels =
            [
                35, 38, 41
            ];
        tree = new()
        {
            TreeName = CountryTreeListClass.Peach,
            TierLevels = levels,
        };
        output.Add(tree);
        return output;
    }
    private static BasicList<TreeUpgradeTierRule> GetTropicalRules()
    {
        BasicList<TreeUpgradeTierRule> output = [];
        BasicList<int> levels =
            [
                27, 30, 33
            ];
        TreeUpgradeTierRule tree = new()
        {
            TreeName = TropicalTreeListClass.Coconut,
            TierLevels = levels,
        };
        output.Add(tree);

        levels =
            [
                29, 32, 35
            ];
        tree = new()
        {
            TreeName = TropicalTreeListClass.Mango,
            TierLevels = levels,
        };
        output.Add(tree);

        levels =
            [
                30, 33, 36
            ];
        tree = new()
        {
            TreeName = TropicalTreeListClass.Lime,
            TierLevels = levels,
        };
        output.Add(tree);
        return output;
    }
}
