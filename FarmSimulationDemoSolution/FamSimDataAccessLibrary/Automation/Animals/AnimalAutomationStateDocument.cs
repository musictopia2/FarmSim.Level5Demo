namespace FamSimDataAccessLibrary.Automation.Animals;
public class AnimalAutomationStateDocument : IFarmDocumentModel, IFarmDocumentFactory<AnimalAutomationStateDocument>
{
    public FarmKey Farm { get; set; }
    public BasicList<AnimalAutomationStateModel> Animals { get; set; } = [];
    public static AnimalAutomationStateDocument CreateEmpty(FarmKey farm)
    {
        return new()
        {
            Farm = farm,
        };
    }
}