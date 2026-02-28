namespace FarmSimSeedDatabase.Workshops;
internal static class ImportWorkshopInstanceClass
{
    private static WorkshopProgressionPlanDatabase _workshopProgression = null!;
    private static ICatalogDataSource _catalogdb = null!;
    private static ProgressionProfileDatabase _levelProfile = null!;
    private static BasicList<WorkshopRecipe> _countryRecipes = [];
    private static BasicList<WorkshopRecipe> _tropicalRecipes = [];
    public static async Task ImportWorkshopsAsync()
    {
        _catalogdb = new CatalogOfferDatabase();
        IWorkshopRecipes firsts;
        firsts = new FarmSim.Content.Country.DataAccess.WorkshopRecipeRepository();
        _countryRecipes = await firsts.GetWorkshopRecipesAsync();
        firsts = new FarmSim.Content.Tropical.DataAccess.WorkshopRecipeRepository();
        _tropicalRecipes = await firsts.GetWorkshopRecipesAsync();

        _workshopProgression = new();
        _levelProfile = new();
        BasicList<WorkshopInstanceDocument> list = [];
        var farms = FarmHelperClass.GetAllBaselineFarms();
        foreach (var farm in farms)
        {
            list.Add(await CreateBaselineInstanceAsync(farm));
        }
        farms = FarmHelperClass.GetAllCoinFarms();
        foreach (var farm in farms)
        {
            list.Add(CreateCoinInstance(farm));
        }
        IDocumentImporter<WorkshopInstanceDocument> db = new WorkshopInstanceDatabase();
        await db.ImportAsync(list);
    }
    private static WorkshopInstanceDocument CreateCoinInstance(FarmKey farm)
    {
        BasicList<WorkshopAutoResumeModel> workshops = [];

        BasicList<WorkshopRecipe> recipes;
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            recipes = _countryRecipes;
        }
        else if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            recipes = _tropicalRecipes;
        }
        else
        {
            throw new CustomBasicException("Not Supported");
        }
        var buildings = recipes
            .Select(r => r.BuildingName)
            .Distinct()
            .ToBasicList();
        if (buildings.Count == 0)
        {
            throw new CustomBasicException(
                $"No workshop buildings found for Theme='{farm.Theme}' ProfileId='{farm.ProfileId}'.");
        }
        foreach (var building in buildings)
        {
            2.Times(_ =>
            {
                WorkshopAutoResumeModel temp = new()
                {
                    Capacity = 9,
                    Name = building,
                    Unlocked = true
                };
                BasicList<string> others = recipes.Where(x => x.BuildingName == building).Select(x => x.Item).ToBasicList();
                temp.SupportedItems.UnlockSeveralItems(others);
                

                workshops.Add(temp);
            });
        }
        return new()
        {
            Farm = farm,
            Workshops = workshops
        };
    }
    private static async Task<WorkshopInstanceDocument> CreateBaselineInstanceAsync(FarmKey farm)
    {
        BasicList<WorkshopAutoResumeModel> workshops = [];
        var workshopPlan = await _workshopProgression.GetPlanAsync(farm);
        var profile = await _levelProfile.GetProfileAsync(farm);
        int level = profile.Level;
        var catalogList = await _catalogdb.GetCatalogAsync(farm, EnumCatalogCategory.Workshop);
        WorkshopCapacityUpgradePlanDatabase capacityDb = new();
        BasicList<WorkshopCapacityUpgradePlanDocument> upgrades = await capacityDb.GetUpgradesAsync(farm);

        BasicList<WorkshopRecipe> recipes;
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            recipes = _countryRecipes;
        }
        else if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            recipes = _tropicalRecipes;
        }
        else
        {
            throw new CustomBasicException("Not Supported");
        }
        foreach (var catalog in catalogList)
        {
            WorkshopCapacityUpgradePlanDocument currentPlan = upgrades.Single(x => x.WorkshopName == catalog.TargetName);
            //needs this for some things.
            bool unlocked;
            if (catalog.LevelRequired > level || catalog.Costs.Count > 0)
            {
                unlocked = false;
            }
            else
            {
                unlocked = true;
            }
            WorkshopAutoResumeModel workshop = new()
            {
                Name = catalog.TargetName,
                Capacity = GetStartingWorkshopCapacity(currentPlan),
                Unlocked = unlocked
            };
            workshops.Add(workshop);
        }
        foreach (var workshop in workshops)
        {
            var temps = recipes.Where(x => x.BuildingName == workshop.Name).ToBasicList();
            foreach (var item in temps)
            {
                var rule = workshopPlan.UnlockRules.Single(x => x.ItemName == item.Item);
                bool unlocked = profile.Level >= rule.LevelRequired;
                UnlockModel fins = new()
                {
                    Name = item.Item,
                    Unlocked = unlocked
                };
                workshop.SupportedItems.Add(fins);
            }
        }
        workshops.AssignSharedIdsByGroupIndex(farm, w => w.Name);
        return new()
        {
            Farm = farm,
            Workshops = workshops
        };
    }
    private static int GetStartingWorkshopCapacity(
         WorkshopCapacityUpgradePlanDocument plan,
         int freeTierCount = 2)
    {
        if (plan.Upgrades == null || plan.Upgrades.Count == 0)
        {
            throw new CustomBasicException($"No upgrade tiers for workshop '{plan.WorkshopName}'.");
        }
        // last free tier index (0-based list)
        int index = freeTierCount - 1;
        if (index < 0)
        {
            // if you ever set freeTierCount=0, start at first tier
            index = 0;
        }
        if (index >= plan.Upgrades.Count)
        {
            throw new CustomBasicException(
                $"Workshop '{plan.WorkshopName}' has only {plan.Upgrades.Count} tiers; " +
                $"cannot use freeTierCount={freeTierCount}.");
        }
        int capacity = plan.Upgrades[index].Size;
        if (capacity <= 0)
        {
            throw new CustomBasicException(
                $"Workshop '{plan.WorkshopName}' invalid starting capacity={capacity} from tier[{index}].");
        }
        return capacity;
    }
}