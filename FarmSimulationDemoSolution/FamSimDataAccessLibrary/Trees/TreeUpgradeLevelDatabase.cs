namespace FamSimDataAccessLibrary.Trees;
public class TreeUpgradeLevelDatabase() : ListDataAccess<TreeUpgradeLevelDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ITreeUpgradeTierRules,
    IDocumentImporter<TreeUpgradeLevelDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "TreeUpgradeLevel";
    async Task<BasicList<TreeUpgradeTierRule>> ITreeUpgradeTierRules.GetRulesAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Rules;
    }
    Task IDocumentImporter<TreeUpgradeLevelDocument>.ImportAsync(BasicList<TreeUpgradeLevelDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}