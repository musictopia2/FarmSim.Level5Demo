namespace FamSimDataAccessLibrary.Automation.Crops;
public class CropBaseRuleDocument
{
    public required string Theme { get; set; }
    public required BasicList<CropBaseRuleModel> Rules { get; set; } = [];
}