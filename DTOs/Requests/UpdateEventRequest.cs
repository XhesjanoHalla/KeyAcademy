namespace KeyAcademyBackend.DTOs.Requests
{
    public class UpdateEventRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? StartsAt { get; set; }
        public DateTime? EndsAt { get; set; }
    }
}
