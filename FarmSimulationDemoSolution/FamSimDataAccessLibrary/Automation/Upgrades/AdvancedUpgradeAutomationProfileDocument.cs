namespace FamSimDataAccessLibrary.Automation.Upgrades;
public class AdvancedUpgradeAutomationProfileDocument : IFarmDocumentModel, IFarmDocumentFactory<AdvancedUpgradeAutomationProfileDocument>
{
    public required FarmKey Farm { get; set; }
    public BasicList<AdvancedUpgradeAutomationOwnedModel> Owned { get; set; } = [];
    public static AdvancedUpgradeAutomationProfileDocument CreateEmpty(FarmKey farm)
    {
        return new()
        {
            Farm = farm
        };
    }
}