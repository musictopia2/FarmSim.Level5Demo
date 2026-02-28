namespace FamSimDataAccessLibrary.Progression;
public class WorkshopProgressionPlanDatabase() : ListDataAccess<WorkshopProgressionPlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorkshopProgressionPlanProvider,
    IDocumentImporter<WorkshopProgressionPlanDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorkshopProgressionPlan";
    async Task<BasicList<ItemUnlockRule>> IWorkshopProgressionPlanProvider.GetPlanAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).UnlockRules;
    }
    Task IDocumentImporter<WorkshopProgressionPlanDocument>.ImportAsync(BasicList<WorkshopProgressionPlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    public async Task<WorkshopProgressionPlanDocument> GetPlanAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm);
    }
}