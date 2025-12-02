using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.Services.Transactions.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KeyAcademyBackend.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class BankingTransactionController : Controller
    {
        private readonly ITransactionService _transactionService;
        public BankingTransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction(CreateTransactionRequest request)
        {
            var transaction = await _transactionService.CreateTransactionAsync(request);
            return CreatedAtAction(nameof(GetTransaction), new { transactionId = transaction.TransactionId }, transaction);
        }

        [HttpGet("{transactionId:guid}")]
        public async Task<IActionResult> GetTransaction(Guid transactionId)
        {
            var transaction = await _transactionService.GetTransactionById(transactionId);
            if (transaction == null)
            {
                return NotFound();
            }
            return Ok(transaction);
        }

        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetByUser(Guid userId, int page = 1, int pageSize = 50)
        {
            var list = await _transactionService.GetTransactionsByUserAsync(userId);
            return Ok(list);
        }
    }
}
