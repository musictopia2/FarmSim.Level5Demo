namespace FarmSimServicesLibrary.Factories;
public class GiftFactory : IGiftFactory
{
    GiftServicesContext IGiftFactory.GetGiftServices()
    {
        return new()
        {
            GiftLedgerService = new GiftLedgerDatabase(),
            GiftProfile = new GiftProfileDatabase(),
            GiftPlanProvider = new GiftPlanDatabase()
        };
    }
}