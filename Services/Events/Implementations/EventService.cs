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

        public async Task<Event> CreateEventAsync(CreateEventRequest dto,Guid adminUserId) // E kam mbush pak me komente se dhe une se kisha perdorur me par logsat dhe iden e transaksjonit
        {
            // creating transaction means changes won't be permanent until committed
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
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
                // Add audit log to change tracker (not saved yet)
                await _log.LogEventAsync(
                                            evt.EventId,
                                            adminUserId,
                                            "CREATED",
                                            $"Event '{evt.Title}' created"
                                        );
                // Save both event and audit log (still temporary)
                await _context.SaveChangesAsync();
                // All operations succeeded - make changes permanent
                await transaction.CommitAsync();
                return evt;
            }
            catch
            {
                // Something failed - undo all changes
                await transaction.RollbackAsync();
                throw;
            }
        }

        // To be handled
        //Edit Events
        //Delete Events
        //Get Event(s)
        //Add Condition
        //Add rewards
        //Audit Logging
    }
}
