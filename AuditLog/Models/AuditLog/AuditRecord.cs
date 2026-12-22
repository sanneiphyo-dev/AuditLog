namespace AuditLog.Models.AuditLog;

public class AuditRecord(string actor, string action, string target, string message, string changesJson)
{
    public int Id { get; set; }
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string Actor { get; } = actor;
    public string Action { get; } = action;
    public string Target { get; } = target;
    public string Message { get; } = message;
    public string ChangesJson { get; } = changesJson;
}
