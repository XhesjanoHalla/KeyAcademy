using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.DTOs.Responses;

namespace KeyAcademyBackend.Services.Events.Interfaces
{
    public interface IEventRewardService
    {
        Task CreateRewardAsync(Guid eventId, CreateEventRewardRequest request);
        Task<List<EventRewardDto>> GetRewardsAsync(Guid eventId);
        Task GenerateRewardCodesAsync(Guid rewardId, int count);
        Task GetRewardByIdAsync(Guid eventId, Guid rewardId);
        Task DeleteRewardAsync(Guid rewardId);
    }
}
