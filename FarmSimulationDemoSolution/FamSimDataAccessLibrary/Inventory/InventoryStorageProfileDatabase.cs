namespace FamSimDataAccessLibrary.Inventory;
public class InventoryStorageProfileDatabase() : ListDataAccess<InventoryStorageProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration,
    IInventoryProfile,
    IDocumentImporter<InventoryStorageProfileDocument>

{
    private readonly FarmKey _farm;
    public InventoryStorageProfileDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "InventoryStorageProfile";
    Task IDocumentImporter<InventoryStorageProfileDocument>.ImportAsync(BasicList<InventoryStorageProfileDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<InventoryStorageProfileModel> IInventoryProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(_farm);
        return new()
        {
            BarnSize = item.BarnSize,
            SiloSize = item.SiloSize,
            BarnLevel = item.BarnLevel,
            SiloLevel = item.SiloLevel
        };
    }
    async Task IInventoryProfile.SaveAsync(InventoryStorageProfileModel profile)
    {
        var list = await GetDocumentsAsync();
        var current = list.GetSingleDocument(_farm);
        current.SiloSize = profile.SiloSize;
        current.BarnSize = profile.BarnSize;
        current.BarnLevel = profile.BarnLevel;
        current.SiloLevel = profile.SiloLevel;
        await UpsertRecordsAsync(list);
    }
}