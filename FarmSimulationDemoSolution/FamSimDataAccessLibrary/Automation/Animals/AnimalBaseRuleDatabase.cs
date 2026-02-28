namespace FamSimDataAccessLibrary.Automation.Animals;
public class AnimalBaseRuleDatabase() : ListDataAccess <AnimalBaseRuleDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAnimalBaseRulesProvider,
    IDocumentImporter<AnimalBaseRuleDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AnimalBaseRule";
    async Task<BasicList<AnimalBaseRuleModel>> IAnimalBaseRulesProvider.GetRulesAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.Single(x => x.Theme == farm.Theme).Rules;
    }

    Task IDocumentImporter<AnimalBaseRuleDocument>.ImportAsync(BasicList<AnimalBaseRuleDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}