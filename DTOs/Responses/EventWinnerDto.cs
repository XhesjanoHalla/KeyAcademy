namespace KeyAcademyBackend.DTOs.Responses
{
    public class EventWinnerDto
    {
        public Guid WinnerId { get; set; }
        public Guid RewardId { get; set; }
        public Guid ParticipantId { get; set; }
        public Guid? RewardCodePoolId { get; set; }
        public DateTime WonAt { get; set; }
        public DateTime? ClaimedAt { get; set; }
        public EventRewardDto? Reward { get; set; }
        public EventParticipantDto? Participant { get; set; }
        public RewardCodePoolDto? RewardCode { get; set; }
    }
}
