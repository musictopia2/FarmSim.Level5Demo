namespace FarmSimSeedDatabase.Progression;
public static class ImportLevelProgressionClass
{


    // Flip this for your wife's manual test run.
    // Leave false for demo / real curve.
    const bool _useFasterManualTestCurve = true; //change here.

    // Original / demo curve (keep forever)
    static BasicList<int> _requiredManualPointsByTier_Demo =
    [
        150, // 1 -> 2
    220, // 2 -> 3
    310, // 3 -> 4
    420, // 4 -> 5
    560, // 5 -> 6
    ];

    // Faster manual test curve (~25% faster than demo)
    readonly static BasicList<int> _requiredManualPointsByTier_Test =
    [
        50, 60, 80, 100, 100
    ];

    // Use one table or the other
    static BasicList<int> _requiredManualPointsByTier =
        _useFasterManualTestCurve ? _requiredManualPointsByTier_Test : _requiredManualPointsByTier_Demo;

    public static async Task ImportProgressionAsync()
    {
        IDocumentImporter<LevelProgressionPlanDocument> db = new LevelProgressionPlanDatabase();
        BasicList<FarmKey> farms = FarmHelperClass.GetAllBaselineFarms();
        BasicList<LevelProgressionPlanDocument> list = [];

        // Level 1->2 must be at least 150 points (Tier 1 requirement).
        // These are "points required to complete each level tier".
        // You can tweak the curve later, but this is a reasonable early-game ramp.
        //has to be 2 orders for testing.
        var requiredManualPointsByTier = _requiredManualPointsByTier;
        
        BasicList<int> requiredAutomatedPointsByTier =
        [
        40, // Level 1 -> 2
        60, // 2 -> 3
        80, // 3 -> 4
        110, // 4 -> 5
        140, // 5 -> 6
        ];



        // Small but scaling “level complete” rewards.
        // If your orders give 1 coin each, these rewards should not dwarf order income.
        BasicList<int> coinManualRewardsByTier =
        [
        5,  // completing Level 1 tier
        6,
        7,
        8,
        9
        ];

        BasicList<int> coinAutomatedRewardsByTier =
            [
                20, 25, 30, 40, 50
            ];


        

        // optional: milestone reward amount per tier (starting at level 6)
        // if you want constant 1 coin, just use 1 directly below instead.
        BasicList<int> manualMilestone50CoinByTier =
        [
            0,  // lvl1
            0,  // lvl2
            1,  // lvl3
            2,  // lvl4
            3,  // lvl5
        ];

        BasicList<int> automatedMilestone50CoinByTier =
        [
            5,  // lvl1
            10,  // lvl2
            15,  // lvl3
            20,  // lvl4
            25,  // lvl5
        ];
        var firsts = FarmHelperClass.GetAllMainFarms();
        var profiles = firsts.GetProfiles();
        int milestoneCoins;
        LevelProgressionTier tier;
        foreach (var profile in profiles)
        {

            LevelProgressionPlanDocument plan = new()
            {
                IsAutomated = false,
                IsEndless = false,
                ProfileId = profile
            };
            list.Add(plan);
            5.Times(x =>
            {
                milestoneCoins = manualMilestone50CoinByTier[x - 1];
                tier = new()
                {
                    RequiredPoints = requiredManualPointsByTier[x - 1],
                    RewardsOnLevelComplete = FarmHelperClass.GetCoinOnlyDictionary(coinManualRewardsByTier[x - 1])
                };
                if (milestoneCoins > 0)
                {
                    tier.ProgressMilestoneRewards.Add(new ProgressMilestoneReward
                    {
                        Percent = 50,
                        Rewards = FarmHelperClass.GetCoinOnlyDictionary(milestoneCoins)
                    });
                }


                plan.Tiers.Add(tier);



            });
            plan = new()
            {
                IsAutomated = true,
                IsEndless = false,
                ProfileId = profile
            };

            list.Add(plan);
            5.Times(x =>
            {
                milestoneCoins = automatedMilestone50CoinByTier[x - 1];
                tier = new()
                {
                    RequiredPoints = requiredAutomatedPointsByTier[x - 1],
                    RewardsOnLevelComplete = FarmHelperClass.GetCoinOnlyDictionary(coinAutomatedRewardsByTier[x - 1])
                };
                if (milestoneCoins > 0)
                {
                    tier.ProgressMilestoneRewards.Add(new ProgressMilestoneReward
                    {
                        Percent = 50,
                        Rewards = FarmHelperClass.GetCoinOnlyDictionary(milestoneCoins)
                    });
                }
                plan.Tiers.Add(tier);
            });
        }
        await db.ImportAsync(list);
    }
}