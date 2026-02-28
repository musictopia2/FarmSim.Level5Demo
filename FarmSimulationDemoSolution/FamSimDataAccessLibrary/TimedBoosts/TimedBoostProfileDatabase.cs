namespace FamSimDataAccessLibrary.TimedBoosts;
public class TimedBoostProfileDatabase() : ListDataAccess<TimedBoostProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ITimedBoostProfile,
    IDocumentImporter<TimedBoostProfileDocument>
{
    private readonly FarmKey _farm;

    public TimedBoostProfileDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "TimedBoostProfile";
    Task IDocumentImporter<TimedBoostProfileDocument>.ImportAsync(BasicList<TimedBoostProfileDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<TimedBoostProfileModel> ITimedBoostProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(_farm);
        return new()
        {
            Active = item.Active,
            Credits = item.Credits,
        };
    }
    async Task ITimedBoostProfile.SaveAsync(TimedBoostProfileModel model)
    {
        var list = await GetDocumentsAsync();
        var item = list.GetSingleDocument(_farm);
        item.Active = model.Active;
        item.Credits = model.Credits;
        await UpsertRecordsAsync(list);
    }
}