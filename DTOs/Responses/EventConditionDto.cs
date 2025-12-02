namespace KeyAcademyBackend.DTOs.Responses
{
    public class EventConditionDto
    {
        public Guid ConditionId { get; set; }
        public Guid EventId { get; set; }
        public string ConditionType { get; set; } = null!; // e.g. "MIN_SPEND"
        public decimal? SpendThreshold { get; set; }
        public int? TransactionCount { get; set; }
        public Guid? MerchantCategoryId { get; set; }
        public MerchantCategoryDto? MerchantCategory { get; set; }
    }
}
