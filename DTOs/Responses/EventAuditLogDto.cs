namespace KeyAcademyBackend.DTOs.Responses
{
    public class EventAuditLogDto
    {
        public Guid LogId { get; set; }
        public Guid EventId { get; set; }
        public Guid AdminUserId { get; set; }
        public string ActionType { get; set; } = null!; // CREATED, UPDATED...
        public DateTime Timestamp { get; set; }
        public string? Description { get; set; }
    }
}
