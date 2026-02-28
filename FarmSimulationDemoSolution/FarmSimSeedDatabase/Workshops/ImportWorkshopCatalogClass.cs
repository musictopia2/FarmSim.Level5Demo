namespace FarmSimSeedDatabase.Workshops;
internal static class ImportWorkshopCatalogClass
{
    private readonly static EnumCatalogCategory _category = EnumCatalogCategory.Workshop;
    private readonly static TimeSpan _duration = TimeSpan.FromDays(3);
    public static BasicList<CatalogOfferModel> GetWorkshopOffers(FarmKey farm)
    {
        if (farm.Theme == BuiltInThemesClass.Tropical)
        {
            return GetCatalogForTropical();
        }
        if (farm.Theme == BuiltInThemesClass.Country)
        {
            return GetCatalogForCountry();
        }
        throw new CustomBasicException("Not Supported");
    }
    private static BasicList<CatalogOfferModel> GetCatalogForTropical()
    {
        BasicList<CatalogOfferModel> output = [];
        output.Add(new()
        {
            TargetName = TropicalWorkshopList.HuluHit,
            LevelRequired = 2,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = TropicalWorkshopList.HuluHit,
            LevelRequired = 3,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(150) //this is where i do the balancing.
        });
        
        output.Add(new()
        {
            TargetName = TropicalWorkshopList.SushiStand,
            LevelRequired = 3,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = TropicalWorkshopList.SushiStand,
            LevelRequired = 5,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(180),
            Duration = _duration
        });
        output.Add(new()
        {
            TargetName = TropicalWorkshopList.Grill,
            LevelRequired = 4,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });

        output.Add(new()
        {
            TargetName = TropicalWorkshopList.Grill,
            LevelRequired = 5,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(200),
            Duration = _duration
        });

        output.Add(new()
        {
            TargetName = TropicalWorkshopList.ArtisanWorkshop,
            LevelRequired = 8,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });

        output.Add(new()
        {
            TargetName = TropicalWorkshopList.ArtisanWorkshop,
            LevelRequired = 9,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(230),
            Duration = _duration
        });


        output.Add(new()
        {
            TargetName = TropicalWorkshopList.Mill,
            LevelRequired = 9,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });

        output.Add(new()
        {
            TargetName = TropicalWorkshopList.Mill,
            LevelRequired = 10,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(250),
            Duration = _duration
        });

        output.Add(new()
        {
            TargetName = TropicalWorkshopList.BeachfrontKitchen,
            LevelRequired = 11,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = TropicalWorkshopList.BeachfrontKitchen,
            LevelRequired = 12,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(260) //this is where i do the balancing.
        });
        return output;
    }
    private static BasicList<CatalogOfferModel> GetCatalogForCountry()
    {
        BasicList<CatalogOfferModel> output = [];
        output.Add(new()
        {
            TargetName = CountryWorkshopList.Windmill,
            LevelRequired = 3,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryWorkshopList.Windmill,
            LevelRequired = 8,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(400),
        });
        
        output.Add(new()
        {
            TargetName = CountryWorkshopList.PastryOven,
            LevelRequired = 5,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryWorkshopList.PastryOven,
            LevelRequired = 6,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(180)
        });

        output.Add(new()
        {
            TargetName = CountryWorkshopList.Dairy,
            LevelRequired = 9,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryWorkshopList.Dairy,
            LevelRequired = 10,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(200)
        });
       

        output.Add(new()
        {
            TargetName = CountryWorkshopList.StovetopOven,
            LevelRequired = 11,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryWorkshopList.StovetopOven,
            LevelRequired = 12,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(230),
            Duration = _duration
        });
        
        output.Add(new()
        {
            TargetName = CountryWorkshopList.Loom,
            LevelRequired = 14,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryWorkshopList.Loom,
            LevelRequired = 14,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(250)
        });
        return output;
    }
}