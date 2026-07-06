using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Social.Dtos;
using Social.Services;

namespace Social.Controllers;

[ApiController]
[Route("posts")]
public class PostController : ControllerBase
{
    private readonly IPostService _postService;

    public PostController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpGet("all-posts")]
    public async Task<IActionResult> GetAllPosts()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (Success, Result) = await _postService.GetAllPosts(userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [HttpGet("comments/{id}")]
    public async Task<IActionResult> GetPostCommentsById(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (Success, Result) = await _postService.GetPostCommentsById(id, userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpGet("my-posts")]
    public async Task<IActionResult> GetMyPosts()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (Success, Result) = await _postService.GetMyPosts(userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpGet("my-comments")]
    public async Task<IActionResult> GetMyComments()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (Success, Result) = await _postService.GetMyComments(userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [HttpGet("user-posts/{id}")]
    public async Task<IActionResult> GetUserPosts(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (Success, Result) = await _postService.GetUserPosts(id, userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [HttpGet("replies/{id}")]
    public async Task<IActionResult> GetReplies(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        var (Success, Result) = await _postService.GetReplies(id, userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpGet("liked-posts")]
    public async Task<IActionResult> GetLikedPosts()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        var (Success, Result) = await _postService.GetLikedPosts(userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpPost("send-post")]
    public async Task<IActionResult> SendPost(CreatePostDto newPost)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _postService.SendPost(userId, newPost);

        if (!result.Success)
        {
            return BadRequest(result.Result);
        }

        return Ok(result.Result);
    }

    [Authorize]
    [HttpPost("send-comment/{id}")]
    public async Task<IActionResult> SendComment(Guid id, CreateCommentDto newComment)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var (Success, Result) = await _postService.SendComment(userId, id, newComment);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpPost("send-reply/{id}")]
    public async Task<IActionResult> SendReply(Guid id, CreateReplyDto newComment)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var (Success, Result) = await _postService.SendReply(id, userId, newComment);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpPost("like-post/{id}")]
    public async Task<IActionResult> LikePost(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (Success, Result) = await _postService.LikePost(id, userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpPost("like-comment/{id}")]
    async Task<IActionResult> LikeComment(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (Success, Result) = await _postService.LikeComment(id, userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpDelete("delete-post/{id}")]
    public async Task<IActionResult> DeletePost(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (Success, Result) = await _postService.DeletePost(id, userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }

    [Authorize]
    [HttpDelete("delete-comment/{id}")]
    public async Task<IActionResult> DeleteComment(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (Success, Result) = await _postService.DeleteComment(id, userId);

        if (!Success)
        {
            return BadRequest(Result);
        }

        return Ok(Result);
    }
}