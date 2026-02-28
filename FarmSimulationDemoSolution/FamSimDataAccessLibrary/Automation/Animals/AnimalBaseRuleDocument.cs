namespace FamSimDataAccessLibrary.Automation.Animals;
public class AnimalBaseRuleDocument
{
    public required string Theme { get; set; }
    public required BasicList<AnimalBaseRuleModel> Rules { get; set; } = [];
}