using KeyAcademyBackend.Services.Events.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KeyAcademyBackend.Controllers
{
    [ApiController]
    [Route("api/events/{eventId}/participants")]
    public class EventParticipantController : Controller
    {
        private readonly IEventParticipantService _ParticipantService;

        public EventParticipantController(IEventParticipantService ParticipantService)
        {
            _ParticipantService = ParticipantService;
        }

        [HttpPost("{userId:guid}/join")]
        public async Task<IActionResult> JoinEvent (Guid eventId,Guid userId)
        {
            await _ParticipantService.JoinEventAsync(eventId, userId);
            return CreatedAtAction(nameof(GetParticipant), new { eventId, userId }, null);
        }

        [HttpGet]
        public async Task<IActionResult> GetParticipants(Guid eventId)
        {
            var list = await _ParticipantService.GetParticipantAsync(eventId);
            return Ok(list);
        }
        [HttpGet("{participantId:guid}")]
        public async Task<IActionResult> GetParticipant(Guid eventId, Guid participantId)
        {
            var participant =  _ParticipantService.GetParticipantByIdAsync(participantId);
            if (participant == null)
            {
                return NotFound();
            }
            return Ok(participant);
        }
        [HttpPost("{participantId:guid}/leave")]
        public async Task<IActionResult> LeaveEvent(Guid eventId, Guid participantId)
        {
            var check =  _ParticipantService.LeaveEventAsync(eventId, participantId);
            if (check == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
