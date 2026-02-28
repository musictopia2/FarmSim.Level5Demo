namespace FamSimDataAccessLibrary.Automation.Upgrades;
public class AdvancedUpgradeAutomationPlanDatabase() : ListDataAccess <AdvancedUpgradeAutomationPlanDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAdvancedUpgradeAutomationPlanProvider,
    IDocumentImporter<AdvancedUpgradeAutomationPlanDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AdvancedUpgradeAutomationPlan";
    async Task<BasicList<AdvancedUpgradeAutomationPlanModel>> IAdvancedUpgradeAutomationPlanProvider.GetPlansAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.Single(x => x.Theme == farm.Theme).Tracks;
    }
    Task IDocumentImporter<AdvancedUpgradeAutomationPlanDocument>.ImportAsync(BasicList<AdvancedUpgradeAutomationPlanDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}