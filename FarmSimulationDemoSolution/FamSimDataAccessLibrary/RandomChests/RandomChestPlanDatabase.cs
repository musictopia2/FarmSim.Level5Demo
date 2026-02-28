namespace FamSimDataAccessLibrary.RandomChests;
public class RandomChestPlanDatabase() : ListDataAccess<RandomChestPlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration,
    IDocumentImporter<RandomChestPlanDocument>
{
    private readonly FarmKey _farm;
    public RandomChestPlanDatabase(FarmKey farm) : this()
    {
        _farm = farm;
    }
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "RandomChestPlan";
    public async Task<RandomChestPlanDocument> GetPlanAsync()
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(_farm);
    }
    Task IDocumentImporter<RandomChestPlanDocument>.ImportAsync(BasicList<RandomChestPlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}