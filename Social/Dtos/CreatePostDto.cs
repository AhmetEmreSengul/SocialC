using System.ComponentModel.DataAnnotations;

namespace Social.Dtos;

public class CreatePostDto
{
    [Required][MaxLength(50)] public string Title { get; set; } = string.Empty;
    [Required][MaxLength(250)] public string Content { get; set; } = string.Empty;
}






