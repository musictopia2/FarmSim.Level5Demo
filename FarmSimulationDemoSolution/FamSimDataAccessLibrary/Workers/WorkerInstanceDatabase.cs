namespace FamSimDataAccessLibrary.Workers;
public class WorkerInstanceDatabase() : ListDataAccess<WorkerInstanceDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorkerRepository,
    IDocumentImporter<WorkerInstanceDocument>
{
    private readonly FarmKey _farm;
    public WorkerInstanceDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorkerInstances";
    Task IDocumentImporter<WorkerInstanceDocument>.ImportAsync(BasicList<WorkerInstanceDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<BasicList<UnlockModel>> IWorkerRepository.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm).Workers;
    }
    async Task IWorkerRepository.SaveAsync(BasicList<UnlockModel> data)
    {
        var list = await GetDocumentsAsync();
        list.GetSingleDocument(_farm).Workers = data;
        await UpsertRecordsAsync(list);
    }
}