namespace KeyAcademyBackend.DTOs.Requests
{
    public class CreateMerchantRequest
    {
        public string Name { get; set; }
        public Guid MerchantCategoryId { get; set; }
    }
}
