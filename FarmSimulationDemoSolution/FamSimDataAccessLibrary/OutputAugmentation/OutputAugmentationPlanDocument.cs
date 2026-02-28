namespace FamSimDataAccessLibrary.OutputAugmentation;
public class OutputAugmentationPlanDocument : IFarmDocumentModel, IFarmDocumentFactory<OutputAugmentationPlanDocument>
{
    public FarmKey Farm { get; set; }
    public BasicList<OutputAugmentationPlanModel> Items { get; set; } = new();
    static OutputAugmentationPlanDocument IFarmDocumentFactory<OutputAugmentationPlanDocument>.CreateEmpty(FarmKey farm)
    {
        return new()
        {
            Farm = farm
        };
    }
}