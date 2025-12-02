using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.Services.Merchants.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KeyAcademyBackend.Controllers
{
    [ApiController]
    [Route("api/merchants")]
    public class MerchantController : Controller
    {
        private readonly IMerchantService _merchantService; 
        public MerchantController (IMerchantService merchantService)
        {
            _merchantService = merchantService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMerchant(CreateMerchantRequest request)
        {
            var merchant = await _merchantService.CreateMerchantAsync(request);
            return CreatedAtAction(nameof(GetMerchant), new { id = merchant.Id }, merchant);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetMerchant(Guid id)
        {
            var merchant = await _merchantService.GetMerchantByIdAsync(id);
            if (merchant == null)
            {
                return NotFound();
            }
            return Ok(merchant);
        }

        [HttpGet]
        public async Task<IActionResult> GetMerchants(Guid? categoryId = null)
        {
            var list = await _merchantService.GetMerchantsAsync();
            return Ok(list);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateMerchant (Guid id , UpdateMerchantRequest request)
        {
            var updated = await _merchantService.UpdateMerchantAsync(id, request);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteMerchant(Guid id)
        {
            var exists = await _merchantService.DeleteMerchantAsync(id);
            if (!exists)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
