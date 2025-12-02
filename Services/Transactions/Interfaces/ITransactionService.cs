using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.DTOs.Responses;

namespace KeyAcademyBackend.Services.Transactions.Interfaces
{
    public interface ITransactionService
    {
        Task<BankingTransactionDto> CreateTransactionAsync(CreateTransactionRequest request);
        Task<List<BankingTransactionDto>> GetTransactionsByUserAsync(Guid userId);
        Task<BankingTransactionDto> GetTransactionById(Guid transactionId);
    }
}
