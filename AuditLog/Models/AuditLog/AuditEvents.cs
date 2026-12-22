using MediatR;

namespace AuditLog.Models.AuditLog;

public class TransferEvent(string from, string to, decimal amount, decimal oldBal, decimal newBal) : INotification
{
    public string From { get; } = from;
    public string To { get; } = to;
    public decimal Amount { get; } = amount;
    public decimal OldBal { get; } = oldBal;
    public decimal NewBal { get; } = newBal;
}

public class LimitEvent(string userId, decimal oldLimit, decimal newLimit) : INotification
{
    public string UserId { get; } = userId;
    public decimal OldLimit { get; } = oldLimit;
    public decimal NewLimit { get; } = newLimit;
}
