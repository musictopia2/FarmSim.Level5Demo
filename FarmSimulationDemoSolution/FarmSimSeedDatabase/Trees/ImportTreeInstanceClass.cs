namespace FarmSimSeedDatabase.Trees;
public static class ImportTreeInstanceClass
{
    private static ICatalogDataSource _catalogOfferDatabase = null!;
    private static ProgressionProfileDatabase _levelProfile = null!;
    public static async Task ImportTreesAsync()
    {
        _catalogOfferDatabase = new CatalogOfferDatabase();
        _levelProfile = new();
        BasicList<TreeInstanceDocument> list = [];
        var farms = FarmHelperClass.GetAllBaselineFarms();
        BasicList<TreeRecipe> country;
        BasicList<TreeRecipe> tropical;
        ITreeRecipes first = new FarmSim.Content.Country.DataAccess.TreeRecipeRepository();
        country = await first.GetTreesAsync();
        first = new FarmSim.Content.Tropical.DataAccess.TreeRecipeRepository();
        tropical = await first.GetTreesAsync();
        foreach (var farm in farms)
        {
            if (farm.Theme == BuiltInThemesClass.Country)
            {
                list.Add(await CreateBaselineInstanceAsync(farm, country));
            }
            else if (farm.Theme == BuiltInThemesClass.Tropical)
            {
                list.Add(await CreateBaselineInstanceAsync(farm, tropical));
            }
            else
            {
                throw new CustomBasicException("Not Supported");
            }
        }
        farms = FarmHelperClass.GetAllCoinFarms();
        foreach (var farm in farms)
        {
            if (farm.Theme == BuiltInThemesClass.Country)
            {
                list.Add(await CreateCoinInstanceAsync(farm, country));
            }
            else if (farm.Theme == BuiltInThemesClass.Tropical)
            {
                list.Add(await CreateCoinInstanceAsync(farm, tropical));
            }
            else
            {
                throw new CustomBasicException("Not Supported");
            }
        }
        IDocumentImporter<TreeInstanceDocument> db = new TreeInstanceDatabase();
        await db.ImportAsync(list);
    }
    private static async Task<TreeInstanceDocument> CreateCoinInstanceAsync(FarmKey farm, BasicList<TreeRecipe> recipes)
    {
        InstantUnlimitedInstanceDatabase db = new();
        var list = await db.GetUnlockedItems(farm);

        BasicList<TreeAutoResumeModel> trees = [];
        //will allow 3 trees for this.
        recipes.ForEach(recipe =>
        {
            if (list.Any(x => x.Name == recipe.Item) == false)
            {
                3.Times(x =>
                {
                    trees.Add(new()
                    {
                        TreeName = recipe.TreeName,
                        Unlocked = true
                    });
                });
            }
        });
        return new TreeInstanceDocument
        {
            Farm = farm,
            Trees = trees
        };
    }


    private static async Task<TreeInstanceDocument> CreateBaselineInstanceAsync(FarmKey farm, BasicList<TreeRecipe> recipes)
    {
        InstantUnlimitedInstanceDatabase db = new();
        var list = await db.GetUnlockedItems(farm);
        



        BasicList<TreeAutoResumeModel> trees = [];
        var plan = await _catalogOfferDatabase.GetCatalogAsync(farm, EnumCatalogCategory.Tree);
        //var treelPlan = await _treeProgression.GetPlanAsync(farm);
        var profile = await _levelProfile.GetProfileAsync(farm);
        int level = profile.Level;
        bool suppressed = false;
        foreach (var item in plan)
        {
            bool unlocked = level >= item.LevelRequired;
            if (item.Costs.Count > 0)
            {
                unlocked = false; //you have to pay for it first.
            }

            var recipe = recipes.Single(x => x.TreeName == item.TargetName);

            if (list.Any(x => x.Name == recipe.Item))
            {
                suppressed = true;
                //unlocked = false; //must be false because you are receiving from another source.
            }
            trees.Add(new()
            {
                TreeName = item.TargetName,
                Unlocked = unlocked,
                IsSuppressed = suppressed
            });
        }
        return new TreeInstanceDocument
        {
            Farm = farm,
            Trees = trees
        };
    }
}