namespace FamSimDataAccessLibrary.Animals;
public class AnimalUpgradeLevelDatabase() : ListDataAccess<AnimalUpgradeLevelDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IAnimalUpgradeTierRule,
    IDocumentImporter<AnimalUpgradeLevelDocument>
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "AnimalUpgradeLevel";
    async Task<BasicList<AnimalUpgradeTierRule>> IAnimalUpgradeTierRule.GetRulesAsync(FarmKey farm)
    {
        var list = await GetDocumentsAsync();
        return list.GetSingleDocument(farm).Rules;
    }
    Task IDocumentImporter<AnimalUpgradeLevelDocument>.ImportAsync(BasicList<AnimalUpgradeLevelDocument> documents)
    {
        return UpsertRecordsAsync(documents);
    }
}