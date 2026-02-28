namespace FamSimDataAccessLibrary.Achievements;
public class AchievementProfileDatabase() : ListDataAccess<AchievementProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAchievementProfile,
    IDocumentImporter<AchievementProfileDocument>
{
    private readonly FarmKey _farm;
    public AchievementProfileDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AchievementProfile";
    Task IDocumentImporter<AchievementProfileDocument>.ImportAsync(BasicList<AchievementProfileDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<AchievementProfileModel> IAchievementProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm).Profile;
    }
    async Task IAchievementProfile.SaveAsync(AchievementProfileModel profile)
    {
        var list = await GetDocumentsAsync();
        list.GetSingleDocument(_farm).Profile = profile;
        await UpsertRecordsAsync(list);
    }
}