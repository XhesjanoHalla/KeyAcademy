using KeyAcademyBackend.DTOs.Responses;

namespace KeyAcademyBackend.Services.Events.Interfaces
{
    public interface IEventParticipantService
    {
        Task JoinEventAsync(Guid eventId, Guid userId);
        Task UpdateParticipantSpendAsync(Guid eventId, Guid userId, double spendAmount);
        Task<List<EventParticipantDto>> GetParticipantAsync(Guid eventId);
        Task GetParticipantByIdAsync(Guid participantId);
        Task LeaveEventAsync(Guid eventId, Guid participantId);
    }
}
