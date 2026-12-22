using MediatR;

namespace AuditLog.Models.AuditLog;

public class TransferAuditEvent : INotification
{
    public string FromUser { get; set; } = string.Empty;
    public string ToUser { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal OldBalance { get; set; }
    public decimal NewBalance { get; set; }
}
