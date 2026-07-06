using System.ComponentModel.DataAnnotations;

namespace Social.Dtos;

public class PostDetailsDto
{
    public Guid Id { get; set; }

    [Required][MinLength(3)][MaxLength(50)] public string Title { get; set; } = string.Empty;

    [Required][MinLength(3)][MaxLength(250)] public string Content { get; set; } = string.Empty;

    public List<CommentDto> Comments { get; set; } = new();
}