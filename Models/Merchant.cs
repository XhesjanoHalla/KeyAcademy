using KeyAcademyBackend.Models;

namespace KeyAcademyBackend.Models
{
    public class Merchant
    {
        public Guid Id { get; set; }
        public string MerchantName { get; set; } 
        public Guid MerchantCategoryId { get; set; }
        public string? BrandImageUrl { get; set; }
        public string? Location { get; set; }

        //Navigation
        public MerchantCategory Category { get; set; }
        public List<BankingTransaction> Transactions { get; set; } = new();
    }
}