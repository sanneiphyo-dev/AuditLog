using AuditLog.Models.AuditLog;
using MediatR;

namespace AuditLog.Features.Transfer;

public class BL_Transfer(IMediator mediator)
{
    private readonly Dictionary<string, decimal> _balances = new() { ["userA"] = 1_000, ["userB"] = 500 };

    public async Task TransferAsync(string from, string to, decimal amount)
    {
        var oldBal = _balances[from];
        _balances[from] -= amount;
        _balances[to] += amount;
        await mediator.Publish(new TransferEvent(from, to, amount, oldBal, _balances[from]));
    }

    public Task UpdateLimitAsync(string userId, decimal oldLimit, decimal newLimit) =>
        mediator.Publish(new LimitEvent(userId, oldLimit, newLimit));
}
