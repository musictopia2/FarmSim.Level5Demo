namespace FarmSimServicesLibrary.Factories;
public class AdvancedUpgradeAutomationFactory : IAdvancedUpgradesAutomationFactory
{
    UpgradeAutomationServicesContext IAdvancedUpgradesAutomationFactory.GetUpgradeServices(FarmKey farm)
    {
        return new()
        {
            AdvancedUpgradeAutomationPlanProvider = new AdvancedUpgradeAutomationPlanDatabase(),
            AdvancedUpgradeAutomationProfile = new AdvancedUpgradeAutomationProfileDatabase(farm)
        };
    }
}