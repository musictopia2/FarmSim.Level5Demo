namespace FamSimDataAccessLibrary.Workshops;
public class WorkshopInstanceDatabase() : ListDataAccess<WorkshopInstanceDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorkshopRespository,
    IDocumentImporter<WorkshopInstanceDocument>
{
    private readonly FarmKey _farm;
    public WorkshopInstanceDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorkshopInstances";
    Task IDocumentImporter<WorkshopInstanceDocument>.ImportAsync(BasicList<WorkshopInstanceDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<BasicList<WorkshopAutoResumeModel>> IWorkshopRespository.LoadAsync()
    {
        var firsts = await GetDocumentsAsync();
        BasicList<WorkshopAutoResumeModel> output = firsts.GetSingleDocument(_farm).Workshops;
        return output;
    }
    async Task IWorkshopRespository.SaveAsync(BasicList<WorkshopAutoResumeModel> workshops)
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(_farm);
        item.Workshops = workshops;
        await UpsertRecordsAsync(list);
    }
}