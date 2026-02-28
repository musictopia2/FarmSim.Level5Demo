namespace FarmSimSeedDatabase.Achievements;
public static class ImportAchievementPlanClass
{
    public static async Task ImportAchievementsAsync()
    {
        BasicList<FarmKey> farms = FarmHelperClass.GetAllMainFarms();
        BasicList<AchievementPlanDocument> list = [];
        var profiles = farms.GetProfiles();
        foreach (var profile in profiles)
        {
            list.AddRange(PopulateAchievements(profile, false));
            list.AddRange(PopulateAchievements(profile, true));
        }
        IDocumentImporter<AchievementPlanDocument> db = new AchievementPlanDatabase();
        await db.ImportAsync(list);
    }
    private static BasicList<AchievementPlanModel> PopulateSharedAchievements(bool automated)
    {
        BasicList<AchievementPlanModel> output = [];
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.Level,
            Target = 7,
            CoinReward = 10
        }); //you will receive in extra 50 coin for getting to level 34 (for testing).

        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.SpendCoin,
            RepeatAchievementRules = new()
            {
                FirstTargets = [500, 1000],
                IncrementAfterFirst = 3000
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [10, 15],
                CoinRewardAfterFirst = 20
            }
        });
        if (automated == false)
        {
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.CompleteScenarios,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [1, 2],
                    IncrementAfterFirst = 6
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [20, 40],
                    CoinRewardAfterFirst = 20
                }
            });
        }
        
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.CoinEarned,
            //has to do as repeatable so i can test this.
            RepeatAchievementRules = new()
            {
                FirstTargets = [500, 1500, 4000],
                IncrementAfterFirst = 10000
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [20, 40, 50],
                CoinRewardAfterFirst = 60
            }
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.CompleteOrders,
            RepeatAchievementRules = new()
            {
                FirstTargets = [100, 600],
                IncrementAfterFirst = 2000
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [5, 8],
                CoinRewardAfterFirst = 10
            }
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseTimedBoost,
            CoinReward = 10,
            Target = 3,
            SourceKey = BoostKeys.UnlimitedSpeedSeed
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseTimedBoost,
            CoinReward = 10,
            Target = 4,
            SourceKey = BoostKeys.WorksiteNoSupplies
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseConsumable,
            ItemKey = CurrencyKeys.SpeedSeed,
            RepeatAchievementRules = new()
            {
                FirstTargets = [10, 25],
                IncrementAfterFirst = 100
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [5, 8],
                CoinRewardAfterFirst = 9
            }
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseConsumable,
            ItemKey = CurrencyKeys.PowerGloveWorkshop,
            RepeatAchievementRules = new()
            {
                FirstTargets = [20, 50],
                IncrementAfterFirst = 200
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [5, 8],
                CoinRewardAfterFirst = 10
            }
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseConsumable,
            ItemKey = CurrencyKeys.FinishSingleWorkshop,
            RepeatAchievementRules = new()
            {
                FirstTargets = [2, 10],
                IncrementAfterFirst = 30
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [2, 4],
                CoinRewardAfterFirst = 5
            }
        });
        return output;
    }
    private static void Validate(AchievementPlanModel a)
    {
        bool repeatable = a.RepeatAchievementRules is not null;

        if (repeatable)
        {
            if (a.RepeatRewardRules is null)
            {
                throw new CustomBasicException($"Repeatable achievement '{a.CounterKey}' missing RepeatRewardRules.");
            }

            if (a.Target is not null || a.CoinReward is not null)
            {
                throw new CustomBasicException($"Repeatable achievement '{a.CounterKey}' should not have Target/CoinReward.");
            }
        }
        else
        {
            if (a.Target is null || a.CoinReward is null)
            {
                throw new CustomBasicException($"Non-repeatable achievement '{a.CounterKey}' must have Target and CoinReward.");
            }
        }
    }

    private static BasicList<AchievementPlanModel> PopulateCountryAchievements(bool automated)
    {
        BasicList<AchievementPlanModel> output = [];
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseTimedBoost,
            //SourceKey = CountryItemList.ApplePie,
            OutputAugmentationKey = CountryAugmentationKeys.ApplePieChanceExtraApplePie, //if you use any with this pin, then would work.
            CoinReward = 1,
            Target = 2
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseTimedBoost,
            //SourceKey = CountryItemList.Wool,
            OutputAugmentationKey = CountryAugmentationKeys.SheepDoubleWoolGuaranteed, //if you use any with this pin, then would work.
            RepeatAchievementRules = new()
            {
                FirstTargets = [1, 5],
                IncrementAfterFirst = 10
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [2, 4],
                CoinRewardAfterFirst = 5
            }
        });
        if (automated == false)
        {
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.UseTimedBoost,
                SourceKey = CountryWorksiteListClass.GrandmasGlade, //duration does not matter or the reduced by does not matter.
                RepeatAchievementRules = new()
                {
                    FirstTargets = [1, 5],
                    IncrementAfterFirst = 10
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [2, 4],
                    CoinRewardAfterFirst = 5
                }
            });
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.UseTimedBoost,
                SourceKey = CountryWorksiteListClass.Mines, //duration does not matter or the reduced by does not matter.
                CoinReward = 1,
                Target = 2
            });
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.CompleteOrders,
                ItemKey = CountryItemList.Wheat,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [100, 300],
                    IncrementAfterFirst = 1000
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [2, 4],
                    CoinRewardAfterFirst = 5
                }
            });
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.CollectFromAnimal,
                SourceKey = CountryAnimalListClass.Cow,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [100, 300],
                    IncrementAfterFirst = 500
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [2, 4],
                    CoinRewardAfterFirst = 5
                }
            });


            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.CraftFromWorkshops,
                SourceKey = CountryWorkshopList.Windmill,
                ItemKey = CountryItemList.Sugar,
                CoinReward = 5,
                Target = 20
            });
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.FindFromWorksites,
                SourceKey = CountryWorksiteListClass.Pond,
                ItemKey = CountryItemList.Bass,
                CoinReward = 20,
                Target = 10
            });

            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.FindFromWorksites,
                SourceKey = CountryWorksiteListClass.Pond,
                ItemKey = CountryItemList.Mint,
                CoinReward = 20,
                Target = 10
            });

            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.FindFromWorksites,
                SourceKey = CountryWorksiteListClass.Mines,
                ItemKey = CountryItemList.Cooper,
                CoinReward = 20,
                Target = 10
            });

            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.FindFromWorksites,
                SourceKey = CountryWorksiteListClass.Mines,
                ItemKey = CountryItemList.Tin,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [10, 50],
                    IncrementAfterFirst = 200
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [2, 4],
                    CoinRewardAfterFirst = 5
                }
            });
            return output;
        }
        //here is all the country achievements that are in automated mode;

        BasicList<string> unlimit =
            [
                CountryItemList.Wheat,
                CountryItemList.Milk,
                CountryItemList.Apple
            ];
        foreach (var item in unlimit)
        {
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.SpecificInstantUnlimited,
                ItemKey = item,
                Target = 1,
                CoinReward = 100
            });

        }

        BasicList<string> queRepeatable =
            [
                CountryItemList.Flour,
                CountryItemList.Sugar,
                CountryItemList.Butter,
                CountryItemList.Corn,
                CountryItemList.Carrot,
                CountryItemList.Tomato,
                CountryItemList.Peach,
                CountryAnimalListClass.Goat,
                CountryAnimalListClass.Chicken
            ];
        foreach (var item in queRepeatable)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.QueUpgrade,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [2, 5],
                    IncrementAfterFirst = 4
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [20, 30],
                    CoinRewardAfterFirst = 40
                }
            });
        }
        //for now, needs to be a sample.   eventually rethink.
        BasicList<string> workshops =
            [
                CountryWorkshopList.Windmill,
                CountryWorkshopList.PastryOven,
                CountryWorkshopList.Dairy,
                CountryWorkshopList.StovetopOven,
                CountryWorkshopList.Loom
            ];
        BasicList<string> virtuals1 =
            [
                CountryItemList.Peach,
                CountryItemList.Corn,
                CountryItemList.Carrot,
                CountryItemList.Tomato,
                CountryItemList.Strawberry,
                
            ];
        //virtuals1.AddRange(workshops);
        foreach (var item in workshops)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.VirtualCount,
                Target = 5,
                CoinReward = 500
            });
        }

        foreach (var item in virtuals1)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.VirtualCount,
                Target = 4,
                CoinReward = 500
            });
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.ReducedTimeUpgrade,
                Target = 5,
                CoinReward = 500
            });
        }

        BasicList<string> animals =
            [
                CountryItemList.Wool,
                CountryItemList.GoatMilk,
                CountryItemList.Eggs
            ];
        foreach (var item in animals)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.VirtualCount,
                Target = 2,
                CoinReward = 400
            });
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.ReducedTimeUpgrade,
                Target = 5,
                CoinReward = 300
            });
        }

        foreach (var item in workshops)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.ReducedTimeUpgrade,
                Target = 10,
                CoinReward = 800
            });
        }



        return output;
    }
    private static BasicList<AchievementPlanModel> PopulateTropicalAchievements(bool automated)
    {
        BasicList<AchievementPlanModel> output = [];
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseTimedBoost,
            OutputAugmentationKey = TropicalAugmentationKeys.GrilledCrabChanceExtraGrilledCrab, //if you use any with this pin, then would work.
            CoinReward = 2,
            Target = 5
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseTimedBoost,
            OutputAugmentationKey = TropicalAugmentationKeys.ChickenDoubleEggsGuaranteed, //if you use any with this pin, then would work.
            RepeatAchievementRules = new()
            {
                FirstTargets = [1, 5],
                IncrementAfterFirst = 10
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [2, 4],
                CoinRewardAfterFirst = 5
            }
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseTimedBoost,
            SourceKey = TropicalWorksiteListClass.CorelReef, //duration does not matter or the reduced by does not matter.
            RepeatAchievementRules = new()
            {
                FirstTargets = [1, 5],
                IncrementAfterFirst = 10
            },
            RepeatRewardRules = new()
            {
                FirstCoinRewards = [2, 4],
                CoinRewardAfterFirst = 5
            }
        });
        output.Add(new()
        {
            CounterKey = AchievementCounterKeys.UseTimedBoost,
            SourceKey = TropicalWorksiteListClass.SmugglersCave, //duration does not matter or the reduced by does not matter.
            CoinReward = 1,
            Target = 2
        });
        if (automated == false)
        {
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.CompleteOrders,
                ItemKey = TropicalItemList.Pineapple,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [100, 300],
                    IncrementAfterFirst = 1000
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [2, 4],
                    CoinRewardAfterFirst = 5
                }
            });

            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.CollectFromAnimal,
                SourceKey = TropicalAnimalListClass.Dolphin,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [100, 300],
                    IncrementAfterFirst = 500
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [2, 4],
                    CoinRewardAfterFirst = 5
                }
            });


            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.CraftFromWorkshops,
                SourceKey = TropicalWorkshopList.HuluHit,
                ItemKey = TropicalItemList.PinaColada,
                CoinReward = 5,
                Target = 20
            });
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.FindFromWorksites,
                SourceKey = TropicalWorksiteListClass.HotSprings,
                ItemKey = TropicalItemList.Vanilla,
                CoinReward = 20,
                Target = 10
            });


            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.FindFromWorksites,
                SourceKey = TropicalWorksiteListClass.SmugglersCave,
                ItemKey = TropicalItemList.BlueCrystal,
                CoinReward = 20,
                Target = 10
            });

            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.FindFromWorksites,
                SourceKey = TropicalWorksiteListClass.SmugglersCave,
                ItemKey = TropicalItemList.SilverOre,
                CoinReward = 20,
                Target = 10
            });

            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.FindFromWorksites,
                SourceKey = TropicalWorksiteListClass.CorelReef,
                ItemKey = TropicalItemList.Seashell,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [10, 50],
                    IncrementAfterFirst = 200
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [2, 4],
                    CoinRewardAfterFirst = 5
                }
            });
            return output;
        }


        BasicList<string> unlimit =
            [
                TropicalItemList.Fish,
                TropicalItemList.Coconut,
                TropicalItemList.Pineapple
            ];
        foreach (var item in unlimit)
        {
            output.Add(new()
            {
                CounterKey = AchievementCounterKeys.SpecificInstantUnlimited,
                ItemKey = item,
                Target = 1,
                CoinReward = 100
            });

        }

        BasicList<string> queRepeatable =
            [
                TropicalItemList.PineappleSmoothie,
                TropicalItemList.PinaColada,
                TropicalItemList.Sugar,
                TropicalItemList.SteamedRice,
                TropicalItemList.Rice,
                TropicalItemList.SugarCane,
                TropicalItemList.Lime,
                TropicalItemList.Mango,
                TropicalAnimalListClass.Boar,
                TropicalAnimalListClass.Chicken
            ];
        foreach (var item in queRepeatable)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.QueUpgrade,
                RepeatAchievementRules = new()
                {
                    FirstTargets = [2, 5],
                    IncrementAfterFirst = 4
                },
                RepeatRewardRules = new()
                {
                    FirstCoinRewards = [20, 30],
                    CoinRewardAfterFirst = 40
                }
            });
        }
        //for now, needs to be a sample.   eventually rethink.
        BasicList<string> workshops =
            [
                TropicalWorkshopList.HuluHit,
                TropicalWorkshopList.SushiStand,
                TropicalWorkshopList.Mill,
                TropicalWorkshopList.BeachfrontKitchen,
                TropicalWorkshopList.Grill,
                TropicalWorkshopList.ArtisanWorkshop,
            ];
        BasicList<string> virtuals1 =
            [
                TropicalItemList.Mango,
                TropicalItemList.Lime,
                TropicalItemList.Rice,
                TropicalItemList.Tapioca,

            ];
        foreach (var item in virtuals1)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.VirtualCount,
                Target = 4,
                CoinReward = 500
            });
        }
        foreach (var item in workshops)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.VirtualCount,
                Target = 5,
                CoinReward = 500
            });
        }
        BasicList<string> animals =
            [
                TropicalItemList.Mushroom,
                TropicalItemList.Egg
            ];
        foreach (var item in animals)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.VirtualCount,
                Target = 2,
                CoinReward = 400
            });
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.ReducedTimeUpgrade,
                Target = 5,
                CoinReward = 300
            });
        }

        foreach (var item in workshops)
        {
            output.Add(new()
            {
                SourceKey = item,
                CounterKey = AchievementCounterKeys.ReducedTimeUpgrade,
                Target = 10,
                CoinReward = 800
            });
        }
        return output;   
    }
    
    private static BasicList<AchievementPlanDocument> PopulateAchievements(string profileId, bool automated)
    {
        BasicList<AchievementPlanModel> tropicalList = [];
        BasicList<AchievementPlanModel> countryList = [];
        tropicalList.AddRange(PopulateSharedAchievements(automated));
        countryList.AddRange(PopulateSharedAchievements(automated));

        tropicalList.AddRange(PopulateTropicalAchievements(automated));
        countryList.AddRange(PopulateCountryAchievements(automated));
        ValidateAchievements(tropicalList, countryList);

        BasicList<AchievementPlanDocument> output = [];
        output.Add(new()
        {
            Theme = BuiltInThemesClass.Tropical,
            ProfileId = profileId,
            IsAutomated = automated,
            AchievementPlans = tropicalList
        });
        output.Add(new()
        {
            Theme = BuiltInThemesClass.Country,
            ProfileId = profileId,
            IsAutomated = automated,
            AchievementPlans = countryList
        });
        return output;
    }

    private static void ValidateAchievements(BasicList<AchievementPlanModel> tropicalList, BasicList<AchievementPlanModel> countryList)
    {
        foreach (var item in tropicalList)
        {
            Validate(item);
        }
        ValidateNoDuplicates(tropicalList);
        ValidateNoDuplicates(countryList);
    }

    private static string GetUniquenessKey(AchievementPlanModel a)
    {
        return $"{a.CounterKey}|{a.SourceKey}|{a.ItemKey}|{a.OutputAugmentationKey}";
    }
    private static void ValidateNoDuplicates(BasicList<AchievementPlanModel> output)
    {
        var groups = output
            .GroupBy(GetUniquenessKey)
            .Where(g => g.Count() > 1)
            .ToList();

        if (groups.Count == 0)
        {
            return;
        }

        // Build a helpful error message showing which one duplicated
        var msg = string.Join(Environment.NewLine, groups.Select(g =>
        {
            var sample = g.First();
            return $"Duplicate achievement: " +
                   $"CounterKey='{sample.CounterKey}', SourceKey='{sample.SourceKey}', ItemKey='{sample.ItemKey}', OutputAugmentationKey='{sample.OutputAugmentationKey}' (count={g.Count()})";
        }));

        throw new CustomBasicException(msg);
    }
}