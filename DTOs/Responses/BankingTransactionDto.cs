namespace KeyAcademyBackend.DTOs.Responses
{
    public class BankingTransactionDto
    {
        public Guid TransactionId { get; set; }
        public Guid UserId { get; set; }
        public Guid MerchantId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public string TransactionType { get; set; } = null!;
        public bool IsEligibleForEvent { get; set; }
        public string? Description { get; set; }

        public MerchantDto? Merchant { get; set; }
    }
}
