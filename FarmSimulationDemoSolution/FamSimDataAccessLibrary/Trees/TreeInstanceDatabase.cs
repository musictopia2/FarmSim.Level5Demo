namespace FamSimDataAccessLibrary.Trees;
public class TreeInstanceDatabase() : ListDataAccess<TreeInstanceDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ITreeRepository,
    IDocumentImporter<TreeInstanceDocument>

{
    private readonly FarmKey _farm;
    public TreeInstanceDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "TreeInstances";
    Task IDocumentImporter<TreeInstanceDocument>.ImportAsync(BasicList<TreeInstanceDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }

    async Task<BasicList<TreeAutoResumeModel>> ITreeRepository.LoadAsync()
    {
        var firsts = await GetDocumentsAsync();
        BasicList<TreeAutoResumeModel> output = firsts.GetSingleDocument(_farm).Trees;
        return output;
    }

    async Task ITreeRepository.SaveAsync(BasicList<TreeAutoResumeModel> list)
    {
        var firsts = await GetDocumentsAsync();
        var item = firsts.GetSingleDocument(_farm);
        item.Trees = list;
        await UpsertRecordsAsync(firsts);
    }

}