namespace FarmSimSeedDatabase.Inventory;
public static class ImportInventoryStorageProfileClass
{
    public static async Task ImportInventoryProfilesAsync()
    {
        //for this version, do the same for both players.
        var farms = FarmHelperClass.GetAllBaselineFarms();
        InventoryStorageUpgradePlanDatabase others = new();

        IDocumentImporter<InventoryStorageProfileDocument> db = new InventoryStorageProfileDatabase();
        BasicList<InventoryStorageProfileDocument> list = [];
        foreach (var farm in farms)
        {
            var upgrades = await others.GetUpgradesAsync(farm.ProfileId);
            InventoryStorageProfileDocument document = new()
            {
                Farm = farm,
                BarnLevel = 0,
                SiloLevel = 0,
                BarnSize = upgrades.BarnUpgrades.First().Size,
                SiloSize = upgrades.SiloUpgrades.First().Size
            };
            list.Add(document);
        }

        farms = FarmHelperClass.GetAllCoinFarms();
        foreach (var farm in farms)
        {
            InventoryStorageProfileDocument document = new()
            {
                Farm = farm,
                BarnLevel = 0,
                SiloLevel = 0,
                BarnSize = 1200, //hopefully enough.
                SiloSize = 1200
            };
            list.Add(document);
        }
        await db.ImportAsync(list);
    }
}