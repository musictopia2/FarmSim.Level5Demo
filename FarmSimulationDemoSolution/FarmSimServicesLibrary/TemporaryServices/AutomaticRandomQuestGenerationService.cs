namespace FarmSimServicesLibrary.TemporaryServices;
public class AutomaticRandomQuestGenerationService(ICropManager cropManager,
    ITreeManager treeManager,
    IAnimalManager animalManager,
    IWorkshopManager workshopManager,
    ItemManager itemManager
    ) : IQuestGenerationService
{
    //this is when its automated mode.


    private enum EnumCropSection
    {
        UltraFast,
        Fast,
        Medium,
        VerySlow
    }
    private enum EnumTreeSection
    {
        UltraFast,
        Fast,
        Medium,
        Slow,
        VerySlow
    }
    private enum EnumAnimalSection
    {
        UltraFast,
        Fast,
        Medium,
        Slow
    }
    QuestInstanceModel IQuestGenerationService.CreateQuest(
    int currentLevel,
    BasicList<ItemPlanModel> eligibleItems,
    BasicList<QuestInstanceModel> existingBoard)
    {
        if (eligibleItems.Count == 0)
        {
            throw new CustomBasicException($"No eligible quest items for level {currentLevel}.");
        }
        //having these rules allow for abuse.  so  i am now forced to just do random no matter what.
        var chosenEarly = eligibleItems.GetRandomItem();
        return BuildQuest(chosenEarly, currentLevel);
    }
    private static int NextInt(int minInclusive, int maxInclusive)
    => rs1.Randoms.GetRandomNumber(maxInclusive, minInclusive);

    private static int GetWorksiteCount(ItemPlanModel item, int currentLevel)
    {
        BasicList<int> list;
        if (currentLevel > 10)
        {
            throw new CustomBasicException("Only supports up to level 10 until i redo the quest engine again");
        }
        if (item.MinLevel == currentLevel)
        {
            list = [3, 3, 3, 3, 3, 4, 4, 5 ,6];
            return list.GetRandomItem();
            //return NextInt(3, 6);
        }
        else if (item.MinLevel + 1 == currentLevel)
        {
            //lean towards 1 but can have 2.
            //return NextInt(3, 7);
            list = [3, 3, 3, 3, 4, 4, 4, 5, 5, 6, 7];
            return list.GetRandomItem();
        }
        return NextInt(3, 8);
    }
    private int GetWorkshopCount(ItemPlanModel chosen)
    {
        WorkshopRecipeQuestModel recipe = workshopManager.GetWorkshopForQuests(chosen.ItemName);
        int uniqueInputs = recipe.Inputs.Count;
        int totalQty = recipe.Inputs.Values.Sum();

        bool hasWorksite = recipe.Inputs.Keys.Any(x => itemManager.GetItemCategory(x) == EnumItemCategory.Worksite);
        bool hasTree = recipe.Inputs.Keys.Any(x => itemManager.GetItemCategory(x) == EnumItemCategory.Tree);
        bool hasAnimal = recipe.Inputs.Keys.Any(x => itemManager.GetItemCategory(x) == EnumItemCategory.Animal);
        bool hasWorkshopInput = recipe.Inputs.Keys.Any(x => itemManager.GetItemCategory(x) == EnumItemCategory.Workshop);
        int score = 0;

        // time bucket weight
        double mins = recipe.Duration.TotalMinutes;
        score += mins switch
        {
            <= 1 => 0,
            < 5 => 1,
            <= 20 => 2,
            _ => 3
        };

        // recipe complexity
        score += uniqueInputs;               // 1..N
        if (totalQty >= 6)
        {
            score += 1;       // big quantity recipes are harder
        }

        // “source pain” (Lv 1–10)
        if (hasWorksite)
        {
            score += 2;         // big deal (15 min)
        }

        if (hasWorkshopInput)
        {
            score += 2;    // chaining
        }

        if (hasTree)
        {
            score += 1;             // patience
        }

        if (hasAnimal)
        {
            score += 1;           // moderate friction
        }

        // map score to required
        int required =
            score <= 3 ? NextInt(4, 16) :
            score <= 6 ? NextInt(4, 8) :
            1;

        // safety caps
        if (mins >= 60)
        {
            return 2;            // socks etc
        }

        if (mins >= 15)
        {
            return Math.Min(required, 3);
        }

        // keep workshop items feeling “special” (not bulk)
        return Math.Min(required, 8);
    }

    private int GetRequired(ItemPlanModel chosen, int currentLevel) => chosen.Category switch
    {
        EnumItemCategory.Worksite => GetWorksiteCount(chosen, currentLevel),
        EnumItemCategory.Crop => GetCropCount(chosen, currentLevel),
        EnumItemCategory.Tree => GetTreeCount(chosen, currentLevel),
        EnumItemCategory.Animal => GetAnimalCount(chosen, currentLevel),
        EnumItemCategory.Workshop => GetWorkshopCount(chosen),
        _ => throw new CustomBasicException("Not Supported")
        //_ => NextInt(2, 5),
    };
    private static EnumAnimalSection GetAnimalSpeedCategory(TimeSpan duration)
    {
        if (duration.TotalMinutes < 1)
        {
            return EnumAnimalSection.UltraFast;
        }
        if (duration.TotalMinutes == 1)
        {
            return EnumAnimalSection.Fast;
        }
        if (duration.TotalSeconds <= 90)
        {
            return EnumAnimalSection.Medium;
        }
        return EnumAnimalSection.Slow; //for now.
    }
    private static int GetUltraFastAnimalsCount(int currentLevel)
    {
        if (currentLevel <= 3)
        {
            return NextInt(20, 40);
        }
        if (currentLevel <= 5)
        {
            return NextInt(30, 50);
        }
        if (currentLevel <= 8)
        {
            return NextInt(40, 60);
        }
        return NextInt(50, 75);
    }
    private static int GetFastAnimalsCount(int currentLevel)
    {
        if (currentLevel <= 4)
        {
            return NextInt(4, 12);
        }
        if (currentLevel <= 6)
        {
            return NextInt(8, 16);
        }
        if (currentLevel <= 8)
        {
            return NextInt(12, 24);
        }
        return NextInt(16, 36);
    }
    private static int GetMediumAnimalsCount(int currentLevel)
    {
        if (currentLevel <= 8)
        {
            return NextInt(8, 16);
        }
        return NextInt(12, 20);
    }
    private static int GetSlowAnimalsCount(int currentLevel)
    {
        if (currentLevel <= 5)
        {
            return NextInt(3, 9);
        }
        if (currentLevel <= 8)
        {
            return NextInt(6, 12);
        }
        return NextInt(8, 15);
    }
    private int GetAnimalCount(ItemPlanModel chosen, int currentLevel)
    {
        TimeSpan duration = animalManager.GetTimePerOutputForGivenAnimal(chosen.ItemName);
        EnumAnimalSection section = GetAnimalSpeedCategory(duration);
        if (section == EnumAnimalSection.UltraFast)
        {
            return GetUltraFastAnimalsCount(currentLevel);
        }
        if (section == EnumAnimalSection.Fast)
        {
            return GetFastAnimalsCount(currentLevel);
        }
        if (section == EnumAnimalSection.Medium)
        {
            return GetMediumAnimalsCount(currentLevel);
        }
        return GetSlowAnimalsCount(currentLevel);
    }
    private static EnumCropSection GetCropSpeedCategory(TimeSpan duration)
    {
        if (duration.TotalMinutes <= 1)
        {
            return EnumCropSection.UltraFast;
        }
        if (duration.TotalMinutes < 5)
        {
            return EnumCropSection.Fast;
        }
        if (duration.TotalMinutes <= 20)
        {
            return EnumCropSection.Medium;
        }
        return EnumCropSection.VerySlow;
    }
    private static int GetUltraFastCropsCount(int currentLevel)
    {
        if (currentLevel == 1)
        {
            return NextInt(20, 35);
        }
        if (currentLevel <= 3)
        {
            return NextInt(40, 60);
        }

        if (currentLevel <= 6)
        {
            return NextInt(100, 150);
        }

        return NextInt(120, 180); //by level 6, a person should had upgraded their silos a few times.
    }
    private static int GetFastCropsCount(int currentLevel)
    {
        if (currentLevel <= 6)
        {
            return NextInt(40, 50);
        }
        return NextInt(50, 80);
    }
    private int GetCropCount(ItemPlanModel chosen, int currentLevel)
    {
        TimeSpan duration = cropManager.GetTimeForGivenCrop(chosen.ItemName);
        EnumCropSection section = GetCropSpeedCategory(duration);
        if (section == EnumCropSection.UltraFast)
        {
            return GetUltraFastCropsCount(currentLevel);
        }
        if (section == EnumCropSection.Fast)
        {
            return GetFastCropsCount(currentLevel);
        }
        if (section == EnumCropSection.Medium)
        {
            return NextInt(20, 30);
        }
        return NextInt(5, 15);
    }
    private static EnumTreeSection GetTreeSpeedCategory(TimeSpan duration)
    {
        if (duration.TotalMinutes < 1)
        {
            return EnumTreeSection.UltraFast;
        }
        if (duration.TotalMinutes < 5)
        {
            return EnumTreeSection.Fast;
        }
        if (duration.TotalMinutes <= 20)
        {
            return EnumTreeSection.Medium;
        }
        if (duration.TotalMinutes < 60)
        {
            return EnumTreeSection.Slow;
        }
        return EnumTreeSection.VerySlow; //can be more extreme for future.
    }
    private static int GetUltraFastTreesCount(int currentLevel)
    {
        if (currentLevel == 1)
        {
            return NextInt(18, 24);
        }
        if (currentLevel <= 3)
        {
            return NextInt(20, 30);
        }
        if (currentLevel <= 6)
        {
            return NextInt(32, 42);
        }
        return NextInt(38, 58);
    }
    private static int GetFastTreesCount(int currentLevel)
    {
        if (currentLevel == 1)
        {
            return NextInt(2, 5);
        }
        if (currentLevel == 2)
        {
            return NextInt(3, 7);
        }
        if (currentLevel == 3)
        {
            return NextInt(4, 9);
        }
        if (currentLevel <= 5)
        {
            return NextInt(6, 12);
        }
        if (currentLevel == 6)
        {
            return NextInt(10, 14);
        }
        if (currentLevel == 7)
        {
            return NextInt(12, 16);
        }
        if (currentLevel == 8)
        {
            return NextInt(18, 22);
        }
        return NextInt(20, 40);
    }
    private static int GetMediumTreesCount(int currentLevel)
    {
        if (currentLevel <= 8)
        {
            return NextInt(8, 16);
        }
        return NextInt(12, 20);
    }
    private int GetTreeCount(ItemPlanModel chosen, int currentLevel)
    {
        TimeSpan duration = treeManager.GetTimeForGivenTree(chosen.ItemName);

        EnumTreeSection section = GetTreeSpeedCategory(duration);
        if (section == EnumTreeSection.UltraFast)
        {
            return GetUltraFastTreesCount(currentLevel);
        }
        if (section == EnumTreeSection.Fast)
        {
            return GetFastTreesCount(currentLevel);
        }
        if (section == EnumTreeSection.Medium)
        {
            return GetMediumTreesCount(currentLevel);
        }
        if (section == EnumTreeSection.Slow)
        {
            return NextInt(8, 12);
        }
        return NextInt(4, 8);
    }
    private QuestInstanceModel BuildQuest(ItemPlanModel chosen, int level)
    {
        Dictionary<string, int> rewards;
        if (level < 5)
        {
            rewards = CostUtilities.GetCoinOnlyDictionary(6);
        }
        else if (level < 9)
        {
            rewards = CostUtilities.GetCoinOnlyDictionary(8);
        }
        else
        {
            rewards = CostUtilities.GetCoinOnlyDictionary(10);
        }
        return new()
        {
            ItemName = chosen.ItemName,
            Required = GetRequired(chosen, level),
            LevelRequired = level,
            Rewards = rewards,
        };
    }
}
