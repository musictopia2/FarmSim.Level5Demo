
namespace FamSimDataAccessLibrary.Automation.Upgrades;
public class AdvancedUpgradeAutomationPlanDocument
{
    public required string Theme { get; set; } = "";
    public BasicList<AdvancedUpgradeAutomationPlanModel> Tracks { get; set; } = [];
}