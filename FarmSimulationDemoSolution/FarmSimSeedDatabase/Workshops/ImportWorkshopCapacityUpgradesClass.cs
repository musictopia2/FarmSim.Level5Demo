namespace FarmSimSeedDatabase.Workshops;
public static class ImportWorkshopCapacityUpgradesClass
{
    // Base ladder for capacity sizes 3..9 (7 paid upgrades).
    // This is the "mid" cost curve before applying the workshop unlock weighting.

    private static readonly BasicList<int> _baseCostsByCapacity =
        [
            150, // to 3
            200, // to 4
            275, // to 5
            350, // to 6
            450, // to 7
            600, // to 8
            800  // to 9
        ];
    

    public static async Task ImportWorkshopsAsync()
    {
        var farms = FarmHelperClass.GetAllCompleteFarms();
        BasicList<WorkshopCapacityUpgradePlanDocument> list = [];

        BasicList<WorkshopRecipe> country;
        BasicList<WorkshopRecipe> tropical;

        IWorkshopRecipes repo = new FarmSim.Content.Country.DataAccess.WorkshopRecipeRepository();
        country = await repo.GetWorkshopRecipesAsync();

        repo = new FarmSim.Content.Tropical.DataAccess.WorkshopRecipeRepository();
        tropical = await repo.GetWorkshopRecipesAsync();

        foreach (var farm in farms)
        {
            // Unique building names for this theme
            BasicList<WorkshopRecipe> recipes =
                farm.Theme == BuiltInThemesClass.Country ? country :
                farm.Theme == BuiltInThemesClass.Tropical ? tropical :
                throw new CustomBasicException("Not Supported");

            var buildingNames = recipes
                .Select(r => r.BuildingName)
                .Where(name => string.IsNullOrWhiteSpace(name) == false)
                .Distinct()
                .ToBasicList();

            // Pull offers for this farm/theme so we can find the FREE unlock level
            // (and use that to weight capacity upgrade costs continuously)
            var offers = ImportWorkshopCatalogClass.GetWorkshopOffers(farm);

            // Map workshop -> free unlock level (earlier unlock => cheaper capacity upgrades)
            var unlockLevels = buildingNames.ToDictionary(
                name => name,
                name => GetFreeUnlockLevel(offers, name)
            );

            // Continuous scale is based on min/max unlock levels within this theme
            int minUnlock = unlockLevels.Values.Min();
            int maxUnlock = unlockLevels.Values.Max();

            foreach (var buildingName in buildingNames)
            {
                BasicList<UpgradeTier> upgrades = [];

                if (farm.IsBaseline)
                {
                    int unlockLevel = unlockLevels[buildingName];
                    upgrades = GetUpgrades(buildingName, unlockLevel, minUnlock, maxUnlock);
                    ValidateWorkshopCapacityTiers(upgrades, buildingName, farm);
                }

                list.Add(new WorkshopCapacityUpgradePlanDocument
                {
                    Farm = farm,
                    WorkshopName = buildingName,
                    Upgrades = upgrades
                });
            }
        }

        IDocumentImporter<WorkshopCapacityUpgradePlanDocument> db = new WorkshopCapacityUpgradePlanDatabase();
        await db.ImportAsync(list);
    }

