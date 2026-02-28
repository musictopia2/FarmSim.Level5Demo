namespace FarmSimSeedDatabase.Core;
public static class FarmExtensions
{
    extension<T>(IFarmDocumentFactory<T>)
         where T : IFarmDocumentModel, IFarmDocumentFactory<T>
    {
        public static BasicList<T> PopulateEmptyForCoins()
        {
            BasicList<T> output = [];
            foreach (var farm in FarmHelperClass.GetAllCoinFarms())
            {
                output.Add(T.CreateEmpty(farm));
            }
            return output;
        }
        public static BasicList<T> PopulateEmptyForCoop()
        {
            BasicList<T> output = [];
            foreach (var farm in FarmHelperClass.GetAllCooperativeFarms())
            {
                output.Add(T.CreateEmpty(farm));
            }
            return output;
        }
    }

    extension(BasicList<FarmKey> farms)
    {
        public BasicList<string> GetProfiles()
        {
            var output = farms
            .Select(x => x.ProfileId)
            .Distinct()
            .ToBasicList();
            return output;
        }
    }

}