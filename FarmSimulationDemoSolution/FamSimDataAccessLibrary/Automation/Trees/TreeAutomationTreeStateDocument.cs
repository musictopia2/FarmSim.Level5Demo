namespace FamSimDataAccessLibrary.Automation.Trees;
public class TreeAutomationTreeStateDocument : IFarmDocumentModel, IFarmDocumentFactory<TreeAutomationTreeStateDocument>
{
    public FarmKey Farm { get; set; }
    public BasicList<TreeAutomationStateModel> Trees { get; set; } = [];
    public static TreeAutomationTreeStateDocument CreateEmpty(FarmKey farm)
    {
        return new()
        {
            Farm = farm,
        };
    }
}