namespace KeyAcademyBackend.Models
{
    public class EventParticipant
    {
        public Guid ParticipantId { get; set; }
        public Guid EventId { get; set; }
        public Guid UserId { get; set; } // Users to be recheacked
        public DateTime JoinedAt { get; set; }
        public string Status { get; set; } // "Joined" , "Completed" , "Failed" , "Desqualified" To be recheacked
        public double TotalSpend { get; set; } // Can be used for data also to be recheacked
        public int Rank { get; set; } // To be recheacked

        //Navigation
        public Event Event { get; set; }
        // A participant can win 0 or 1 reward in an event
        public EventWinner Winner { get; set; } // Optional mund ta heq
    }
}
