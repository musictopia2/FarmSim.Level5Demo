namespace FamSimDataAccessLibrary.Automation.Worksites;
public class WorksiteBaseRuleDocument
{
    public required string Theme { get; set; }
    public required BasicList<WorksiteBaseRuleModel> Rules { get; set; } = [];
}