namespace KeyAcademyBackend.Models
{
    public class EventCondition
    {
        public Guid ConditionId { get; set; }
        public Guid EventId { get; set; }
        public string ConditionType { get; set; } //raw string ne lowercase
                                                  // "MIN_SPEND", "MAX_SPEND", "MIN_TRANSACTIONS", "MERCHANT_CATEGORY"
        public double? SpendThreshold { get; set; }
        public int? TransactionCount { get; set; } // Mund ta perdorim per te dhena statistikore
        public Guid? MerchantCategoryId { get; set; }

        //Navigation
        public Event Event { get; set; }
        public MerchantCategory MerchantCategory { get; set; }


    }
}
