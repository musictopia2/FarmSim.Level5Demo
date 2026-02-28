namespace FamSimDataAccessLibrary.Automation.Crops;
public class CropBaseRuleDatabase() : ListDataAccess <CropBaseRuleDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, ICropBaseRulesProvider,
    IDocumentImporter<CropBaseRuleDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "CropBaseRule";
    async Task<BasicList<CropBaseRuleModel>> ICropBaseRulesProvider.GetRulesAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.Single(x => x.Theme == farm.Theme).Rules;
    }

    Task IDocumentImporter<CropBaseRuleDocument>.ImportAsync(BasicList<CropBaseRuleDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}