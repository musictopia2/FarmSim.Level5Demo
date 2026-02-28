namespace FamSimDataAccessLibrary.Quests;
public class QuestProfileDocument : IFarmDocumentModel
{
    required public FarmKey Farm { get; init; }
    public BasicList<QuestInstanceModel> Quests { get; set; } = []; //must be blank since its resetting.
}