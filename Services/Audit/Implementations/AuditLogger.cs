using KeyAcademyBackend.Data;
using KeyAcademyBackend.Models;
using KeyAcademyBackend.Services.Audit.Interfaces;

namespace KeyAcademyBackend.Services.Audit.Implementations
{
    public class AuditLogger : IAuditLogger
    {
        private readonly AppDbContext _context;

        public AuditLogger (AppDbContext context)
        {
            _context = context;
        }
        public async Task LogEventAsync(Guid eventId,Guid adminUserId, string actionType, string description)
        {
            var auditLog = new EventAuditLog
            {
                LogId = Guid.NewGuid(),
                EventId = eventId,
                AdminUserId = adminUserId,
                ActionType = actionType,
                TimeStamp = DateTime.UtcNow,
                Description = description
            };
            _context.EventAuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }
    }
}
