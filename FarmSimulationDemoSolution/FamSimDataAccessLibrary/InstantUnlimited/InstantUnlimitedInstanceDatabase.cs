namespace FamSimDataAccessLibrary.InstantUnlimited;
public class InstantUnlimitedInstanceDatabase() : ListDataAccess<InstantUnlimitedInstanceDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IInstantUnlimitedProfile,
    IDocumentImporter<InstantUnlimitedInstanceDocument>

{
    private readonly FarmKey _farm;
    public InstantUnlimitedInstanceDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "InstantUnlimitedInstance";
    //hopefully no problem leaving it here.
    public async Task<BasicList<UnlockModel>> GetUnlockedItems(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Items.Where(x => x.Unlocked).ToBasicList();
    }
    Task IDocumentImporter<InstantUnlimitedInstanceDocument>.ImportAsync(BasicList<InstantUnlimitedInstanceDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<BasicList<UnlockModel>> IInstantUnlimitedProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm).Items.ToBasicList();
    }
    async Task IInstantUnlimitedProfile.SaveAsync(BasicList<UnlockModel> list)
    {
        var temps = await GetDocumentsAsync();
        temps.GetSingleDocument(_farm).Items = list;
        await UpsertRecordsAsync(temps);
    }
}