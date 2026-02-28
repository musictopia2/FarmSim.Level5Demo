namespace FamSimDataAccessLibrary.Inventory;
public class InventoryStockDatabase() : ListDataAccess<InventoryStockDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration,
    IInventoryRepository, IInventoryStarterRepository,
    IDocumentImporter<InventoryStockDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "InventoryStock";
    public async Task IncreaseCoinAsync(FarmKey farm, int coin)
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(farm);
        int value = item.Current[CurrencyKeys.Coin];
        value += coin;
        item.Current[CurrencyKeys.Coin] = value;
        await UpsertRecordsAsync(list);
    }
    async Task<Dictionary<string, int>> IInventoryStarterRepository.GetBaseLineAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Baseline;
    }
    Task IDocumentImporter<InventoryStockDocument>.ImportAsync(BasicList<InventoryStockDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<Dictionary<string, int>> IInventoryRepository.LoadAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.Single(x => x.Farm.Equals(farm)).Current;
    }
    async Task IInventoryRepository.SaveAsync(FarmKey farm, Dictionary<string, int> items)
    {
        var list = await GetDocumentsAsync();

        var current = list.Single(x => x.Farm.Equals(farm));
        current.Current = items;
        await UpsertRecordsAsync(list);
    }
}