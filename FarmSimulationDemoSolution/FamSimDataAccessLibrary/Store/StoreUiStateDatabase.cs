namespace FamSimDataAccessLibrary.Store;
public class StoreUiStateDatabase() : ListDataAccess<StoreUiStateDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IStoreUiStateRepository,
    IDocumentImporter<StoreUiStateDocument>
{
    private readonly FarmKey _farm;
    public StoreUiStateDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "StoreUiState";
    Task IDocumentImporter<StoreUiStateDocument>.ImportAsync(BasicList<StoreUiStateDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<EnumCatalogCategory> IStoreUiStateRepository.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm).LastCategory;
    }
    async Task IStoreUiStateRepository.SaveAsync(EnumCatalogCategory category)
    {
        var list = await GetDocumentsAsync();
        list.GetSingleDocument(_farm).LastCategory = category;
        await UpsertRecordsAsync(list);
    }
}