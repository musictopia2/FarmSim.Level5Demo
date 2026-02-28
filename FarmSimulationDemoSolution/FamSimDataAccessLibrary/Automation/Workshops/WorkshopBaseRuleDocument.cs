namespace FamSimDataAccessLibrary.Automation.Workshops;
public class WorkshopBaseRuleDocument
{
    public required string Theme { get; set; }
    public required BasicList<WorkshopItemBaseRuleModel> Rules { get; set; } = [];
}