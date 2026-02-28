namespace FamSimDataAccessLibrary.Scenarios;
public class ScenarioProfileDatabase() : ListDataAccess<ScenarioProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IScenarioProfile,
    IDocumentImporter<ScenarioProfileDocument>
{
    private readonly FarmKey _farm;
    public ScenarioProfileDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "ScenarioProfile";
    public async Task<BasicList<ScenarioProfileDocument>> LoadAllAsync()
    {
        return await GetDocumentsAsync();
    }
    Task IDocumentImporter<ScenarioProfileDocument>.ImportAsync(BasicList<ScenarioProfileDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<ScenarioProfileModel?> IScenarioProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm).Scenario;
    }
    async Task IScenarioProfile.SaveAsync(ScenarioProfileModel scenario)
    {
        var list = await GetDocumentsAsync();
        list.GetSingleDocument(_farm).Scenario = scenario;
        await UpsertRecordsAsync(list);
    }
}