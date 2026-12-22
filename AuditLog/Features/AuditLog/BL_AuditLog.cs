using System.Text.Json;
using AuditLog.Models.AuditLog;
using MediatR;

namespace AuditLog.Features.AuditLog;

public class BL_TransferAuditHandler(DA_AuditLog daAuditLog) : INotificationHandler<TransferEvent>
{
    public Task Handle(TransferEvent e, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(new { Balance = new { Before = e.OldBal, After = e.NewBal } });
        daAuditLog.Save(new AuditRecord(e.From, "TRANSFER", e.To, $"{e.From} sent {e.Amount:N0} kyats to {e.To}", json));
        return Task.CompletedTask;
    }
}

public class BL_LimitAuditHandler(DA_AuditLog daAuditLog) : INotificationHandler<LimitEvent>
{
    public Task Handle(LimitEvent e, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(new { DailyLimit = new { Before = e.OldLimit, After = e.NewLimit } });
        daAuditLog.Save(new AuditRecord(e.UserId, "UPDATE_LIMIT", e.UserId, $"{e.UserId} changed limit {e.OldLimit:N0} -> {e.NewLimit:N0} kyats", json));
        return Task.CompletedTask;
    }
}
