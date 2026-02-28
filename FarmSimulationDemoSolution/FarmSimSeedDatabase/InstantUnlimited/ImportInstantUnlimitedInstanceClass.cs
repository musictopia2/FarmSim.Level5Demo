namespace FarmSimSeedDatabase.InstantUnlimited;
public static class ImportInstantUnlimitedInstanceClass
{
    private static ICatalogDataSource _catalogOfferDatabase = null!;
    public static async Task ImportInstantUnlimitedAsync()
    {
        _catalogOfferDatabase = new CatalogOfferDatabase();
        BasicList<InstantUnlimitedInstanceDocument> list = [];
        var firsts = FarmHelperClass.GetAllBaselineFarms();
        foreach (var item in firsts)
        {
            list.Add(await CreateBaselineInstanceAsync(item));
        }

        list.AddRange(InstantUnlimitedInstanceDocument.PopulateEmptyForCoins());

        IDocumentImporter<InstantUnlimitedInstanceDocument> db = new InstantUnlimitedInstanceDatabase();
        await db.ImportAsync(list);
    }
    
    private static async Task<InstantUnlimitedInstanceDocument> CreateBaselineInstanceAsync(FarmKey farm)
    {
        BasicList<UnlockModel> list = [];
        var offers = await _catalogOfferDatabase.GetCatalogAsync(farm, EnumCatalogCategory.InstantUnlimited);
        foreach (var item in offers)
        {
            bool unlocked = item.Costs.Count == 0;
            list.Add(new()
            {
                Name = item.TargetName,
                Unlocked = unlocked
            });
        }
        return new InstantUnlimitedInstanceDocument
        {
            Farm = farm,
            Items = list
        };
    }
}