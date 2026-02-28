namespace FamSimDataAccessLibrary.Automation.Trees;
public class TreeBaseRuleDocument
{
    public required string Theme { get; set; }
    public required BasicList<TreeBaseRuleModel> Rules { get; set; } = [];
}