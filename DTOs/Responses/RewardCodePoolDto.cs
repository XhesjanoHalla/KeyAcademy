namespace KeyAcademyBackend.DTOs.Responses
{
    public class RewardCodePoolDto
    {
            public Guid CodeId { get; set; }
            public Guid EventRewardId { get; set; }
            public string Code { get; set; } = null!;
            public bool IsUsed { get; set; }
    }
}
