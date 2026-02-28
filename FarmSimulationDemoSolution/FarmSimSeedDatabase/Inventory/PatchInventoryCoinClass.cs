namespace FarmSimSeedDatabase.Inventory;
internal static class PatchInventoryCoinClass
{
    public static async Task PatchInventoryForPlayer1Main(int howMany)
    {
        var list = FarmHelperClass.GetAllMainFarms();
        var farm = list.Single(x => x.PlayerName == PlayerList.Player1 && x.Theme == BuiltInThemesClass.Country);
        InventoryStockDatabase db = new();
        await db.IncreaseCoinAsync(farm, howMany);
    }
}