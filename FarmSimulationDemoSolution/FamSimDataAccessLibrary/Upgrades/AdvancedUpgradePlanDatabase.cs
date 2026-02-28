namespace FamSimDataAccessLibrary.Upgrades;
public class AdvancedUpgradePlanDatabase() : ListDataAccess<AdvancedUpgradePlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAdvancedUpgradePlanProvider,
    IDocumentImporter<AdvancedUpgradePlanDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AdvancedUpgradePlan";
    async Task<BasicList<AdvancedUpgradePlanModel>> IAdvancedUpgradePlanProvider.GetPlansAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Upgrades;
    }
    Task IDocumentImporter<AdvancedUpgradePlanDocument>.ImportAsync(BasicList<AdvancedUpgradePlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}