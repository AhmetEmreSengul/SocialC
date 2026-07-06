using Microsoft.AspNetCore.Identity;

namespace Social.Models;

public class User : IdentityUser
{
    public List<Post> Posts { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
}