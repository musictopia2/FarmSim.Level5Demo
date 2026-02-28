namespace FamSimDataAccessLibrary.Rentals;
public class RentalInstanceDatabase()
    : ListDataAccess<RentalInstanceDocument>
        (DatabaseName, CollectionName, mm1.DatabasePath),
      ISqlDocumentConfiguration, IRentalProfile,
    IDocumentImporter<RentalInstanceDocument>
{
    private readonly FarmKey _farm;
    public RentalInstanceDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "RentalInstance";
    Task IDocumentImporter<RentalInstanceDocument>.ImportAsync(BasicList<RentalInstanceDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    async Task<BasicList<RentalInstanceModel>> IRentalProfile.LoadAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm).Rentals;
    }
    async Task IRentalProfile.SaveAsync(BasicList<RentalInstanceModel> rentals)
    {
        var list = await GetDocumentsAsync();
        list.GetSingleDocument(_farm).Rentals = rentals;
        await UpsertRecordsAsync(list);
    }
}