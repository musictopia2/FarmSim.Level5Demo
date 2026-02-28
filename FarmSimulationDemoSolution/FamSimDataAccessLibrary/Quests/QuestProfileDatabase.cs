namespace FamSimDataAccessLibrary.Quests;
public class QuestProfileDatabase() : ListDataAccess<QuestProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IQuestProfile,
    IDocumentImporter<QuestProfileDocument>
{
    private readonly FarmKey _farm;
    public QuestProfileDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "QuestProfile";
    Task IDocumentImporter<QuestProfileDocument>.ImportAsync(BasicList<QuestProfileDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<BasicList<QuestInstanceModel>> IQuestProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm).Quests;
    }
    async Task IQuestProfile.SaveAsync(BasicList<QuestInstanceModel> quests)
    {
        var list = await GetDocumentsAsync();
        list.GetSingleDocument(_farm).Quests = quests;
        await UpsertRecordsAsync(list);
    }
}