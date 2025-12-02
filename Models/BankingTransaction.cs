namespace KeyAcademyBackend.Models
{
    public class BankingTransaction
    {
        public Guid TransactionId { get; set; }
        public Guid UserId { get; set; }
        public Guid MerchantId { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; } // Mund ta heqim ta lem vec LEK
        public DateTime TimeStamp { get; set; } 
        public string TransactionType { get; set; } // CARD_PAYMENT, TRANSFER, ATM_WITHDRAWAL
        public bool IsEligibleForEvent { get; set; } // Optional
        public string? Description { get; set; }

        //Navigation
        public Merchant Merchant { get; set; }
    }
}
