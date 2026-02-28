namespace FarmSimSeedDatabase.Animals;
public static class ImportAnimalInstanceClass
{
    private static AnimalProgressionPlanDatabase _animalProgression = null!;
    private static ICatalogDataSource _catalogOfferDatabase = null!;
    private static ProgressionProfileDatabase _levelProfile = null!;
    private static BasicList<AnimalRecipe> _tropicalRecipes = [];
    private static BasicList<AnimalRecipe> _countryRecipes = [];
    public static async Task ImportAnimalsAsync()
    {
        _animalProgression = new();
        _catalogOfferDatabase = new CatalogOfferDatabase();
        _levelProfile = new();
        IAnimalRecipes firsts = new FarmSim.Content.Country.DataAccess.AnimalRecipeRepository();
        _countryRecipes = await firsts.GetAnimalsAsync();
        firsts = new FarmSim.Content.Tropical.DataAccess.AnimalRecipeRepository();
        _tropicalRecipes = await firsts.GetAnimalsAsync();
        BasicList<AnimalInstanceDocument> docs = [];

        // Main
        foreach (var farm in FarmHelperClass.GetAllBaselineFarms())
        {
            docs.Add(await CreateBaselineInstanceAsync(farm));
        }

        // Alternative
        foreach (var farm in FarmHelperClass.GetAllCoinFarms())
        {
            docs.Add(await CreateCoinInstanceAsync(farm, animalsPerRecipe: 3));
        }

        IDocumentImporter<AnimalInstanceDocument> db = new AnimalInstanceDatabase();
        await db.ImportAsync(docs);
    }
    private static async Task<AnimalInstanceDocument> CreateBaselineInstanceAsync(FarmKey farm)
    {
        InstantUnlimitedInstanceDatabase db = new();
        var list = await db.GetUnlockedItems(farm);
        BasicList<AnimalAutoResumeModel> animals = [];
        var animalPlan = await _animalProgression.GetPlanAsync(farm);
        var current = await _catalogOfferDatabase.GetCatalogAsync(farm, EnumCatalogCategory.Animal);
        var profile = await _levelProfile.GetProfileAsync(farm);
        int level = profile.Level;
        BasicList<AnimalRecipe> recipes;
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
        foreach (var item in current)
        {
            bool unlocked = level >= item.LevelRequired;
            if (item.Costs.Count > 0)
            {
                unlocked = false; //you have to pay for it first.
            }
            var productionOptionsAllowed = animalPlan.UnlockRules.Count(x => x.LevelRequired <= level && x.ItemName == item.TargetName);
            productionOptionsAllowed += 1;
            EnumAnimalState state = EnumAnimalState.None;
            int ready = 0;
            var recipe = recipes.Single(x => x.Animal == item.TargetName);
            bool suppressed = false;
            if (list.Any(x => x.Name == recipe.Options.First().Output.Item))
            {
                suppressed = true;
            }

            if (unlocked)
            {

                state = EnumAnimalState.Collecting;

                ready = recipe.Options.First().Output.Amount;
            }
            animals.Add(new AnimalAutoResumeModel
            {
                Name = item.TargetName,
                Unlocked = unlocked,
                IsSuppressed = suppressed,
                State = state,
                ProductionOptionsAllowed = productionOptionsAllowed,
                OutputReady = ready
            });
        }
        return new AnimalInstanceDocument
        {
            Farm = farm,
            Animals = animals
        };
    }
    private static async Task<AnimalInstanceDocument> CreateCoinInstanceAsync(FarmKey farm, int animalsPerRecipe)
    {
        // If alt farm truly has no store, don’t touch catalog/level here.
        InstantUnlimitedInstanceDatabase unlimitedDb = new();
        var unlockedUnlimited = await unlimitedDb.GetUnlockedItems(farm);
        BasicList<AnimalRecipe> recipes;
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
        if (recipes.Count == 0)
        {
            throw new CustomBasicException($"No animal recipes found for Theme='{farm.Theme}'.");
        }
        BasicList<AnimalAutoResumeModel> animals = [];
        foreach (var recipe in recipes)
        {
            if (recipe.Options.Count == 0)
            {
                throw new CustomBasicException(
                    $"Animal recipe '{recipe.Animal}' has no production options.");
            }

            var firstOption = recipe.Options[0];

            // If output is instant-unlimited, skip this animal entirely
            if (unlockedUnlimited.Any(x => x.Name == firstOption.Output.Item))
            {
                continue;
            }

            animalsPerRecipe.Times(_ =>
            {
                animals.Add(new AnimalAutoResumeModel
                {
                    Name = recipe.Animal,
                    Unlocked = true,
                    State = EnumAnimalState.Collecting,
                    ProductionOptionsAllowed = recipe.Options.Count,
                    OutputReady = firstOption.Output.Amount
                });
            });
        }

        return new AnimalInstanceDocument
        {
            Farm = farm,
            Animals = animals
        };
    }


    
}