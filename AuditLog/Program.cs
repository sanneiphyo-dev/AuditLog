using AuditLog.Features.AuditLog;
using AuditLog.Features.Transfer;
using Microsoft.Extensions.DependencyInjection;

var sp = new ServiceCollection()
    .AddMediatR(c => c.RegisterServicesFromAssemblyContaining<Program>())
    .AddSingleton<DA_AuditLogRepository>()
    .AddSingleton<BL_TransferService>()
    .BuildServiceProvider();

var transferService = sp.GetRequiredService<BL_TransferService>();
var auditRepo = sp.GetRequiredService<DA_AuditLogRepository>();

await transferService.TransferMoneyAsync("userA", "userB", 100);

foreach (var log in auditRepo.GetAllAuditLogs())
    Console.WriteLine($"[{log.Id}] {log.Action} | {log.Message}\n    {log.ChangesJson}");
