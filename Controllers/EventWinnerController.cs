using KeyAcademyBackend.Services.Events.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KeyAcademyBackend.Controllers
{
    [ApiController]
    [Route("api/events/{eventId:guid}/winners")]
    public class EventWinnerController : Controller
    {
        private readonly IEventWinnerService _winnerService;
        public EventWinnerController(IEventWinnerService winnerService)
        {
            _winnerService = winnerService;
        }

        // Trigger winner calculation for an event (admin only)
        [HttpPost("calculate")]
        public async Task<IActionResult> CalculateWinners(Guid eventId)
        {
            var winners = await _winnerService.CalculateWinnersAsync(eventId);
            return Ok(winners);
        }
        [HttpGet]
        public async Task<IActionResult> GetWinners(Guid eventId)
        {
            var winners =  _winnerService.GetWinnersByEventAsync(eventId);
            return Ok(winners);
        }

        [HttpPost("{winnerId}/claim")]
        public async Task<IActionResult> ClaimReward(Guid winnerId)
        {
            var reward = _winnerService.ClaimRewardAsync(winnerId);
                if (reward == null){
                return NotFound();
            }
            return Ok(reward);
        }

        [HttpGet("{winnerId:guid}")]
        public async Task<IActionResult> GetWinner(Guid eventId, Guid winnerId)
        {
            var winner =  _winnerService.GetWinnerByIdAsync(winnerId);
            if (winner == null) return NotFound();
            return Ok(winner);
        }
    }
}
