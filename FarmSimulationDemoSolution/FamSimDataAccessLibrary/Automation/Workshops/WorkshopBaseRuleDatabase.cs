namespace FamSimDataAccessLibrary.Automation.Workshops;
public class WorkshopBaseRuleDatabase() : ListDataAccess <WorkshopBaseRuleDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorkshopBaseRulesProvider,
    IDocumentImporter<WorkshopBaseRuleDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorkshopBaseRule";
    async Task<BasicList<WorkshopItemBaseRuleModel>> IWorkshopBaseRulesProvider.GetRulesAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.Single(x => x.Theme == farm.Theme).Rules;
    }
    Task IDocumentImporter<WorkshopBaseRuleDocument>.ImportAsync(BasicList<WorkshopBaseRuleDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}