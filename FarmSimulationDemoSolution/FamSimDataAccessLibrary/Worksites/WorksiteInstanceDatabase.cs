namespace FamSimDataAccessLibrary.Worksites;
public class WorksiteInstanceDatabase() : ListDataAccess<WorksiteInstanceDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorksiteRepository,
    IDocumentImporter<WorksiteInstanceDocument>
{
    private readonly FarmKey _farm;
    public WorksiteInstanceDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorksiteInstances";
    Task IDocumentImporter<WorksiteInstanceDocument>.ImportAsync(BasicList<WorksiteInstanceDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<BasicList<WorksiteAutoResumeModel>> IWorksiteRepository.LoadAsync()
    {
        var firsts = await GetDocumentsAsync();
        BasicList<WorksiteAutoResumeModel> output = firsts.GetSingleDocument(_farm).Worksites;
        return output;
    }
    async Task IWorksiteRepository.SaveAsync(BasicList<WorksiteAutoResumeModel> worksites)
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(_farm);
        item.Worksites = worksites;
        await UpsertRecordsAsync(list);
    }
}