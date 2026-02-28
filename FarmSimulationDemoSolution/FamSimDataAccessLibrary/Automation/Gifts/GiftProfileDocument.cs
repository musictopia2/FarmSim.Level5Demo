namespace FamSimDataAccessLibrary.Automation.Gifts;
public class GiftProfileDocument : IFarmDocumentModel
{
    public FarmKey Farm { get; set; }
    public required GiftProfileModel Profile { get; set; }
}