using System.Text.Json;
using AuditLog.Models.AuditLog;
using MediatR;

namespace AuditLog.Features.AuditLog;

public class BL_TransferAuditEventHandler(DA_AuditLogRepository auditRepo)
    : INotificationHandler<TransferAuditEvent>
{
    public Task Handle(TransferAuditEvent e, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(new { Balance = new { Before = e.OldBalance, After = e.NewBalance } });
        auditRepo.SaveAuditLog(new AuditLogRecord
        {
            Actor = e.FromUser,
            Action = "TRANSFER",
            Target = e.ToUser,
            Message = $"{e.FromUser} sent {e.Amount:N0} kyats to {e.ToUser}",
            ChangesJson = json
        });
        return Task.CompletedTask;
    }
}
