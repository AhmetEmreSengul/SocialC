namespace Social.Dtos
{
    public class CommentDto
    {
        public Guid Id { get; set; }

        public string Content { get; set; } = string.Empty;

        public string AuthorName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}