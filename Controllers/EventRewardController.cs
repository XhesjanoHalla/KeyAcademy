using KeyAcademyBackend.DTOs.Requests;
using KeyAcademyBackend.Services.Events.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KeyAcademyBackend.Controllers
{
    [ApiController]
    [Route("api/events/{eventId:guid}/rewards")]
    public class EventRewardController : Controller
    {
        private readonly IEventRewardService _rewardService;
        public EventRewardController (IEventRewardService rewardService)
        {
            _rewardService = rewardService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateReward(Guid eventId, CreateEventRewardRequest request)
        {
            var newReward =  _rewardService.CreateRewardAsync(eventId, request);
            return CreatedAtAction(nameof(GetReward), new { eventId, rewardId = newReward.Id }, newReward);
        }

        [HttpGet]
        public async Task<IActionResult> GetRewards(Guid eventId)
        {
            var rewards = await _rewardService.GetRewardsAsync(eventId);
            return Ok(rewards);
        }
        [HttpGet("{rewardId:guid}")]
        public async Task<IActionResult> GetReward(Guid eventId, Guid rewardId)
        {
            var reward = _rewardService.GetRewardByIdAsync(eventId, rewardId);
            if(reward == null)
            {
                return NotFound();
            }
            return Ok(reward);
        }

        [HttpPost("{rewardId:guid}/codes/generate")]
        public async Task<IActionResult> GenerateCodes(Guid eventId, Guid rewardId, GenerateCodesRequest request)
        {
            await _rewardService.GenerateRewardCodesAsync(rewardId, request.Count);
            return Accepted();
        }

        [HttpDelete("{rewardId:guid}")]
        public async Task<IActionResult> DeleteReward(Guid eventId, Guid rewardId)
        {
            var ok = _rewardService.DeleteRewardAsync(rewardId);
            if (ok == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
