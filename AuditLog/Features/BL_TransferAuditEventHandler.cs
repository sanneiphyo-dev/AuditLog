using System.Text.Json;
using AuditLog.Models;
using MediatR;

namespace AuditLog.Features;

public class BL_TransferAuditEventHandler(DA_AuditLogRepository auditRepo)
    : INotificationHandler<TransferAuditEvent>
{
    public Task Handle(TransferAuditEvent e, CancellationToken ct)
    {
        auditRepo.SaveAuditLog(new AuditLogRecord
        {
            Action = "TRANSFER",
            Message = $"{e.FromUser} sent {e.Amount:N0} kyats to {e.ToUser}",
            ChangesJson = JsonSerializer.Serialize(new { Before = e.OldBalance, After = e.NewBalance })
        });
        return Task.CompletedTask;
    }
}
