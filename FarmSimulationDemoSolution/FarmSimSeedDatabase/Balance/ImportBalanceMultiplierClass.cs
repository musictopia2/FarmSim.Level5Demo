namespace FarmSimSeedDatabase.Balance;
public static class ImportBalanceMultiplierClass
{
    public static async Task ImportBalanceMultiplierAsync()
    {
        BasicList<BalanceProfileDocument> list = [];
        BasicList<FarmKey> farms = FarmHelperClass.GetAllCompleteFarms();
        // unique profileIds from farms
        //var profileIds = farms
        //    .Select(x => x.ProfileId)
        //    .Distinct()
        //    .ToBasicList();

        var profiles = farms.GetProfiles();

        foreach (var profileId in profiles)
        {
            double manualBase = 0.01; //was .5 but reduced to .01 to make it faster since already proved that coop works.
            double automatedBase = 2.0;
            double coinBase = 0.01;

            // ✅ Only automated worksites use a different multiplier
            // Use 1.0 to make automation worksites run at "standard/base" time.
            // If you later want slightly slower than base, use 1.25.
            double automatedWorksite = 1.25;
            list.AddRange(CreateProfileGroup(
                profileId,
                standardManualBase: manualBase,
                standardAutomatedBase: automatedBase,
                coinBase: coinBase,
                standardAutomatedOverrides: (crop: null, animal: null, workshop: null, tree: null, worksite: automatedWorksite)
            ));
        }
        var duplicates = list
            .GroupBy(x => new { x.ProfileId, x.Mode })
            .Where(g => g.Count() > 1)
            .ToBasicList();

        if (duplicates.Count > 0)
        {
            throw new CustomBasicException("Duplicate balance rows detected.");
        }

        IDocumentImporter<BalanceProfileDocument> db = new BalanceProfileDatabase();
        await db.ImportAsync(list);
    }

    private static IEnumerable<BalanceProfileDocument> CreateProfileGroup(
        string profileId,
        double standardManualBase,
        double standardAutomatedBase,
        double coinBase,
        // optional overrides per mode:
        (double? crop, double? animal, double? workshop, double? tree, double? worksite)? standardManualOverrides = null,
        (double? crop, double? animal, double? workshop, double? tree, double? worksite)? standardAutomatedOverrides = null,
        (double? crop, double? animal, double? workshop, double? tree, double? worksite)? coinOverrides = null
)
    {
        yield return CreateFarm(
            profileId,
            EnumTimeBalanceMode.StandardManual,
            standardManualBase,
            cropOverride: standardManualOverrides?.crop,
            animalOverride: standardManualOverrides?.animal,
            workshopOverride: standardManualOverrides?.workshop,
            treeOverride: standardManualOverrides?.tree,
            worksiteOverride: standardManualOverrides?.worksite
        );

        yield return CreateFarm(
            profileId,
            EnumTimeBalanceMode.StandardAutomated,
            standardAutomatedBase,
            cropOverride: standardAutomatedOverrides?.crop,
            animalOverride: standardAutomatedOverrides?.animal,
            workshopOverride: standardAutomatedOverrides?.workshop,
            treeOverride: standardAutomatedOverrides?.tree,
            worksiteOverride: standardAutomatedOverrides?.worksite
        );

        yield return CreateFarm(
            profileId,
            EnumTimeBalanceMode.Coin,
            coinBase,
            cropOverride: coinOverrides?.crop,
            animalOverride: coinOverrides?.animal,
            workshopOverride: coinOverrides?.workshop,
            treeOverride: coinOverrides?.tree,
            worksiteOverride: coinOverrides?.worksite
        );
    }

    private static BalanceProfileDocument CreateFarm(
        string profileId,
        EnumTimeBalanceMode mode,
        double baseMultiplier,
        double? cropOverride = null,
        double? animalOverride = null,
        double? workshopOverride = null,
        double? treeOverride = null,
        double? worksiteOverride = null)
    {
        return new BalanceProfileDocument
        {
            Mode = mode,
            ProfileId = profileId,
            CropTimeMultiplier = cropOverride ?? baseMultiplier,
            AnimalTimeMultiplier = animalOverride ?? baseMultiplier,
            WorkshopTimeMultiplier = workshopOverride ?? baseMultiplier,
            TreeTimeMultiplier = treeOverride ?? baseMultiplier,
            WorksiteTimeMultiplier = worksiteOverride ?? baseMultiplier
        };
    }
}