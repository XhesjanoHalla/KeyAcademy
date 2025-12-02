namespace KeyAcademyBackend.DTOs.Responses
{
    public class EventDTO
    {
        public Guid EventId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public IList<EventConditionDto> Conditions { get; set; } = new List<EventConditionDto>();
        public IList<EventRewardDto> Rewards { get; set; } = new List<EventRewardDto>();
        public IList<EventParticipantDto> Participants { get; set; } = new List<EventParticipantDto>();
        public IList<EventAuditLogDto> AuditLogs { get; set; } = new List<EventAuditLogDto>();
    }
}
