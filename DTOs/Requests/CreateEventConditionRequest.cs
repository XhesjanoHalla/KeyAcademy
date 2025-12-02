namespace KeyAcademyBackend.DTOs.Requests
{
    public class CreateEventConditionRequest
    {
        public string ConditionType { get; set; }          // e.g., "MinAmount", "MerchantCategory", etc.
        public decimal? MinAmount { get; set; }
        public Guid? MerchantCategoryId { get; set; }
    }
}
