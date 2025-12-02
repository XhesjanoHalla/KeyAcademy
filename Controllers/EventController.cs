using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.DTOs.Responses;
using KeyAcademyBackend.Services.Events.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KeyAcademyBackend.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventController : Controller
    {
        private readonly IEventService _eventService;
        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateEvent(CreateEventRequest request)
        {
            var adminUserId = Guid.Parse(User.FindFirst("userId")?.Value ?? Guid.Empty.ToString());
            var created = await _eventService.CreateEventAsync(request,adminUserId);
            var response = new EventDTO
            {
                EventId = created.EventId,
                Title = created.Title,
                Description = created.Description,
                StartDate = created.StartDate,
                EndDate = created.EndDate
            };
            return CreatedAtAction(nameof(GetEvent), new { eventId = created.EventId }, response);
        }

        [HttpGet("{eventId:guid}")]
        public async Task<IActionResult> GetEvent(Guid eventId)
        {
            var evt = await _eventService.GetEventByIdAsync(eventId);
            if(evt == null)
            {
                return NotFound();
            }
            return Ok(evt);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEvents()
        {
            var list = await _eventService.GetAllEventsAsync();
            return Ok(list);
        }

        [HttpPut("{eventId:guid}")]
        public async Task<IActionResult> UpdateEvent(Guid eventId, UpdateEventRequest request)
        {
            var updated = await _eventService.UpdateEventAsync(eventId, request);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(updated);
        }

        [HttpDelete("{eventId:guid}")]
        public async Task<IActionResult> DeleteEvent(Guid eventId)
        {
            var check = await _eventService.DeleteEventAsync(eventId);
            if (!check)
            {
                return NotFound();
            }
            return NoContent();
        }
        // I could put this below in a different controller to make it clear
        [HttpPost("{eventId:guid}/conditions")]
        public async Task<IActionResult> AddCondition(Guid eventId,  CreateEventConditionRequest request)
        {
            await _eventService.AddEventConditionAsync(eventId, request);
            return Accepted();
        }

        [HttpPost("{eventId:guid}/rewards")]
        public async Task<IActionResult> AddReward(Guid eventId, CreateEventRewardRequest request)
        {
            var reward =  _eventService.AddEventRewardAsync(eventId, request);
            return CreatedAtAction(nameof(GetEvent), new { eventId }, reward);
        }
    }
}
