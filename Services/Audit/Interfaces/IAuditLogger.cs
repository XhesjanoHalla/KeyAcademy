namespace KeyAcademyBackend.Services.Audit.Interfaces
{
    public interface IAuditLogger
    {
        Task LogEventAsync(Guid eventId, Guid adminUserId, string actionType, string description);
    }
}
