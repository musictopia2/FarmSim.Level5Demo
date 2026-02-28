namespace FamSimDataAccessLibrary.Automation.Workshops;
public class WorkshopAutomationBuildingLaneStateDocument : IFarmDocumentModel, IFarmDocumentFactory<WorkshopAutomationBuildingLaneStateDocument>
{
    public FarmKey Farm { get; set; }
    public BasicList<WorkshopAutomationBuildingLaneStateModel> Workshops { get; set; } = [];
    public static WorkshopAutomationBuildingLaneStateDocument CreateEmpty(FarmKey farm)
    {
        return new()
        {
            Farm = farm,
        };
    }
}