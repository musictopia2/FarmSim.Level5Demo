namespace FamSimDataAccessLibrary.Rules;

public class FarmRulesDatabase() : ListDataAccess<FarmRuleModel>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration,
    IFarmRulesProvider
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "FarmRules";
    async Task<EnumRuleCategory> IFarmRulesProvider.GetRulesAsync(string playerName)
    {
        var list = await GetDocumentsAsync();
        var item = list.SingleOrDefault(x => x.PlayerName == playerName);
        if (item is null)
        {
            return EnumRuleCategory.NotChosen;
        }
        return item.CategoryChosen;
    }
    async Task IFarmRulesProvider.SaveRulesAsync(string playerName, EnumRuleCategory category)
    {
        var list = await GetDocumentsAsync();
        var existing = list.SingleOrDefault(x => x.PlayerName == playerName);

        if (existing is not null &&
            existing.CategoryChosen != EnumRuleCategory.NotChosen &&
            existing.CategoryChosen != category)
            throw new CustomBasicException($"Farm rules already chosen for {playerName}.");

        var rule = new FarmRuleModel { PlayerName = playerName, CategoryChosen = category };
        UpsertItem(list, rule, x => x.PlayerName == playerName);

        await UpsertRecordsAsync(list);
    }
}