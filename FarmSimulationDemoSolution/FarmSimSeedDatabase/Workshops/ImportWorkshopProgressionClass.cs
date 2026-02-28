namespace FarmSimSeedDatabase.Workshops;
public static class ImportWorkshopProgressionClass
{
    public static async Task ImportWorkshopsAsync()
    {
        var firsts = FarmHelperClass.GetAllBaselineFarms();
        BasicList<WorkshopProgressionPlanDocument> list = [];
        foreach (var item in firsts)
        {
            list.Add(GeneratePlanFarm(item));
        }
        list.AddRange(WorkshopProgressionPlanDocument.PopulateEmptyForCoins());
        IDocumentImporter<WorkshopProgressionPlanDocument> db = new WorkshopProgressionPlanDatabase();
        await db.ImportAsync(list);
    }
    private static WorkshopProgressionPlanDocument GeneratePlanFarm(FarmKey farm)
    {
        WorkshopProgressionPlanDocument document = new()
        {
            Farm = farm
        };
        if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            document.UnlockRules = GetUnlockRulesForTropical();
        }
        else if (farm.Theme == BuiltInThemesClass.Country)
        {
            document.UnlockRules = GetUnlockRulesForCountry();
        }
        else
        {
            throw new CustomBasicException("Not supported");
        }
        return document;
    }
    private static BasicList<ItemUnlockRule> GetUnlockRulesForTropical()
    {
        BasicList<ItemUnlockRule> output = [];
        output.Add(new()
        {
            ItemName = TropicalItemList.PineappleSmoothie,
            LevelRequired = 2
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.PinaColada,
            LevelRequired = 4
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.SteamedRice,
            LevelRequired = 3
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.FishRoll,
            LevelRequired = 3
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.GrilledCrab,
            LevelRequired = 4
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.SearedFish,
            LevelRequired = 5
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.CrabRoll,
            LevelRequired = 5
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.FriedRice,
            LevelRequired = 6
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.EggRoll,
            LevelRequired = 7
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.MangoJuice,
            LevelRequired = 7
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.OrchidPerfume,
            LevelRequired = 8
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.CoconutOil,
            LevelRequired = 9
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.ScentedSoap,
            LevelRequired = 9
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.Sugar,
            LevelRequired = 10
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.SugarScrub,
            LevelRequired = 10
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.CrabBites,
            LevelRequired = 10
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.Ceviche,
            LevelRequired = 11
        });
        output.Add(new()
        {
            ItemName = TropicalItemList.TruffleFries,
            LevelRequired = 12
        });
        return output;
    }
    private static BasicList<ItemUnlockRule> GetUnlockRulesForCountry()
    {
        BasicList<ItemUnlockRule> output = [];
        output.Add(new()
        {
            ItemName = CountryItemList.Flour,
            LevelRequired = 3
        });
        output.Add(new() //can change for reals anyways
        {
            ItemName = CountryItemList.Biscuit,
            LevelRequired = 5
        });
        output.Add(new()
        {
            ItemName = CountryItemList.ApplePie,
            LevelRequired = 6
        });
        output.Add(new()
        {
            ItemName = CountryItemList.Sugar,
            LevelRequired = 6
        });
        output.Add(new()
        {
            ItemName = CountryItemList.CarrotCake,
            LevelRequired = 7
        });
        output.Add(new()
        {
            ItemName = CountryItemList.BlackberryTart,
            LevelRequired = 8
        });
        output.Add(new()
        {
            ItemName = CountryItemList.StrawberryShortCake,
            LevelRequired = 9
        });

        output.Add(new()
        {
            ItemName = CountryItemList.Butter,
            LevelRequired = 9
        });
        output.Add(new()
        {
            ItemName = CountryItemList.HerbButter,
            LevelRequired = 9
        });
        output.Add(new()
        {
            ItemName = CountryItemList.PeachYogurt,
            LevelRequired = 10
        });
        output.Add(new()
        {
            ItemName = CountryItemList.FarmersSoup,
            LevelRequired = 11
        });
        output.Add(new()
        {
            ItemName = CountryItemList.GranolaBar,
            LevelRequired = 15
        });
        output.Add(new()
        {
            ItemName = CountryItemList.Socks,
            LevelRequired = 14
        });
        output.Add(new()
        {
            ItemName = CountryItemList.Trousers,
            LevelRequired = 15
        });
        output.Add(new()
        {
            ItemName = CountryItemList.Blanket,
            LevelRequired = 16
        });
        return output;
    }
}