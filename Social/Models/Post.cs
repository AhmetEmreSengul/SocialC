namespace Social.Models;

public class Post
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public string UserId { get; set; } = string.Empty;

    public User User { get; set; } = null!;

    public List<Comment> Comments { get; set; } = new();
    public List<Like> Likes { get; set; } = new();
}