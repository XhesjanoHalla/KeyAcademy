namespace KeyAcademyBackend.DTOs.Responses
{
    public class MerchantCategoryDto
    {
        public Guid Id { get; set; }
        public string CategoryName { get; set; } = null!;
        public string? Description { get; set; }
    }
}
