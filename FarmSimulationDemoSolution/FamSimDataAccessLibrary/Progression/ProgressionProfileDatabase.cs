namespace FamSimDataAccessLibrary.Progression;
public class ProgressionProfileDatabase() : ListDataAccess<ProgressionProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IProgressionProfile,
    IDocumentImporter<ProgressionProfileDocument>
{
    private readonly FarmKey _farm;
    public ProgressionProfileDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "ProgressionProfile";
    Task IDocumentImporter<ProgressionProfileDocument>.ImportAsync(BasicList<ProgressionProfileDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    public async Task<ProgressionProfileDocument> GetProfileAsync(FarmKey farm) //i think this is needed.
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm);
    }
    async Task<ProgressionProfileModel> IProgressionProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(_farm);
        return new()
        {
            Level = item.Level,
            CompletedGame = item.CompletedGame,
            PointsThisLevel = item.PointsThisLevel, 
        };
    }
    async Task IProgressionProfile.SaveAsync(ProgressionProfileModel profile)
    {
        var list = await GetDocumentsAsync();

        var current = list.GetSingleDocument(_farm);
        current.Level = profile.Level;
        current.PointsThisLevel = profile.PointsThisLevel;
        current.CompletedGame = profile.CompletedGame;
        await UpsertRecordsAsync(list);
    }
}