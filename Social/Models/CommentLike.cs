namespace Social.Models
{
    public class CommentLike
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;
        public Guid CommentId { get; set; }
        public Comment Comment { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}