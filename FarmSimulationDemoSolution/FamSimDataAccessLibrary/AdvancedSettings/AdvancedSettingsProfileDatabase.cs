namespace FamSimDataAccessLibrary.AdvancedSettings;
public class AdvancedSettingsProfileDatabase() : ListDataAccess<AdvancedSettingsProfileDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAdvancedSettingsProfile,
    IDocumentImporter<AdvancedSettingsProfileDocument>
{
    private readonly FarmKey _farm;
    public AdvancedSettingsProfileDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AdvancedSettingsProfile";
    Task IDocumentImporter<AdvancedSettingsProfileDocument>.ImportAsync(BasicList<AdvancedSettingsProfileDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<AdvancedSettingsProfileModel> IAdvancedSettingsProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm).Settings;
    }
    async Task IAdvancedSettingsProfile.SaveAsync(AdvancedSettingsProfileModel settings)
    {
        var list = await GetDocumentsAsync();
        list.GetSingleDocument(_farm).Settings = settings;
        await UpsertRecordsAsync(list);
    }
}