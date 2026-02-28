namespace FarmSimSeedDatabase.Inventory;
internal static class ImportInventoryStorageUpgradesClass
{
    static readonly BasicList<int> _autoStorageCosts15 =
        [
            100,  // 1
            124,  // 2  (your requirement)
            160,  // 3
            210,  // 4
            300,  // 5
            502,  // 6
            667,  // 7
            860,  // 8
            1081, // 9
            1330, // 10
            1608, // 11
            1914, // 12
            2248, // 13
            2610, // 14
            3000  // 15 (your requirement)
        ];

    static readonly BasicList<int> _autoBarnCosts15 =
        [
            200,  // 1
            220,  // 2  (your requirement)
            240,  // 3
            260,  // 4
            300,  // 5
            502,  // 6
            667,  // 7
            860,  // 8
            1081, // 9
            1330, // 10
            1608, // 11
            1914, // 12
            2248, // 13
            2610, // 14
            3000  // 15 (your requirement)
        ];

    public static async Task ImportInventoryStorageUpgradesAsync()
    { 
        BasicList<InventoryStorageUpgradePlanDocument> list = [];
        var firsts = FarmHelperClass.GetAllMainFarms();
        var profiles = firsts.GetProfiles();
        foreach (var profile in profiles)
        {
            var manualBarns = GetBarnUpgrades(isAutomated: false);
            var manualSilos = GetSiloUpgrades(isAutomated: false);
            var autoBarns = GetBarnUpgrades(isAutomated: true);
            var autoSilos = GetSiloUpgrades(isAutomated: true);
            list.Add(new InventoryStorageUpgradePlanDocument
            {
                ProfileId = profile,
                IsAutomated = false,
                BarnUpgrades = manualBarns,
                SiloUpgrades = manualSilos
            });
            list.Add(new InventoryStorageUpgradePlanDocument
            {
                ProfileId = profile,
                IsAutomated = true,
                BarnUpgrades = autoBarns,
                SiloUpgrades = autoSilos
            });
        }
        IDocumentImporter<InventoryStorageUpgradePlanDocument> db = new InventoryStorageUpgradePlanDatabase();
        await db.ImportAsync(list);
    }

    private static BasicList<UpgradeTier> BuildUpgrades(
        int startSize,
        int increment,
        int lastTierIndex, // e.g. 23 to reach ~1020 for manual farms
        Func<int, int> costFunc // i=1..lastTierIndex
)
    {
        BasicList<UpgradeTier> output = [];

        // Tier 0: free
        output.Add(new UpgradeTier
        {
            Cost = FarmHelperClass.GetFreeCosts,
            Size = startSize
        });

        for (int i = 1; i <= lastTierIndex; i++)
        {
            int size = startSize + (increment * i);
            int cost = costFunc(i);

            output.Add(new UpgradeTier
            {
                Cost = FarmHelperClass.GetCoinOnlyDictionary(cost),
                Size = size
            });
        }

        return output;
    }
    private static BasicList<UpgradeTier> GetBarnUpgrades(bool isAutomated)
    {
        int startSize = isAutomated ? 600 : 40; //this is where i can balance my if necessary.  manual is fine.
        int increment = isAutomated ? 200 : 10;
        int lastTier = isAutomated ? 400 : 50;
        //static int BarnCost(int i)
        //{
        //    int x = i - 1;
        //    return 100 + (40 * x) + (6 * x * x);
        //}


        static int BarnCostManual(int i)
        {
            int x = i - 1;

            // Gentle early game (tiers 1-15), then ramps
            if (i <= 15)
            {
                return 60 + (18 * x) + (2 * x * x);
            }

            int y = x - 14; // restart slope after tier 15
            int baseAt15 = 60 + (18 * 14) + (2 * 14 * 14);
            return baseAt15 + (45 * y) + (7 * y * y);
        }
        static int BarnCostAuto(int i)
        {
            if (i <= 15)
            {
                return _autoBarnCosts15[i - 1];
            }
            return 3000;
        }

        //static int BarnCostAuto(int i)
        //{
        //    int x = i - 1;

        //    // Auto can be bigger numbers but still “buyable” early
        //    if (i <= 15)
        //    {
        //        return 250 + (80 * x) + (10 * x * x);
        //    }

        //    int y = x - 14;
        //    int baseAt15 = 250 + (80 * 14) + (10 * 14 * 14);
        //    return baseAt15 + (165 * y) + (22 * y * y);
        //}
        return BuildUpgrades(startSize, increment, lastTier, isAutomated ? BarnCostAuto : BarnCostManual);
    }

    private static BasicList<UpgradeTier> GetSiloUpgrades(bool isAutomated)
    {
        

        int startSize = isAutomated ? 600 : 40; //try to start out at 500 and go from there.
        int increment = isAutomated ? 200 : 10;
        int lastTier = isAutomated ? 400 : 30;


        //static int SiloCost(int i)
        //{
        //    int x = i - 1;
        //    return 150 + (50 * x) + (8 * x * x);
        //}

        static int SiloCostManual(int i)
        {
            int x = i - 1;

            if (i <= 15)
            {
                return 80 + (20 * x) + (2 * x * x);
            }

            int y = x - 14;
            int baseAt15 = 80 + (20 * 14) + (2 * 14 * 14);
            return baseAt15 + (50 * y) + (8 * y * y);
        }


        static int SiloCostAuto(int i)
        {
            if (i <= 15)
            {
                return _autoStorageCosts15[i - 1];
            }
            return 3000;
        }




        //static int SiloCostAuto(int i)
        //{
        //    int x = i - 1;

        //    // Early tiers should be reachable because storage fixes big-ask droughts
        //    if (i <= 15)
        //    {
        //        return 90 + (30 * x) + (4 * x * x);
        //    }

        //    int y = x - 14;
        //    int baseAt15 = 90 + (30 * 14) + (4 * 14 * 14);
        //    return baseAt15 + (70 * y) + (8 * y * y);
        //}

        //static int SiloCostAuto(int i)
        //{
        //    int x = i - 1;

        //    if (i <= 15)
        //    {
        //        return 300 + (90 * x) + (12 * x * x);
        //    }

        //    int y = x - 14;
        //    int baseAt15 = 300 + (90 * 14) + (12 * 14 * 14);
        //    return baseAt15 + (190 * y) + (24 * y * y);
        //}
        return BuildUpgrades(startSize, increment, lastTier, isAutomated ? SiloCostAuto : SiloCostManual);
    }


}