namespace KeyAcademyBackend.Models
{
    public class RewardCodePool
    {
        public Guid CodeId { get; set; }
        public Guid EventRewardId { get; set; }
        public string Code { get; set; }
        public bool IsUsed { get; set; }

        //Navigation 
        public EventReward Reward { get; set; }
    }
}
