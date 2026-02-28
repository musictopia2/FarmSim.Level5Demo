using FarmSim.Domain.Services.Automation.Gifts;
namespace Playthrough;
public static class GiftEndpointExtensions
{
    public static RouteGroupBuilder MapGiftEndpoints(this RouteGroupBuilder group)
    {
        // POST /api/gifts/deposit
        group.MapPost("/deposit", async (GiftLedgerService ledger, GiftDepositRequest req) =>
        {
            await ledger.DepositAsync(req.PlayerId, req.ProfileId, req.Amount);
            return Results.Ok(new { ok = true });
        });



        // GET /api/gifts/history?playerId=...&profileId=...
        group.MapGet("/history", async (GiftLedgerService ledger, string playerId, string profileId) =>
        {
            var history = await ledger.GetHistoryAsync(playerId, profileId);
            return Results.Ok(history);
        });

        return group;
    }
}