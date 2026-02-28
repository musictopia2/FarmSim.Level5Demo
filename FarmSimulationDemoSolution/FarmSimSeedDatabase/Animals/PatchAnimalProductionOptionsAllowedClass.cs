namespace FarmSimSeedDatabase.Animals;

internal static class PatchAnimalProductionOptionsAllowedClass
{
    private static AnimalProgressionPlanDatabase _animalProgression = null!;
    private static ProgressionProfileDatabase _levelProfile = null!;
    private static BasicList<AnimalRecipe> _tropicalRecipes = [];
    private static BasicList<AnimalRecipe> _countryRecipes = [];

    public static async Task PatchAnimalsAsync()
    {
        _animalProgression = new();
        _levelProfile = new();

        // Load recipes once (needed for coin farms)
        IAnimalRecipes repo = new FarmSim.Content.Country.DataAccess.AnimalRecipeRepository();
        _countryRecipes = await repo.GetAnimalsAsync();

        repo = new FarmSim.Content.Tropical.DataAccess.AnimalRecipeRepository();
        _tropicalRecipes = await repo.GetAnimalsAsync();

        AnimalInstanceDatabase db = new();
        var docs = await db.LoadAllAsync();

        foreach (var doc in docs)
        {
            var farm = doc.Farm;
            if (farm.IsCoin)
            {
                await PatchCoinFarmAsync(doc, farm);
            }
            else
            {
                await PatchBaselineFarmAsync(doc, farm);
            }
        }

        await ((IDocumentImporter<AnimalInstanceDocument>)db).ImportAsync(docs);
    }

    private static async Task PatchBaselineFarmAsync(AnimalInstanceDocument doc, FarmKey farm)
    {
        var animalPlan = await _animalProgression.GetPlanAsync(farm);
        var profile = await _levelProfile.GetProfileAsync(farm);
        int level = profile.Level;

        foreach (var animal in doc.Animals)
        {
            int unlockedByRules =
                animalPlan.UnlockRules.Count(x =>
                    x.LevelRequired <= level &&
                    x.ItemName == animal.Name);

            animal.ProductionOptionsAllowed = unlockedByRules + 1;
        }
    }

    private static async Task PatchCoinFarmAsync(AnimalInstanceDocument doc, FarmKey farm)
    {
        // Coin farms: full options for the recipe, and ignore level/unlock rules.
        InstantUnlimitedInstanceDatabase unlimitedDb = new();
        var unlockedUnlimited = await unlimitedDb.GetUnlockedItems(farm);

        var recipes = GetRecipesForFarmTheme(farm);

        // Build a lookup for quick access
        var recipeLookup = recipes.ToDictionary(x => x.Animal, x => x);

        foreach (var animal in doc.Animals)
        {
            // If a recipe doesn't exist (content pack changed), don't crash the patch
            if (!recipeLookup.TryGetValue(animal.Name, out var recipe))
            {
                continue;
            }

            if (recipe.Options.Count == 0)
            {
                // Keep existing value; don't crash
                continue;
            }

            var firstOption = recipe.Options[0];

            // If this animal’s first output is instant-unlimited, then in your coin farm importer
            // it would not exist at all. If it *does* exist (older save), safest is to force 0
            // or keep existing. I recommend forcing 0 so it becomes inert.
            if (unlockedUnlimited.Any(x => x.Name == firstOption.Output.Item))
            {
                animal.ProductionOptionsAllowed = 0;
                continue;
            }

            animal.ProductionOptionsAllowed = recipe.Options.Count;
        }
    }

    private static BasicList<AnimalRecipe> GetRecipesForFarmTheme(FarmKey farm)
    {
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            return _countryRecipes;
        }

        if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            return _tropicalRecipes;
        }

        throw new CustomBasicException($"Not Supported Theme '{farm.Theme}'.");
    }

    //private static bool IsCoinFarm(FarmKey farm)
    //{
    //    // Prefer your canonical helper if it exists.
    //    // If you already have something like FarmHelperClass.IsCoinFarm(farm), use that instead.
    //    return FarmHelperClass.GetAllCoinFarms().Any(x => x == farm);
    //}
}
