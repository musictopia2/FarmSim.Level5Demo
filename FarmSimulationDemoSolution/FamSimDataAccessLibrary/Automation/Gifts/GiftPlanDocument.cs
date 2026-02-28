namespace FamSimDataAccessLibrary.Automation.Gifts;
public class GiftPlanDocument
{
    public string ProfileId { get; set; } = "";
    public required GiftPlanModel Plan { get; set; }
}