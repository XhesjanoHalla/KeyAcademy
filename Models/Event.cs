using KeyAcademyBackend.Models;

namespace KeyAcademyBackend.Models
{
    public class Event
    {
        public Guid EventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Navigation
        public List<EventCondition> Conditions { get; set; }
        public List<EventReward> Rewards { get; set; }
        public List<EventParticipant> Participants { get; set; }
        public List <EventAuditLog> AuditLogs { get; set; }

    }
}