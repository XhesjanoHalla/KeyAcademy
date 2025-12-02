namespace KeyAcademyBackend.DTOs.Responses
{
    public class EventRewardDto
    {
        public Guid RewardId { get; set; }
        public Guid EventId { get; set; }
        public string RewardName { get; set; } = null!;
        public string RewardType { get; set; } = null!; // "PERCENTAGE","FIXED","GIFT"
        public decimal RewardValue { get; set; }
        public int RewardTier { get; set; }
        public int MaxWinners { get; set; }

        public IList<RewardCodePoolDto> RewardCodes { get; set; } = new List<RewardCodePoolDto>();
        public IList<EventWinnerDto> Winners { get; set; } = new List<EventWinnerDto>();
    }
}