    /// <summary>
    /// Capacity upgrades:
    /// - Size 1..2 are free
    /// - Size 3..9 are paid
    /// Costs are weighted continuously by workshop unlock level:
    /// earlier unlock => cheaper; later unlock => more expensive.
    /// </summary>
    private static BasicList<UpgradeTier> GetUpgrades(
        string workshopName,
        int unlockLevel,
        int minUnlockLevel,
        int maxUnlockLevel,
        int freeTierCount = 2,
        int maxCapacity = 9)
    {
        if (string.IsNullOrWhiteSpace(workshopName))
            throw new CustomBasicException("Must provide a workshop name.");

        BasicList<UpgradeTier> output = [];

        // Free tiers (sizes 1..2)
        for (int size = 1; size <= freeTierCount; size++)
        {
            output.Add(new UpgradeTier
            {
                Cost = FarmHelperClass.GetFreeCosts,
                Size = size
            });
        }

        // Normalize unlock level to [0..1]
        double t = 0;
        if (maxUnlockLevel > minUnlockLevel)
        {
            t = (unlockLevel - minUnlockLevel) / (double)(maxUnlockLevel - minUnlockLevel);
            if (t < 0) t = 0;
            if (t > 1) t = 1;
        }

        // SmoothStep curve gives:
        // - small differences early
        // - larger differences later
        double smooth = t * t * (3 - 2 * t);

        // Multiplier range (tweak these two numbers to tune spread)
        const double minMult = 0.85; // earliest workshops
        const double maxMult = 1.30; // latest workshops

        double mult = minMult + (maxMult - minMult) * smooth;

        // Paid upgrades for sizes 3..9
        int capacity = freeTierCount + 1; // starts at 3
        for (int i = 0; i < _baseCostsByCapacity.Count; i++)
        {
            int baseCost = _baseCostsByCapacity[i];
            int finalCost = RoundToNearest5((int)Math.Round(baseCost * mult));

            output.Add(new UpgradeTier
            {
                Cost = FarmHelperClass.GetCoinOnlyDictionary(finalCost),
                Size = capacity
            });

            capacity++;
        }

        // Safety: ensure we didn't exceed maxCapacity (in case config changes later)
        if (output.Count > maxCapacity)
        {
            output = output.Where(x => x.Size <= maxCapacity).ToBasicList();
        }

        return output;
    }

    /// <summary>
    /// Finds the "free owned workshop" unlock level.
    /// We treat the free offer as: costs empty AND Duration default/zero.
    /// If not found, return a high number so it weights as "late".
    /// </summary>
    private static int GetFreeUnlockLevel(BasicList<CatalogOfferModel> offers, string workshopName)
    {
        var free = offers
            .Where(o => o.Category == EnumCatalogCategory.Workshop)
            .Where(o => o.TargetName == workshopName)
            .Where(o => o.Costs == null || o.Costs.Count == 0)
            .Where(o => o.Duration == default) // rentals usually have Duration
            .OrderBy(o => o.LevelRequired)
            .FirstOrDefault();

        return free?.LevelRequired ?? 999;
    }

    private static int RoundToNearest5(int value) => ((value + 2) / 5) * 5;

    private static void ValidateWorkshopCapacityTiers(
        BasicList<UpgradeTier> tiers,
        string workshopName,
        FarmKey farm,
        int freeTierCount = 2,
        int maxCapacity = 9)
    {
        if (string.IsNullOrWhiteSpace(workshopName))
        {
            throw new CustomBasicException($"Workshop name blank for {farm}");
        }

        if (tiers == null || tiers.Count == 0)
        {
            throw new CustomBasicException($"Workshop capacity upgrades empty for {workshopName} ({farm})");
        }

        for (int i = 0; i < tiers.Count; i++)
        {
            var t = tiers[i];

            if (t.Size <= 0)
            {
                throw new CustomBasicException($"{workshopName} tier[{i}] invalid Size={t.Size} for {farm}");
            }

            if (t.Size != i + 1)
            {
                throw new CustomBasicException($"{workshopName} tier[{i}] must have a size of {i + 1}, not {t.Size}");
            }

            if (t.Size > maxCapacity)
            {
                throw new CustomBasicException(
                    $"{workshopName} tier[{i}] Size={t.Size} exceeds max {maxCapacity} for {farm}");
            }

            bool shouldBeFree = i < freeTierCount;

            if (shouldBeFree)
            {
                if (t.Cost.Count > 0)
                {
                    throw new CustomBasicException($"{workshopName} tier[{i}] must be free for {farm}");
                }
            }
            else
            {
                if (t.Cost.Count == 0)
                {
                    throw new CustomBasicException($"{workshopName} tier[{i}] must have a cost for {farm}");
                }

                foreach (var c in t.Cost)
                {
                    if (string.IsNullOrWhiteSpace(c.Key))
                    {
                        throw new CustomBasicException($"{workshopName} tier[{i}] has blank cost item for {farm}");
                    }
                    if (c.Value <= 0)
                    {
                        throw new CustomBasicException(
                            $"{workshopName} tier[{i}] cost {c.Key} must be > 0 for {farm}");
                    }
                }
            }
        }
    }
}