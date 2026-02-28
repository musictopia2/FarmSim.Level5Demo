namespace FamSimDataAccessLibrary.Upgrades;
public class WorkshopCapacityUpgradePlanDatabase() : ListDataAccess<WorkshopCapacityUpgradePlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorkshopCapacityUpgradePlanProvider,
    IDocumentImporter<WorkshopCapacityUpgradePlanDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorkshopCapacityUpgradePlan";
    async Task<BasicList<WorkshopCapacityUpgradePlanModel>> IWorkshopCapacityUpgradePlanProvider.GetPlansAsync(FarmKey farm)
    {
        BasicList<WorkshopCapacityUpgradePlanDocument> list = await GetDocumentsAsync();
        var filters = list.GetDocuments(farm);
        BasicList<WorkshopCapacityUpgradePlanModel> output = [];
        foreach (var item in filters)
        {
            output.Add(new()
            {
                Upgrades = item.Upgrades,
                WorkshopName = item.WorkshopName
            });
        }
        return output;
    }
    Task IDocumentImporter<WorkshopCapacityUpgradePlanDocument>.ImportAsync(BasicList<WorkshopCapacityUpgradePlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
    public async Task<BasicList<WorkshopCapacityUpgradePlanDocument>> GetUpgradesAsync(FarmKey farm)
    {
        BasicList<WorkshopCapacityUpgradePlanDocument> list = await GetDocumentsAsync();
        return list.GetDocuments(farm);
    }
}