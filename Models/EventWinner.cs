namespace KeyAcademyBackend.Models
{
    public class EventWinner
    {
        public Guid WinnerId { get; set; }

        public Guid RewardId { get; set; }
        public Guid ParticipantId { get; set; }
        public Guid? RewardCodePoolId { get; set; }

        public DateTime WonAt { get; set; }
        public DateTime? ClaimedAt { get; set; }

        //Navigation
        public EventReward Reward { get; set; }
        public EventParticipant Participant { get; set; }
        public RewardCodePool RewardCode { get; set; }
    }

}
