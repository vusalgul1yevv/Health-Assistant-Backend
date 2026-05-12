using System.Text.Json;
using InstaUp.Application.Services;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.Infrastructure;

namespace InstaUp.Infrastructure.Services
{
    public class InstagramBusinessService(HttpClient httpClient) : IInstagramBusinessService
    {
        public async Task<InstagramBusinessAccountInfo> GetBusinessAccountInfoAsync(string userAccessToken)
        {
            // Get user info with business account details
            var requestUrl = $"{Configuration.InstagramUserInfoUrl}?fields=id,username,account_type&access_token={userAccessToken}";
            
            var response = await httpClient.GetAsync(requestUrl);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var userInfo = JsonSerializer.Deserialize<InstagramBusinessUserInfo>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (userInfo == null)
            {
                throw new InvalidOperationException("Failed to deserialize Instagram user info");
            }

            return new InstagramBusinessAccountInfo(
                userInfo.Id,
                userInfo.Username,
                userInfo.AccountType,
                userInfo.GrantedPermissions ?? []
            );
        }

        public async Task<InstagramPageInfo[]> GetPagesAsync(string userAccessToken)
        {
            // Get Facebook Pages connected to the user
            var requestUrl = $"https://graph.facebook.com/v18.0/me/accounts?fields=id,name,category,instagram_business_account{{id,username}}&access_token={userAccessToken}";
            
            var response = await httpClient.GetAsync(requestUrl);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var pagesData = JsonSerializer.Deserialize<PagesResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (pagesData?.Data == null)
            {
                return [];
            }

            var pages = new List<InstagramPageInfo>();
            
            foreach (var page in pagesData.Data)
            {
                if (page.InstagramBusinessAccount != null)
                {
                    pages.Add(new InstagramPageInfo(
                        page.Id,
                        page.Name,
                        page.Category,
                        page.InstagramBusinessAccount.Id,
                        page.InstagramBusinessAccount.Username
                    ));
                }
            }

            return pages.ToArray();
        }

        public async Task<InstagramPageAccessToken> GetPageAccessTokenAsync(string userAccessToken, string pageId)
        {
            // Get page access token
            var requestUrl = $"https://graph.facebook.com/v18.0/{pageId}?fields=access_token&access_token={userAccessToken}";
            
            var response = await httpClient.GetAsync(requestUrl);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var pageTokenData = JsonSerializer.Deserialize<PageTokenResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (pageTokenData?.AccessToken == null)
            {
                throw new InvalidOperationException("Failed to get page access token");
            }

            return new InstagramPageAccessToken(
                pageTokenData.AccessToken,
                "bearer",
                pageTokenData.ExpiresIn ?? 0
            );
        }

        public async Task<InstagramConnectedAccount> GetConnectedInstagramAccountAsync(string pageAccessToken)
        {
            // Get Instagram business account connected to the page
            var requestUrl = $"https://graph.facebook.com/v18.0/me?fields=instagram_business_account{{id,username}}&access_token={pageAccessToken}";
            
            var response = await httpClient.GetAsync(requestUrl);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var pageData = JsonSerializer.Deserialize<PageResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (pageData?.InstagramBusinessAccount == null)
            {
                throw new InvalidOperationException("No Instagram business account connected to this page");
            }

            return new InstagramConnectedAccount(
                pageData.InstagramBusinessAccount.Id,
                pageData.InstagramBusinessAccount.Username,
                pageData.Id,
                pageData.Name
            );
        }

        // Internal DTOs for JSON deserialization
        private record PagesResponse(PageData[] Data);
        private record PageData(string Id, string Name, string Category, InstagramBusinessAccount? InstagramBusinessAccount);
        private record InstagramBusinessAccount(string Id, string Username);
        private record PageTokenResponse(string AccessToken, long? ExpiresIn);
        private record PageResponse(string Id, string Name, InstagramBusinessAccount? InstagramBusinessAccount);
    }
}
