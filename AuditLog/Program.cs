using AuditLog.Features.AuditLog;
using AuditLog.Features.Transfer;
using Microsoft.Extensions.DependencyInjection;

var sp = new ServiceCollection()
    .AddMediatR(c => c.RegisterServicesFromAssemblyContaining<Program>())
    .AddSingleton<DA_AuditLog>()
    .AddSingleton<BL_Transfer>()
    .BuildServiceProvider();

var transfer = sp.GetRequiredService<BL_Transfer>();
var auditDb = sp.GetRequiredService<DA_AuditLog>();

await transfer.TransferAsync("userA", "userB", 100);
await transfer.UpdateLimitAsync("userA", 1_000, 5_000);

foreach (var log in auditDb.GetAll())
    Console.WriteLine($"[{log.Id}] {log.Action} | {log.Message}\n    {log.ChangesJson}");
