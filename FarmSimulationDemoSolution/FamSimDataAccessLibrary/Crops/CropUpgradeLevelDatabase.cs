namespace FamSimDataAccessLibrary.Crops;
public class CropUpgradeLevelDatabase() : ListDataAccess<CropUpgradeLevelDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ICropUpgradeTierRules,
    IDocumentImporter<CropUpgradeLevelDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "CropUpgradeLevel";
    async Task<BasicList<CropUpgradeTierRule>> ICropUpgradeTierRules.GetRulesAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Rules;
    }
    Task IDocumentImporter<CropUpgradeLevelDocument>.ImportAsync(BasicList<CropUpgradeLevelDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}