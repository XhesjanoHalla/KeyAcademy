namespace KeyAcademyBackend.DTOs.Requests
{
    public class CreateTransactionRequest
    {
        public Guid UserId { get; set; }
        public Guid MerchantId { get; set; }
        public double Amount { get; set; }
        public DateTime PerformedAt { get; set; }
    }
}
