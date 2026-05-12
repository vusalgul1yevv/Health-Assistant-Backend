using InstaUp.Contracts.Dto.Authorize;

namespace InstaUp.Application.Services
{
    public interface IInstagramBusinessService
    {
        Task<InstagramBusinessAccountInfo> GetBusinessAccountInfoAsync(string userAccessToken);
        Task<InstagramPageInfo[]> GetPagesAsync(string userAccessToken);
        Task<InstagramPageAccessToken> GetPageAccessTokenAsync(string userAccessToken, string pageId);
        Task<InstagramConnectedAccount> GetConnectedInstagramAccountAsync(string pageAccessToken);
    }

    public record InstagramBusinessAccountInfo(
        string Id,
        string Username,
        string AccountType,
        string[] GrantedPermissions
    );

    public record InstagramPageInfo(
        string Id,
        string Name,
        string Category,
        string InstagramAccountId,
        string InstagramUsername
    );

    public record InstagramPageAccessToken(
        string AccessToken,
        string TokenType,
        long ExpiresIn
    );

    public record InstagramConnectedAccount(
        string InstagramBusinessAccountId,
        string InstagramUsername,
        string PageId,
        string PageName
    );
}
