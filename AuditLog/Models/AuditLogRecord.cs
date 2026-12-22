namespace AuditLog.Models;

public class AuditLogRecord
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string ChangesJson { get; set; } = string.Empty;
}
