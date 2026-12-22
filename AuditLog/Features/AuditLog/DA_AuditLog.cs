using AuditLog.Models.AuditLog;

namespace AuditLog.Features.AuditLog;

public class DA_AuditLog
{
    private readonly List<AuditRecord> _logs = [];

    public void Save(AuditRecord log)
    {
        log.Id = _logs.Count + 1;
        _logs.Add(log);
    }

    public IReadOnlyList<AuditRecord> GetAll() => _logs;
}
