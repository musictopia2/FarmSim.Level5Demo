namespace FarmSimServicesLibrary.Factories;
public class AdvancedSettingsFactory : IAdvancedSettingsFactory
{
    AdvancedSettingsServicesContext IAdvancedSettingsFactory.GetAdvancedSettingsServices(FarmKey farm)
    {
        return new()
        {
            AdvancedSettingsProfile = new AdvancedSettingsProfileDatabase(farm)
        };
    }
}