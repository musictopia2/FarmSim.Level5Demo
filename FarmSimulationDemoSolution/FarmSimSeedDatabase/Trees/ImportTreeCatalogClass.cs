namespace FarmSimSeedDatabase.Trees;
public static class ImportTreeCatalogClass
{
    private static EnumCatalogCategory _category = EnumCatalogCategory.Tree;
    private static readonly TimeSpan _duration = TimeSpan.FromDays(3);
    public static BasicList<CatalogOfferModel> GetTreeOffers(FarmKey farm)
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
            TargetName = TropicalTreeListClass.Coconut,
            LevelRequired = 1,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        
        output.Add(new()
        {
            TargetName = TropicalTreeListClass.Mango,
            LevelRequired = 7,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = TropicalTreeListClass.Mango,
            LevelRequired = 8,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(300)
        });
        output.Add(new()
        {
            TargetName = TropicalTreeListClass.Mango,
            LevelRequired = 8,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(2500)
        });
        output.Add(new()
        {
            TargetName = TropicalTreeListClass.Lime,
            LevelRequired = 10,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = TropicalTreeListClass.Lime,
            LevelRequired = 14,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(400) //this is where i do the balancing.
        });
        output.Add(new()
        {
            TargetName = TropicalTreeListClass.Lime,
            LevelRequired = 14,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(3000) //this is where i do the balancing.
        });
        return output;
    }
    private static BasicList<CatalogOfferModel> GetCatalogForCountry()
    {
        BasicList<CatalogOfferModel> output = [];
        output.Add(new()
        {
            TargetName = CountryTreeListClass.Apple, //no option for second apple tree.
            LevelRequired = 1,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        TimeSpan duration = TimeSpan.FromHours(2);
        output.Add(new()
        {
            TargetName = CountryTreeListClass.Peach,
            LevelRequired = 10,
            Category = _category,
            Costs = FarmHelperClass.GetFreeCosts
        });
        output.Add(new()
        {
            TargetName = CountryTreeListClass.Peach,
            LevelRequired = 10,
            Category = _category,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(400),
        });
        output.Add(new()
        {
            TargetName = CountryTreeListClass.Peach,
            LevelRequired = 10,
            Category = _category,
            Duration = _duration,
            Costs = FarmHelperClass.GetCoinOnlyDictionary(3500),
        });
        return output;
    }
}