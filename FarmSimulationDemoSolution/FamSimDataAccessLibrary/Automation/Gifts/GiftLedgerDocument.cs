namespace FamSimDataAccessLibrary.Automation.Gifts;
public class GiftLedgerDocument
{
    public string PlayerId { get; set; } = "";
    public string ProfileId { get; set; } = "";
    public BasicList<GiftLedgerModel> Ledger { get; set; } = [];
}