namespace KeyAcademyBackend.DTOs.Requests
{
    public class CreateEventRewardRequest
    {
        public Guid MerchantId { get; set; }
        public string RewardType { get; set; }             // "Percentage", "FixedAmount", "GiftCard"
        public decimal Value { get; set; }                 // e.g. 20 for 20% or 10€ 
        public int MaxWinners { get; set; }
    }
}
