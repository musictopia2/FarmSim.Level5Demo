namespace FarmSimSeedDatabase.Animals;
public static class ImportAnimalCatalogClass
{
    private readonly static EnumCatalogCategory _category = EnumCatalogCategory.Animal;
    public static BasicList<CatalogOfferModel> GetAnimalOffers(FarmKey farm)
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
    readonly static TimeSpan _duration = TimeSpan.FromDays(3);
    private static BasicList<CatalogOfferModel> GetCatalogForTropical()
    {
        BasicList<CatalogOfferModel> output = [];
        output.Add(new()
        {
            TargetName = TropicalAnimalListClass.Dolphin,
            LevelRequired = 2,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = TropicalAnimalListClass.Dolphin,
            LevelRequired = 3,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(250) //this is where i do the balancing.
        });
        output.Add(new()
        {
            TargetName = TropicalAnimalListClass.Chicken,
            LevelRequired = 4,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = TropicalAnimalListClass.Chicken,
            LevelRequired = 5,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(300) //this is where i do the balancing.
        });
        
        output.Add(new()
        {
            TargetName = TropicalAnimalListClass.Boar,
            LevelRequired = 11,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = TropicalAnimalListClass.Boar,
            LevelRequired = 12,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(350) //this is where i do the balancing.
        });
        return output;
    }
    private static BasicList<CatalogOfferModel> GetCatalogForCountry()
    {
        BasicList<CatalogOfferModel> output = [];
        output.Add(new()
        {
            TargetName = CountryAnimalListClass.Cow,
            LevelRequired = 4,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryAnimalListClass.Cow,
            LevelRequired = 5,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(250)
        });

        output.Add(new()
        {
            TargetName = CountryAnimalListClass.Chicken,
            LevelRequired = 7,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryAnimalListClass.Chicken,
            LevelRequired = 8,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(300)
        });

        output.Add(new()
        {
            TargetName = CountryAnimalListClass.Goat,
            LevelRequired = 10,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryAnimalListClass.Goat,
            LevelRequired = 11,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(300)
        });
        
        output.Add(new()
        {
            TargetName = CountryAnimalListClass.Sheep,
            LevelRequired = 14,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryAnimalListClass.Sheep,
            LevelRequired = 15,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(350)
        });
        return output;
    }
}