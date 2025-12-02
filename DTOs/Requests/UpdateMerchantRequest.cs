namespace KeyAcademyBackend.DTOs.Requests
{
    public class UpdateMerchantRequest
    {
        public string? Name { get; set; }
        public Guid? MerchantCategoryId { get; set; }
    }
}
