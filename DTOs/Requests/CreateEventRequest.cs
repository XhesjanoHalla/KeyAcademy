namespace KeyAcademyBackend.DTOs.Requests
{
    public class CreateEventRequest
    {
        public string Title { get; set; } //Changed from Name to title
        public string Description { get; set; }
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
    }
}
