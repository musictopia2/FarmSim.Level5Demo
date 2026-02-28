namespace FarmSimServicesLibrary.TemporaryServices;
public class OrderBoardProvider : IOrderBoardSizeProvider
{
    Task<int> IOrderBoardSizeProvider.GetBoardSizeAsync(FarmKey farm, bool isAutomated)
    {
        if (isAutomated)
        {
            return Task.FromResult(50);
        }
        else
        {
            return Task.FromResult(4);
        }
    }
}