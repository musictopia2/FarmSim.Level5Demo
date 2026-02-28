using FarmSimSeedDatabase.Trees;
using FarmSimSeedDatabase.Workers;
using FarmSimSeedDatabase.Workshops;
using FarmSimSeedDatabase.Worksites; //not common enough.

namespace FarmSimSeedDatabase.Catalog;
public static class ImportCatalogOfferClass
{
    public static async Task ImportCatalogAsync()
    {
        IDocumentImporter<CatalogOfferDocument> db = new CatalogOfferDatabase();
        var firsts = FarmHelperClass.GetAllBaselineFarms(); //only baseline farms.
        BasicList<CatalogOfferDocument> list = [];
        foreach (var item in firsts)
        {
            list.Add(GenerateCatalogFarm(item));
        }
        firsts = FarmHelperClass.GetAllCoinFarms();
        foreach (var item in firsts)
        {
            list.Add(new()
            {
                Farm = item,
                Offers = []
            });
        }
        await db.ImportAsync(list);
    }
    private static CatalogOfferDocument GenerateCatalogFarm(FarmKey farm)
    {
        BasicList<CatalogOfferModel> list = [];
        list.AddRange(ImportTreeCatalogClass.GetTreeOffers(farm));
        list.AddRange(ImportAnimalCatalogClass.GetAnimalOffers(farm));
        list.AddRange(ImportWorksiteCatalogClass.GetWorksiteOffers(farm));
        list.AddRange(ImportWorkerCatalogClass.GetWorkerOffers(farm));
        list.AddRange(ImportWorkshopCatalogClass.GetWorkshopOffers(farm));
        list.AddRange(ImportSpeedSeedOffers());
        list.AddRange(ImportPowerGloveOffers());
        list.AddRange(ImportUnlimitedSpeedSeeds());
        list.AddRange(ImportNoWorksiteSuppliesNeeded());
        list.AddRange(ImportSingleCompletionOffers());
        list.AddRange(ImportAllCompletionOffers());
        list.AddRange(ImportRandomChests());
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            list.AddRange(ImportCountryUnlimitedItems());
            list.AddRange(ImportCountryTimeReductionPowerPins());
            list.AddRange(ImportCountryOutputAugmentationOffers());
        }
        else if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            list.AddRange(ImportTropicalUnlimitedItems());
            list.AddRange(ImportTropicalTimeReductionPowerPins());
            list.AddRange(ImportTropicalOutputAugmentationOffers());
        }
        else
        {
            throw new CustomBasicException("Not supported");
        }
        return new()
        {
            Farm = farm,
            Offers = list

        };
    }
    private static BasicList<CatalogOfferModel> ImportRandomChests() //balance later after level 10.
    {
        EnumCatalogCategory category = EnumCatalogCategory.Misc;
        BasicList<CatalogOfferModel> output = [];
        string key = CurrencyKeys.Chest;
        int level = 11;
        output.Add(new()
        {
            Category = category,
            TargetName = key,
            LevelRequired = level,
            Quantity = 1,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(25)
        });
        output.Add(new()
        {
            Category = category,
            TargetName = key,
            LevelRequired = level,
            Quantity = 10,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(150)
        });
        output.Add(new()
        {
            Category = category,
            TargetName = key,
            LevelRequired = level,
            Quantity = 50,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(500)
        });
        return output;
    }
    private static BasicList<CatalogOfferModel> ImportNoWorksiteSuppliesNeeded()
    {
        EnumCatalogCategory category = EnumCatalogCategory.TimedBoosts;
        BasicList<CatalogOfferModel> output = [];
        //TimeSpan duration = TimeSpan.FromHours(2);
        string boostKey = BoostKeys.WorksiteNoSupplies;
        output.Add(new()
        {
            Category = category,
            TargetName = boostKey,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(400),
            LevelRequired = 4, //was level 9
            Duration = TimeSpan.FromDays(3)
        });
        
        return output;
    }
    private static BasicList<CatalogOfferModel> ImportCountryOutputAugmentationOffers() //balance later.
    {
        EnumCatalogCategory category = EnumCatalogCategory.TimedBoosts;
        BasicList<CatalogOfferModel> output = [];
        TimeSpan duration = TimeSpan.FromDays(7);
        output.Add(new()
        {
            Category = category,
            TargetName = CountryWorksiteListClass.Mines,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = CountryAugmentationKeys.MinesGuaranteedGranolaBlanket,
            LevelRequired = 18
        });

        output.Add(new()
        {
            Category = category,
            TargetName = CountryAnimalListClass.Sheep, //should give the animal name this time.
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = CountryAugmentationKeys.SheepDoubleWoolGuaranteed,
            LevelRequired = 14
        });

        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.Peach,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = CountryAugmentationKeys.PeachTreeChanceExtraPeach,
            LevelRequired = 10
        });

        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.ApplePie, //i think this time needs to be apple pies.
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = CountryAugmentationKeys.ApplePieChanceExtraApplePie,
            LevelRequired = 6
        });

        output.Add(new()
        {
            Category = category,
            TargetName = CountryAnimalListClass.Cow,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = CountryAugmentationKeys.CowChanceButter,
            LevelRequired = 9
        });

        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.Tomato,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = CountryAugmentationKeys.TomatoChanceFarmersSoup,
            LevelRequired = 11
        });


        return output;
    }

    private static BasicList<CatalogOfferModel> ImportTropicalOutputAugmentationOffers() //balance later.
    {
        EnumCatalogCategory category = EnumCatalogCategory.TimedBoosts;
        BasicList<CatalogOfferModel> output = [];
        TimeSpan duration = TimeSpan.FromDays(7);
        output.Add(new()
        {
            Category = category,
            TargetName = TropicalWorksiteListClass.SmugglersCave,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = TropicalAugmentationKeys.SmugglersCaveGuaranteedTruffleFriesAndFriedRice,
            LevelRequired = 18
        });

        output.Add(new()
        {
            Category = category,
            TargetName = TropicalItemList.Rice, //should give the animal name this time.
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = TropicalAugmentationKeys.RiceChanceExtraSteamedRice,
            LevelRequired = 3
        });

        output.Add(new()
        {
            Category = category,
            TargetName = TropicalItemList.Lime,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = TropicalAugmentationKeys.LimeChanceExtraLime,
            LevelRequired = 10
        });

        output.Add(new()
        {
            Category = category,
            TargetName = TropicalItemList.GrilledCrab, //i think this time needs to be apple pies.
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = TropicalAugmentationKeys.GrilledCrabChanceExtraGrilledCrab,
            LevelRequired = 4
        });

        output.Add(new()
        {
            Category = category,
            TargetName = TropicalAnimalListClass.Dolphin,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = TropicalAugmentationKeys.DolphinChanceSearedFish,
            LevelRequired = 4
        });

        output.Add(new()
        {
            Category = category,
            TargetName = TropicalAnimalListClass.Chicken,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2),
            Duration = duration,
            OutputAugmentationKey = TropicalAugmentationKeys.ChickenDoubleEggsGuaranteed,
            LevelRequired = 4
        });
        return output;
    }
    private static BasicList<CatalogOfferModel> ImportAllCompletionOffers() //balance later.
    {
        BasicList<CatalogOfferModel> output = [];
        EnumCatalogCategory category = EnumCatalogCategory.Misc;
        int levelRequired = 1; //was 11.
        output.Add(new()
        {
            Category = category,
            Quantity = 20,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(10),
            TargetName = CurrencyKeys.FinishAllWorkshops,
            LevelRequired = levelRequired,

        });
        

        output.Add(new()
        {
            Category = category,
            Quantity = 20,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(15),
            TargetName = CurrencyKeys.FinishAllWorksites,
            LevelRequired = levelRequired,

        });
        

        return output;
    }
    private static BasicList<CatalogOfferModel> ImportSingleCompletionOffers()
    {
        BasicList<CatalogOfferModel> output = [];
        EnumCatalogCategory category = EnumCatalogCategory.Misc;
        int levelRequired = 2; //was 10
        output.Add(new()
        {
            Category = category,
            Quantity = 5,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(100),
            TargetName = CurrencyKeys.FinishSingleWorkshop,
            LevelRequired = levelRequired,

        });
        output.Add(new()
        {
            Category = category,
            Quantity = 20,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(300), //you pay less per item if doing bulk.
            TargetName = CurrencyKeys.FinishSingleWorkshop,
            LevelRequired = levelRequired

        });

        output.Add(new()
        {
            Category = category,
            Quantity = 5,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(200),
            TargetName = CurrencyKeys.FinishSingleWorksite,
            LevelRequired = levelRequired,

        });
        output.Add(new()
        {
            Category = category,
            Quantity = 20,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(600), //you pay less per item if doing bulk.
            TargetName = CurrencyKeys.FinishSingleWorksite,
            LevelRequired = levelRequired

        });

        return output;
    }
    private static BasicList<CatalogOfferModel> ImportPowerGloveOffers()
    {
        BasicList<CatalogOfferModel> output = [];
        EnumCatalogCategory category = EnumCatalogCategory.Misc;
        int levelRequired = 2; //was 9
        output.Add(new()
        {
            Category = category,
            Quantity = 5,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(100),
            TargetName = CurrencyKeys.PowerGloveWorkshop,
            LevelRequired = levelRequired,

        });

        output.Add(new()
        {
            Category = category,
            Quantity = 20,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(300),
            TargetName = CurrencyKeys.PowerGloveWorkshop,
            LevelRequired = levelRequired,

        });


        levelRequired = 10;
        output.Add(new()
        {
            Category = category,
            Quantity = 5,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(200),
            TargetName = CurrencyKeys.PowerGloveWorksite,
            LevelRequired = levelRequired,

        });
        output.Add(new()
        {
            Category = category,
            Quantity = 20,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(600),
            TargetName = CurrencyKeys.PowerGloveWorksite,
            LevelRequired = levelRequired,

        });
        return output;
    }
    private static BasicList<CatalogOfferModel> ImportSpeedSeedOffers()
    {
        BasicList<CatalogOfferModel> output = [];
        EnumCatalogCategory category = EnumCatalogCategory.Misc;
        int levelRequired = 1;
        
        output.Add(new()
        {
            Category = category,
            Quantity = 5,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(80), //you pay less per item if doing bulk.
            TargetName = CurrencyKeys.SpeedSeed,
            LevelRequired = levelRequired

        });
        output.Add(new()
        {
            Category = category,
            Quantity = 20,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(240), //you pay less per item if doing bulk.
            TargetName = CurrencyKeys.SpeedSeed,
            LevelRequired = levelRequired

        });
        
        return output;
    }

    private static BasicList<CatalogOfferModel> ImportUnlimitedSpeedSeeds() 
    {
        // Available earlier as a "diary/IAP proxy" + stall breaker in early game.
        BasicList<CatalogOfferModel> output = [];
        EnumCatalogCategory category = EnumCatalogCategory.TimedBoosts;
        output.Add(new()
        {
            Category = category,
            LevelRequired = 1,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(300),
            Duration= TimeSpan.FromHours(2), //you are still limited by barn/silo space
            //Duration = TimeSpan.FromMinutes(20),
            TargetName = BoostKeys.UnlimitedSpeedSeed
        });

        
        return output;
    }

    private static BasicList<CatalogOfferModel> ImportCountryTimeReductionPowerPins()
    {
        EnumCatalogCategory category = EnumCatalogCategory.TimedBoosts;
        BasicList<CatalogOfferModel> output = [];
        TimeSpan duration = TimeSpan.FromDays(7);


        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.Wheat,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromSeconds(20),
            LevelRequired = 1
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.Corn,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(1.4),
            LevelRequired = 3
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryWorksiteListClass.Pond,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromHours(7),
            LevelRequired = 12
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryWorksiteListClass.Mines,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromHours(1.5),
            LevelRequired = 18
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryWorksiteListClass.GrandmasGlade,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(9),
            LevelRequired = 8
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.Peach,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromHours(3.5), //this applies to all 4 (so do math to see how it would affect each one).
            LevelRequired = 10
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryWorkshopList.Loom,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(5),
            LevelRequired = 12
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.Strawberry,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(52),
            LevelRequired = 9
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.HoneyComb,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(40),
            LevelRequired = 12
        });
        output.Add(new()
        {
            Category = category,
            TargetName = CountryItemList.Wool,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(25),
            LevelRequired = 13
        });


        return output;
    }

    private static BasicList<CatalogOfferModel> ImportTropicalTimeReductionPowerPins()
    {
        EnumCatalogCategory category = EnumCatalogCategory.TimedBoosts;
        BasicList<CatalogOfferModel> output = [];
        TimeSpan duration = TimeSpan.FromDays(7);
        output.Add(new()
        {
            Category = category,
            TargetName = TropicalWorksiteListClass.HotSprings,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromHours(1.5),
            LevelRequired = 12
        });
        output.Add(new()
        {
            Category = category,
            TargetName = TropicalItemList.Lime,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromHours(2.5), //this applies to all 4 (so do math to see how it would affect each one).
            LevelRequired = 10
        });
        output.Add(new()
        {
            Category = category,
            TargetName = TropicalWorkshopList.BeachfrontKitchen,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(5),
            LevelRequired = 14
        });
        output.Add(new()
        {
            Category = category,
            TargetName = TropicalItemList.Tapioca,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(16),
            LevelRequired = 12
        });
        output.Add(new()
        {
            Category = category,
            TargetName = TropicalItemList.Mushroom,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(5),
            Duration = duration,
            ReduceBy = TimeSpan.FromMinutes(1),
            LevelRequired = 14
        });
        return output;
    }

    private static BasicList<CatalogOfferModel> ImportCountryUnlimitedItems() //balance later
    {
        //this is where i set the prices
        BasicList<CatalogOfferModel> output = [];
        EnumCatalogCategory category = EnumCatalogCategory.InstantUnlimited;

        //has to start with only trees to get this working.  then apply to the other domains.

        output.Add(new()
        {
            Category = category,
            LevelRequired = 1,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(10),
            TargetName = CountryItemList.Wheat
        });

        output.Add(new()
        {
            Category = category,
            LevelRequired = 1,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(10),
            TargetName = CountryItemList.Apple
        });
        output.Add(new()
        {
            Category = category,
            LevelRequired = 1,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(20),
            TargetName = CountryItemList.Milk,
        });

        output.Add(new()
        {
            Category = category,
            LevelRequired = 9,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(20),
            Duration = TimeSpan.FromSeconds(20),
            TargetName = CountryItemList.Strawberry,
        });

        return output;
    }
    private static BasicList<CatalogOfferModel> ImportTropicalUnlimitedItems()
    {
        //this is where i set the prices
        BasicList<CatalogOfferModel> output = [];
        EnumCatalogCategory category = EnumCatalogCategory.InstantUnlimited;
        output.Add(new()
        {
            Category = category,
            LevelRequired = 1,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(10),
            TargetName = TropicalItemList.Pineapple
        });
        output.Add(new()
        {
            Category = category,
            LevelRequired = 1,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(10),
            TargetName = TropicalItemList.Coconut
        });
        output.Add(new()
        {
            Category = category,
            LevelRequired = 1,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(20),
            TargetName = TropicalItemList.Fish,
        });
        output.Add(new()
        {
            Category = category,
            LevelRequired = 10,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(20),
            Duration = TimeSpan.FromSeconds(10),
            TargetName = TropicalItemList.Lime,
        });
        return output;
    }
}
