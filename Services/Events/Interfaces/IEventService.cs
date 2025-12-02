using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.DTOs.Responses;

namespace KeyAcademyBackend.Services.Events.Interfaces
{
    public interface IEventService
    {
        Task<EventDTO> CreateEventAsync(CreateEventRequest request,Guid adminUserId);
        Task<EventDTO> UpdateEventAsync(Guid eventId, UpdateEventRequest request);
        Task<bool> DeleteEventAsync(Guid eventId);
        Task<EventDTO> GetEventByIdAsync(Guid eventId);
        Task<List<EventDTO>> GetAllEventsAsync();
        Task AddEventConditionAsync(Guid eventId, CreateEventConditionRequest request);
        Task AddEventRewardAsync(Guid eventId, CreateEventRewardRequest request);
    }
}
