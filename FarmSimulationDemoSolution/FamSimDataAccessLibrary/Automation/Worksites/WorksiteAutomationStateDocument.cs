namespace FamSimDataAccessLibrary.Automation.Worksites;
public class WorksiteAutomationStateDocument : IFarmDocumentModel, IFarmDocumentFactory<WorksiteAutomationStateDocument>
{
    public FarmKey Farm { get; set; }
    public BasicList<WorksiteAutomationStateModel> Worksites { get; set; } = [];
    public static WorksiteAutomationStateDocument CreateEmpty(FarmKey farm)
    {
        return new()
        {
            Farm = farm,
        };
    }
}