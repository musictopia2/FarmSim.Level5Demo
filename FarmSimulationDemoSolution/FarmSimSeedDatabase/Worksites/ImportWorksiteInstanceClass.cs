namespace FarmSimSeedDatabase.Worksites;
public static class ImportWorksiteInstanceClass
{
    private static ICatalogDataSource _catalogOfferDatabase = null!;
    private static ProgressionProfileDatabase _levelProfile = null!;
    public static async Task ImportWorksitesAsync()
    {
        _catalogOfferDatabase = new CatalogOfferDatabase();
        _levelProfile = new();
        BasicList<WorksiteInstanceDocument> list = [];
        var farms = FarmHelperClass.GetAllBaselineFarms();
        foreach (var farm in farms)
        {
            list.Add(await CreateBaseInstanceAsync(farm));
        }

        farms = FarmHelperClass.GetAllCoinFarms();
        BasicList<WorksiteRecipe> country;
        BasicList<WorksiteRecipe> tropical;
        IWorksiteRecipes first = new FarmSim.Content.Country.DataAccess.WorksiteRecipeRepository();
        country = await first.GetWorksitesAsync();
        first = new FarmSim.Content.Tropical.DataAccess.WorksiteRecipeRepository();
        tropical = await first.GetWorksitesAsync();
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
        IDocumentImporter<WorksiteInstanceDocument> db = new WorksiteInstanceDatabase();
        await db.ImportAsync(list);
    }
    private static async Task<WorksiteInstanceDocument> CreateCoinInstanceAsync(FarmKey farm, BasicList<WorksiteRecipe> recipes)
    {
        BasicList<WorksiteAutoResumeModel> worksites = [];
        var locations = recipes
            .Select(r => r.Location)
            .Distinct()
            .ToBasicList();
        if (locations.Count == 0)
        {
            throw new CustomBasicException(
                $"No worksite locations found for Theme='{farm.Theme}' ProfileId='{farm.ProfileId}'.");
        }
        foreach (var location in locations)
        {
            worksites.Add(new WorksiteAutoResumeModel
            {
                Name = location
            });
        }
        return new WorksiteInstanceDocument
        {
            Farm = farm,
            Worksites = worksites
        };
    }
    private static async Task<WorksiteInstanceDocument> CreateBaseInstanceAsync(FarmKey farm)
    {
        BasicList<WorksiteAutoResumeModel> worksites = [];
        var plan = await _catalogOfferDatabase.GetCatalogAsync(farm, EnumCatalogCategory.Worksite);
        var profile = await _levelProfile.GetProfileAsync(farm);
        int level = profile.Level;
        foreach (var item in plan)
        {
            bool unlocked = level >= item.LevelRequired;
            worksites.Add(new()
            {
                Name = item.TargetName,
                Unlocked = unlocked
            });
        }
        return new WorksiteInstanceDocument
        {
            Farm = farm,
            Worksites = worksites
        };
    }
}