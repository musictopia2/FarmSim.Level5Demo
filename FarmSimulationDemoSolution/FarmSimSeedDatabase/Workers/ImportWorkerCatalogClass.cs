namespace FarmSimSeedDatabase.Workers;
internal static class ImportWorkerCatalogClass
{
    private static EnumCatalogCategory _category = EnumCatalogCategory.Worker;
    private readonly static TimeSpan _duration = TimeSpan.FromDays(1);
    public static BasicList<CatalogOfferModel> GetWorkerOffers(FarmKey farm)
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
            TargetName = TropicalWorkerListClass.Toby,
            LevelRequired = 2,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(10),
            Category = _category
        });
        output.Add(new()
        {
            TargetName = TropicalWorkerListClass.George,
            LevelRequired = 4,
            Costs = FarmHelperClass.GetFreeCosts,
            Category= _category
        });
        output.Add(new()
        {
            TargetName = TropicalWorkerListClass.Kai,
            LevelRequired = 4,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(250),
            Duration = _duration,
            Category = _category
        });
        output.Add(new()
        {
            TargetName = TropicalWorkerListClass.Luna,
            LevelRequired = 8,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(3000),
            Category = _category
        });
        
        output.Add(new()
        {
            TargetName = TropicalWorkerListClass.Zazu,
            LevelRequired = 11,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(3000),
            Category = _category
        });
        
        output.Add(new()
        {
            TargetName = TropicalWorkerListClass.Ethan,
            LevelRequired = 12,
            Costs = FarmHelperClass.GetFreeCosts,
            Category = _category
        });
        
        output.Add(new()
        {
            TargetName = TropicalWorkerListClass.Fiona,
            LevelRequired = 18,
            Costs = FarmHelperClass.GetFreeCosts,
            Category = _category
        });
        output.Add(new()
        {
            TargetName = TropicalWorkerListClass.Kilo,
            LevelRequired = 18,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(900),
            Duration = _duration,
            Category = _category
        });
        return output;
    }
    private static BasicList<CatalogOfferModel> GetCatalogForCountry()
    {
        BasicList<CatalogOfferModel> output = [];
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Bob,
            LevelRequired = 8,
            Costs = FarmHelperClass.GetFreeCosts,
            Category = _category
        });
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Whiskers,
            LevelRequired = 8,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(1000),
            Duration = _duration,
            Category = _category
        });
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Alice,
            LevelRequired = 9,
            Costs = FarmHelperClass.GetFreeCosts,
            Category = _category
        });
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Mittens,
            LevelRequired = 9,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(3000),
            Category = _category
        });
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Baxter,
            LevelRequired = 10,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(300),
            Duration = _duration,
            Category = _category
        });
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Clara,
            LevelRequired = 12,
            Costs = FarmHelperClass.GetFreeCosts,
            Category = _category
        });
        
        
        
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Daniel,
            LevelRequired = 16,
            Costs = FarmHelperClass.GetFreeCosts,
            Category = _category
        });
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Emma,
            LevelRequired = 18,
            Costs = FarmHelperClass.GetFreeCosts,
            Category = _category
        });
        output.Add(new()
        {
            TargetName = CountryWorkerListClass.Rusty,
            LevelRequired = 16,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2500),
            Category = _category
        });
        return output;
    }
}