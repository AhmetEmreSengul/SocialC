using System.ComponentModel.DataAnnotations;

namespace Social.Dtos;

public class CreateCommentDto
{
    public Guid PostId { get; set; }
    [Required][MinLength(1)][MaxLength(250)] public string Content { get; set; } = string.Empty;
}