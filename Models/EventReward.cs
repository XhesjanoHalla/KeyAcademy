namespace KeyAcademyBackend.Models
{
    public class EventReward
    {
        public Guid RewardId { get; set; }
        public Guid EventId { get; set; }
        public string RewardName { get; set; }
        public string RewardType { get; set; } // "FIXED", "VOUCHER", "PERCENTAGE"
        public double RewardValue { get; set; } // To be rechecked
        public int RewardTier { get; set; } // To be rechecked 
        public int MaxWinners { get; set; } // 1 for premium, 500 for vouchers

        //Navigation
        public Event Event { get; set; }
        public List<EventWinner> Winners { get; set; } = new();
        public List<RewardCodePool> RewardCodes { get; set; } = new();
    }
}
