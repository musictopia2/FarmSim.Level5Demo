namespace FarmSimServicesLibrary.TemporaryServices;
public class RandomScenarioGenerationService(
    ICropManager cropManager,
    ITreeManager treeManager,
    IAnimalManager animalManager,
    IWorkshopManager workshopManager,
    IWorksiteManager worksiteManager,
    ItemManager itemManager
    ) : IScenarioGenerationService
{


    private const double _scenarioSpeedMultiplier = 0.01; // 99% faster

    private const int _minTasks = 8;
    private const int _maxTasks = 12;


    private static int GetScenarioTotalSeconds()
    {
        // 30 min target, but allow +-5 minutes
        int minutes = rs1.Randoms.GetRandomNumber(65, 50); //i will time it out to see how long it takes me.   this is version 1.
        return minutes * 60;
    }

    BasicList<ScenarioInstance> IScenarioGenerationService.GetScenarios()
    {
        BasicList<ScenarioInstance> output = [];
        //looks like i may need something else in order to figure out what to do for the scenarios.
        var eligible = itemManager.GetAllItems;
        if (eligible.Count == 0)
        {
            throw new CustomBasicException("No eligible items for scenario generation.");
        }

        int taskCount = Math.Min(
            rs1.Randoms.GetRandomNumber(_maxTasks, _minTasks),
            eligible.Count); // no duplicates

        int totalSeconds = GetScenarioTotalSeconds();

        // pick unique items
        //var chosen = PickUniqueItems(eligible, taskCount);

        var chosen = eligible.GetRandomList(false, taskCount);

        // allocate time budgets that sum to totalSeconds
        var budgets = AllocateBudgets(totalSeconds, taskCount);

        for (int i = 0; i < taskCount; i++)
        {
            var item = chosen[i];
            int budget = budgets[i];

            double secondsPerUnit = GetSecondsPerUnitInScenario(item);
            int required = ComputeRequired(item, secondsPerUnit, budget);

            output.Add(new ScenarioInstance
            {
                ScenarioId = Guid.NewGuid().ToString(),
                Completed = false,
                Tracked = false,
                Item = item.ItemName,
                Required = required
            });
        }
        return output;
    }
    private static BasicList<int> AllocateBudgets(int totalSeconds, int taskCount)
    {
        // random weights normalized to totalSeconds
        BasicList<int> weights = [];
        for (int i = 0; i < taskCount; i++)
        {
            weights.Add(rs1.Randoms.GetRandomNumber(100, 10)); // avoid tiny weights
        }

        int sum = weights.Sum();
        BasicList<int> budgets = [];

        int used = 0;
        for (int i = 0; i < taskCount; i++)
        {
            int b = (int)Math.Round((double)weights[i] / sum * totalSeconds);
            budgets.Add(b);
            used += b;
        }

        // fix rounding drift on last
        budgets[^1] += totalSeconds - used;

        // optional: enforce a minimum per task (keeps tasks from feeling pointless)
        // If you enforce minimums, you should re-normalize; keeping simple for now.
        return budgets;
    }
    private double GetSecondsPerUnitInScenario(ItemPlanModel item)
    {
        TimeSpan baseTime = item.Category switch
        {
            EnumItemCategory.Crop => cropManager.GetTimeForGivenCrop(item.ItemName),
            EnumItemCategory.Tree => treeManager.GetTimeForGivenTree(item.ItemName),
            EnumItemCategory.Animal => animalManager.GetTimePerOutputForGivenAnimal(item.ItemName),
            EnumItemCategory.Workshop => workshopManager.GetWorkshopForQuests(item.ItemName).Duration,
            EnumItemCategory.Worksite => worksiteManager.GetTimeForWorksiteItem(item.ItemName), // add or replace
            _ => TimeSpan.FromSeconds(30)
        };

        // scenario mode multiplier + floor to prevent division explosions
        double scenarioSeconds = Math.Max(1, baseTime.TotalSeconds * _scenarioSpeedMultiplier);
        return scenarioSeconds;
    }
    private static int ComputeRequired(ItemPlanModel item, double secondsPerUnit, int budgetSeconds)
    {
        // required so that Required * secondsPerUnit ≈ budgetSeconds
        int raw = (int)Math.Round(budgetSeconds / secondsPerUnit);
        raw = Math.Max(raw, 1);

        // caps by speed bucket to keep “fast items” from becoming ridiculous
        int cap = secondsPerUnit switch
        {
            <= 2 => 60,   // ultra fast
            <= 6 => 40,   // fast
            <= 15 => 25,  // medium
            _ => 10       // slow
        };

        // make some categories feel “special” even if sped up
        if (item.Category == EnumItemCategory.Workshop)
        {
            cap = Math.Min(cap, 8);
        }
        if (item.Category == EnumItemCategory.Worksite)
        {
            cap = Math.Min(cap, 6);
        }

        return Math.Clamp(raw, 1, cap);
    }


}