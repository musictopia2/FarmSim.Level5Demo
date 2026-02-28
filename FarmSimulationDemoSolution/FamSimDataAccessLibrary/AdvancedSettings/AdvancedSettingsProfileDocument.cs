namespace FamSimDataAccessLibrary.AdvancedSettings;
public class AdvancedSettingsProfileDocument : IFarmDocumentModel
{
    public required FarmKey Farm { get; set; }
    public AdvancedSettingsProfileModel Settings { get; set; } = new();
    public static BasicList<AdvancedSettingsProfileDocument> PopulateBlankSettings(BasicList<FarmKey> list)
    {
        BasicList<AdvancedSettingsProfileDocument> output = [];
        list.ForEach(x =>
        {
            output.Add(new()
            {
                Farm = x
            });
        });
        return output;
    }
}