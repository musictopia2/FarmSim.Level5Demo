namespace FamSimDataAccessLibrary.Automation.Gifts;
public class GiftLedgerDatabase() : ListDataAccess<GiftLedgerDocument>
    (DatabaseName, CollectionName, mm1.DatabasePath),
    ISqlDocumentConfiguration, IGiftLedgerService
{
    public static string DatabaseName => mm1.DatabaseName;
    public static string CollectionName => "GiftLedger";
    async Task IGiftLedgerService.DepositAsync(string playerId, string profileId, int amountDeposited)
    {
        var list = await GetDocumentsAsync();
        GiftLedgerModel item = new()
        {
            Amount = amountDeposited,
            DateOfEvent = DateTime.Now
        };
        var document = list.SingleOrDefault(x => x.PlayerId == playerId && x.ProfileId == profileId);
        if (document is null)
        {
            document = new()
            {
                PlayerId = playerId,
                ProfileId = profileId,
                Ledger = [item]
            };
            list.Add(document);
            await UpsertRecordsAsync(list);
            return;
        }
        document.Ledger.Add(item);
        await UpsertRecordsAsync(list);
    }
    async Task<BasicList<GiftLedgerModel>> IGiftLedgerService.LoadAsync(string playerId, string profileId)
    {
        var list = await GetDocumentsAsync();
        var document = list.Single(x => x.PlayerId == playerId && x.ProfileId == profileId);
        return document.Ledger;
    }
    async Task IGiftLedgerService.UseGiftAsync(FarmKey farm, int amountUsed)
    {
        var list = await GetDocumentsAsync();
        var document = list.Single(x => x.PlayerId == farm.PlayerName && x.ProfileId == farm.ProfileId);

        GiftLedgerModel item = new()
        {
            Amount = amountUsed * -1,
            DateOfEvent = DateTime.Now,
            Theme = farm.Theme
        };
        document.Ledger.Add(item);
        await UpsertRecordsAsync(list);
    }
}