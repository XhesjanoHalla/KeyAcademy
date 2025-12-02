namespace KeyAcademyBackend.Models
{
    public class EventAuditLog
    {
        public Guid LogId { get; set; }
        public Guid EventId { get; set; }
        public Guid AdminUserId { get; set; }
        public string ActionType { get; set; } // CREATED, UPDATED, DELETED, REWARD_ADDED, WINNERS_CALCULATED 
        public DateTime TimeStamp { get; set; }
        public string Description { get; set; }

        //Navigation
        public Event Event { get; set; }
    }
}
