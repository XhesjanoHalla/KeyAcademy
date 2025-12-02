namespace KeyAcademyBackend.DTOs.Responses
{
    public class EventParticipantDto
    {
        public Guid ParticipantId { get; set; }
        public Guid EventId { get; set; }
        public Guid UserId { get; set; }
        public DateTime JoinedAt { get; set; }
        public string Status { get; set; } = null!; // "Joined","Completed","Failed","Disqualified"
        public decimal TotalSpend { get; set; }
        public int? Rank { get; set; }

        public EventWinnerDto? Winner { get; set; } // if participant won
    }
}
