using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Social.Data;
using Social.Dtos;
using Social.Models;

namespace Social.Services;

public class PostService : IPostService
{
    private readonly UserManager<User> _userManager;
    private readonly SocialDbContext _dbContext;

    public PostService(UserManager<User> userManager, IConfiguration config, SocialDbContext dbContext)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }
    public async Task<(bool Success, object? Result)> GetAllPosts(string userId)
    {

        var result = await _dbContext.Posts.Select(p => new
        {
            p.Id,
            p.Title,
            p.Content,
            p.CreatedAt,
            LikesCount = p.Likes.Count,
            CommentsCount = p.Comments.Count,
            LikedByCurrentUser = p.Likes.Any(l => l.UserId == userId),
            CreatedByCurrentUser = p.UserId == userId,
            Author = new
            {
                p.User.Id,
                Username = p.User.UserName
            }
        }).ToListAsync();

        return (true, result);
    }
    public async Task<(bool Success, object? Result)> GetPostCommentsById(Guid id, string userId)
    {

        var result = await _dbContext.Comments.AsNoTracking().Where(c => c.PostId == id && c.ReplyToCommentId == null).OrderByDescending(c => c.UserId == userId).ThenByDescending(c => c.Likes.Count).ThenByDescending(c => c.CreatedAt).Select(c => new
        {
            c.Id,
            c.Content,
            c.Likes,
            c.CreatedAt,
            LikedByCurrentUser = c.Likes.Any(l => l.UserId == userId),
            CreatedByCurrentUser = c.UserId == userId,
            Author = new
            {
                c.User.Id,
                Username = c.User.UserName
            }
        }).ToListAsync();

        return (true, result);
    }
    public async Task<(bool Success, object? Result)> GetMyPosts(string userId)
    {
        var result = await _dbContext.Posts.AsNoTracking().Where(p => p.UserId == userId).Select(p => new
        {
            p.Id,
            p.Title,
            p.Content,
            p.CreatedAt,
            LikesCount = p.Likes.Count,
            CommentsCount = p.Comments.Count,
            LikedByCurrentUser = p.Likes.Any(l => l.UserId == userId),
            CreatedByCurrentUser = p.UserId == userId,
            Author = new
            {
                p.User.Id,
                Username = p.User.UserName
            }
        }).ToListAsync();

        return (true, result);
    }
    public async Task<(bool Success, object? Result)> GetMyComments(string userId)
    {
        var result = await _dbContext.Comments.AsNoTracking().Where(c => c.UserId == userId).ToListAsync();

        return (true, result);
    }
    public async Task<(bool Success, object? Result)> GetUserPosts(string id, string userId)
    {
        var result = await _dbContext.Posts.AsNoTracking().Where(c => c.UserId == id).Select(p => new
        {
            p.Id,
            p.Title,
            p.Content,
            p.CreatedAt,
            LikeCount = p.Likes.Count,
            CommentCount = p.Comments.Count,
            LikedByCurrentUser = p.Likes.Any(l => l.UserId == userId),
            CreatedByCurrentUser = p.UserId == userId,
            Author = new
            {
                p.User.Id,
                Username = p.User.UserName
            }
        }).ToListAsync();

        return (true, result);
    }
    public async Task<(bool Success, object? Result)> GetReplies(Guid id, string userId)
    {
        var commentsCount = _dbContext.Comments.AsNoTracking().Where(c => c.RootCommentId == id).CountAsync();

        var result = await _dbContext.Comments.AsNoTracking().Where(c => c.RootCommentId == id).Select(c => new
        {
            c.Id,
            c.Content,
            c.Likes.Count,
            CommentsCount = commentsCount,
            c.CreatedAt,
            LikedByCurrentUser = c.Likes.Any(l => l.UserId == userId),
            CreatedByCurrentUser = c.UserId == userId,
            Replier = c.ReplyToComment!.User.UserName,
            ReplierId = c.ReplyToComment.User.Id,
            c.RootCommentId,
            Author = new
            {
                c.User.Id,
                Username = c.User.UserName
            }
        }).ToListAsync();

        return (true, result);
    }
    public async Task<(bool Success, object? Result)> GetLikedPosts(string userId)
    {
        var result = await _dbContext.Posts.AsNoTracking().Where(l => l.Likes.Any(l => l.UserId == userId)).Select(l => new
        {
            l.Id,
            l.Title,
            l.Content,
            l.CreatedAt,
            LikesCount = l.Likes.Count,
            CommentsCount = l.Comments.Count,
            LikedByCurrentUser = l.Likes.Any(l => l.UserId == userId),
            CreatedByCurrentUser = l.UserId == userId,
            Author = new
            {
                l.User.Id,
                Username = l.User.UserName
            }
        }).ToListAsync();

        return (true, result);
    }
    public async Task<(bool Success, object? Result)> SendPost(string userId, CreatePostDto newPost)
    {
        Post post = new()
        {
            Title = newPost.Title,
            Content = newPost.Content,
            UserId = userId,
            CreatedAt = DateTime.Now
        };

        _dbContext.Posts.Add(post);
        await _dbContext.SaveChangesAsync();

        return (true, post);
    }
    public async Task<(bool Success, object? Result)> SendComment(string userId, Guid id, CreateCommentDto newComment)
    {

        Comment comment = new()
        {
            Content = newComment.Content,
            PostId = id,
            UserId = userId,
            RootCommentId = null,
            CreatedAt = DateTime.Now
        };

        _dbContext.Comments.Add(comment);
        await _dbContext.SaveChangesAsync();

        return (true, comment);
    }
    public async Task<(bool Success, object? Result)> SendReply(Guid id, string userId, CreateReplyDto newComment)
    {

        var originalComment = await _dbContext.Comments.FirstOrDefaultAsync(c => c.Id == id);

        var rootCommentId = originalComment!.RootCommentId ?? originalComment.Id;

        if (originalComment == null)
        {
            return (false, "Comment not found");
        }

        var reply = new Comment
        {
            Content = newComment.Content,
            PostId = originalComment.PostId,
            CreatedAt = DateTime.Now,
            UserId = userId,

            RootCommentId = rootCommentId,
            ReplyToCommentId = originalComment.Id
        };

        _dbContext.Comments.Add(reply);
        await _dbContext.SaveChangesAsync();

        return (true, reply);
    }
    public async Task<(bool Success, object? Result)> LikePost(Guid id, string userId)
    {
        var existingLike = await _dbContext.Likes.FirstOrDefaultAsync(l => l.PostId == id && l.UserId == userId);

        if (existingLike != null)
        {
            _dbContext.Likes.Remove(existingLike);
            await _dbContext.SaveChangesAsync();
            return (true, "Disliked");
        }

        var like = new Like
        {
            PostId = id,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Likes.Add(like);
        await _dbContext.SaveChangesAsync();
        return (true, "Liked");
    }
    public async Task<(bool Success, object? Result)> LikeComment(Guid id, string userId)
    {
        var existingLike = await _dbContext.CommentLikes.FirstOrDefaultAsync(l => l.CommentId == id && l.UserId == userId);

        if (existingLike != null)
        {
            _dbContext.CommentLikes.Remove(existingLike);
            await _dbContext.SaveChangesAsync();
            return (true, "Disliked");
        }

        var like = new CommentLike
        {
            CommentId = id,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.CommentLikes.Add(like);
        await _dbContext.SaveChangesAsync();
        return (true, "Liked");
    }
    public async Task<(bool Success, object? Result)> DeletePost(Guid id, string userId)
    {
        var post = await _dbContext.Posts.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (post == null)
        {
            return (false, "Post not found");
        }

        if (post.UserId != userId)
        {
            return (false, "You are not authorized to delete this post");
        }

        _dbContext.Posts.Remove(post);
        await _dbContext.SaveChangesAsync();
        return (true, "Post deleted");
    }
    public async Task<(bool Success, object? Result)> DeleteComment(Guid id, string userId)
    {
        var comment = await _dbContext.Comments.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (comment == null)
        {
            return (false, "Comment not found");
        }

        if (comment.UserId != userId)
        {
            return (false, "You are not authorized to delete this comment");
        }


        var replies = await _dbContext.Comments
            .Where(c => c.ReplyToCommentId == id)
            .ToListAsync();

        _dbContext.Comments.RemoveRange(replies);
        _dbContext.Comments.Remove(comment);


        await _dbContext.SaveChangesAsync();
        return (true, "Comment deleted");
    }
}