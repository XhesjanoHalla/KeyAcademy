using KeyAcademyBackend.Data;
using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.Models;
using KeyAcademyBackend.Services.Audit.Interfaces;
using KeyAcademyBackend.Services.Events.Interfaces;

namespace KeyAcademyBackend.Services.Events.Implementations
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogger _log;
        public EventService (AppDbContext context, IAuditLogger log)
        {
            _context = context;
            _log = log;
        }

        public async Task<Event> CreateEventAsync(CreateEventRequest dto,Guid adminUserId)
        {
            var evt = new Event
            {
                EventId = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                StartDate = dto.StartsAt,
                EndDate = dto.EndsAt
            };

            _context.Add(evt);
            await _context.SaveChangesAsync();
            await _log.LogEventAsync(
                                        evt.EventId,
                                        adminUserId,
                                        "CREATED",
                                        $"Event '{evt.Title}' created"
                                    );
            return evt;
        }

        // To be handled
        //Create Events
        //Edit Events
        //Delete Events
        //Get Event(s)
        //Add Condition
        //Add rewards
        //Audit Logging
    }
}
