namespace Social.Models;

public class Comment
{
    public Guid Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public string UserId { get; set; } = string.Empty;

    public User User { get; set; } = null!;

    public Guid PostId { get; set; }

    public Post Post { get; set; } = null!;

    public List<CommentLike> Likes { get; set; } = new();

    public Guid? RootCommentId { get; set; }

    public Guid? ReplyToCommentId { get; set; }
    public Comment? ReplyToComment { get; set; }
}