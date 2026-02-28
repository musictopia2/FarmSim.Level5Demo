namespace FamSimDataAccessLibrary.Automation.Trees;
public class TreeBaseRuleDatabase() : ListDataAccess <TreeBaseRuleDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ITreeBaseRulesProvider,
    IDocumentImporter<TreeBaseRuleDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "TreeBaseRule";

    async Task<BasicList<TreeBaseRuleModel>> ITreeBaseRulesProvider.GetRulesAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.Single(x => x.Theme == farm.Theme).Rules;
    }

    Task IDocumentImporter<TreeBaseRuleDocument>.ImportAsync(BasicList<TreeBaseRuleDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}