using InstaUp.Contracts.Dto.Authorize;

namespace InstaUp.Application.Services
{
    // Placeholder for future webhook implementation
    public interface IInstagramWebhookService
    {
        Task<bool> VerifyWebhookAsync(string mode, string token, string challenge);
        Task<bool> HandleWebhookEventAsync(string eventType, object payload);
        Task<bool> SubscribeToWebhooksAsync(string userId, string[] webhookTopics);
        Task<bool> UnsubscribeFromWebhooksAsync(string userId);
    }

    public record InstagramWebhookEvent(
        string EventType,
        string Object,
        string EntryId,
        DateTime Timestamp,
        object Data
    );

    public record InstagramWebhookSubscription(
        string UserId,
        string WebhookId,
        string[] Topics,
        bool Active,
        DateTime CreatedAt
    );
}
