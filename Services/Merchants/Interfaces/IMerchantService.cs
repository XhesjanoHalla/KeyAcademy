using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.DTOs.Responses;

namespace KeyAcademyBackend.Services.Merchants.Interfaces
{
    public interface IMerchantService
    {
        Task<MerchantDto> CreateMerchantAsync(CreateMerchantRequest request);
        Task<MerchantDto> GetMerchantByIdAsync(Guid id);
        Task<List<MerchantDto>> GetMerchantsAsync();
        Task<MerchantDto> UpdateMerchantAsync(Guid id, UpdateMerchantRequest request);
        Task<bool> DeleteMerchantAsync(Guid id);
    }
}
