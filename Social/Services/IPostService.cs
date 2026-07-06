using Social.Data;
using Social.Dtos;

namespace Social.Services;

public interface IPostService
{
    Task<(bool Success, object? Result)> GetAllPosts(string userId);
    Task<(bool Success, object? Result)> GetPostCommentsById(Guid id, string userId);
    Task<(bool Success, object? Result)> GetMyPosts(string userId);
    Task<(bool Success, object? Result)> GetMyComments(string userId);
    Task<(bool Success, object? Result)> GetUserPosts(string id, string userId);
    Task<(bool Success, object? Result)> GetReplies(Guid id, string userId);
    Task<(bool Success, object? Result)> GetLikedPosts(string id);
    Task<(bool Success, object? Result)> SendPost(string userId, CreatePostDto dto);
    Task<(bool Success, object? Result)> SendComment(string userId, Guid id, CreateCommentDto newComment);
    Task<(bool Success, object? Result)> SendReply(Guid id, string userId, CreateReplyDto newComment);
    Task<(bool Success, object? Result)> LikePost(Guid id, string userId);
    Task<(bool Success, object? Result)> LikeComment(Guid id, string userId);
    Task<(bool Success, object? Result)> DeletePost(Guid id, string userId);
    Task<(bool Success, object? Result)> DeleteComment(Guid id, string userId);

}