namespace FarmSimSeedDatabase.OutputAugmentation;
public static class CountryAugmentationKeys
{
    // Worksites
    public const string MinesGuaranteedGranolaBlanket = "mines_guaranteed_granola_blanket";
    // Guaranteed: +1 GranolaBar, +1 Blanket when visiting the mines

    // Trees
    public const string PeachTreeChanceExtraPeach = "peach_tree_chance_extra_peach";
    // Chance: +1 Peach when harvesting peach trees

    // Crops
    public const string TomatoChanceFarmersSoup = "tomato_chance_farmers_soup";
    // Chance: +1 Farmer's Soup when harvesting tomatoes

    // Workshops (crafting)
    public const string ApplePieChanceExtraApplePie = "apple_pie_chance_extra_apple_pie";
    // Chance: +1 Apple Pie when crafting apple pies

    // Animals
    public const string CowChanceButter = "cow_chance_butter";
    // Chance: +1 Butter when collecting from cows

    public const string SheepDoubleWoolGuaranteed = "sheep_double_wool_guaranteed";
    // Guaranteed: x2 Wool on collection
}