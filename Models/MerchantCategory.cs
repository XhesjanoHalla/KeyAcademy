namespace KeyAcademyBackend.Models
{
    public class MerchantCategory
    {
        public Guid Id { get; set; }
        public string CategoryName { get; set; } //"Grocery", "Fashion", "Electronics"
        public string? Description { get; set; }
        public List<Merchant> Merchants { get; set; }
    }
}
