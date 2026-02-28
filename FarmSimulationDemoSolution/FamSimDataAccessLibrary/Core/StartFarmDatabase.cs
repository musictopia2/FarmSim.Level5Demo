namespace FamSimDataAccessLibrary.Core;
public class StartFarmDatabase() : ListDataAccess<FarmKey>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IDocumentImporter<FarmKey>
    , IStartFarmRegistry

{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "Start";
    async Task IDocumentImporter<FarmKey>.ImportAsync(BasicList<FarmKey> documents)
    {
        await UpsertRecordsAsync(documents);
    }
    async Task<BasicList<FarmKey>> IStartFarmRegistry.GetFarmsAsync()
    {
        var list = await GetDocumentsAsync();
        return list;
    }

}