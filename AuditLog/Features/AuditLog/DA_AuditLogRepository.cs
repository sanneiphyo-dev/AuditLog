using AuditLog.Models.AuditLog;

namespace AuditLog.Features.AuditLog;

public class DA_AuditLogRepository
{
    private readonly List<AuditLogRecord> _logs = [];

    public void SaveAuditLog(AuditLogRecord log)
    {
        log.Id = _logs.Count + 1;
        _logs.Add(log);
    }

    public IReadOnlyList<AuditLogRecord> GetAllAuditLogs() => _logs;
}
