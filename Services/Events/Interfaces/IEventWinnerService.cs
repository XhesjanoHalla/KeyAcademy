using KeyAcademyBackend.DTOs.Responses;

namespace KeyAcademyBackend.Services.Events.Interfaces
{
    public interface IEventWinnerService
    {
        Task<List<EventWinnerDto>> CalculateWinnersAsync(Guid eventId);
        Task ClaimRewardAsync(Guid winnerId);
        Task GetWinnersByEventAsync(Guid eventId);
        Task GetWinnerByIdAsync(Guid winnerId);
    }
}
