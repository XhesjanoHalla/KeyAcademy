namespace KeyAcademyBackend.DTOs.Responses
{
    public class MerchantDto
    {
        public Guid Id { get; set; }
        public string MerchantName { get; set; } = null!;
        public Guid MerchantCategoryId { get; set; }
        public string? BrandImageUrl { get; set; }
        public string? Location { get; set; }

        public MerchantCategoryDto? Category { get; set; }
    }
}
