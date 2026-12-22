using AuditLog.Models.AuditLog;
using MediatR;

namespace AuditLog.Features.Transfer;

public class BL_TransferService(IMediator mediator)
{
    private readonly Dictionary<string, decimal> _balances = new() { ["userA"] = 1_000, ["userB"] = 500 };

    public async Task TransferMoneyAsync(string fromUser, string toUser, decimal amount)
    {
        var oldBalance = _balances[fromUser];
        _balances[fromUser] -= amount;
        _balances[toUser] += amount;

        await mediator.Publish(new TransferAuditEvent
        {
            FromUser = fromUser,
            ToUser = toUser,
            Amount = amount,
            OldBalance = oldBalance,
            NewBalance = _balances[fromUser]
        });
    }
}
