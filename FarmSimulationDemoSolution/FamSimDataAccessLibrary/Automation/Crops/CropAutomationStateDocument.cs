namespace FamSimDataAccessLibrary.Automation.Crops;
public class CropAutomationStateDocument : IFarmDocumentModel, IFarmDocumentFactory<CropAutomationStateDocument>
{
    public FarmKey Farm { get; set; }
    public BasicList<CropAutomationStateModel> Crops { get; set; } = [];
    public static CropAutomationStateDocument CreateEmpty(FarmKey farm)
    {
        return new()
        {
            Farm = farm,
        };
    }
}