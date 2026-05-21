using TaskAPI.Core.User;

namespace TaskAPI.Core.Product
{
    public class Product
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string PdfUrl { get; set; } = string.Empty;
        public string? Status { get; set; }
        public string? CorrectAnswer {  get; set; }
        public DateTime? Deadline { get; set; }
        public int? AppUserId { get; set; }
        public UserDto? AppUser { get; set; }
        // documented url, created at, userid, etc. can be added later

    }
}
