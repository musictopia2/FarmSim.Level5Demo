namespace FamSimDataAccessLibrary.Automation.Worksites;
public class WorksiteBaseRuleDatabase() : ListDataAccess <WorksiteBaseRuleDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IWorksiteBaseRulesProvider,
    IDocumentImporter<WorksiteBaseRuleDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "WorksiteBaseRule";
    async Task<BasicList<WorksiteBaseRuleModel>> IWorksiteBaseRulesProvider.GetRulesAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.Single(x => x.Theme == farm.Theme).Rules;
    }
    Task IDocumentImporter<WorksiteBaseRuleDocument>.ImportAsync(BasicList<WorksiteBaseRuleDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}