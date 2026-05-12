using InstaUp.Domain.Entities.Comunity;
using InstaUp.Domain.Entities.Identity;

namespace InstaUp.Domain.Entities
{
    public class Seller : BaseEntity
    {
        public string UserId { get; set; } = null!;
        
        // Instagram Business/Professional integration fields
        public string? InstagramId { get; set; }
        public string? InstagramUsername { get; set; }
        public bool InstagramConnected { get; set; } = false;
        public string? InstagramAccountType { get; set; } // BUSINESS, CREATOR, PERSONAL
        
        // Facebook/Instagram Business integration
        public string? FacebookPageId { get; set; }
        public string? PageAccessTokenEncrypted { get; set; }
        public DateTime? TokenExpiresAt { get; set; }
        public string? TokenStatus { get; set; } // active, expired, revoked, missing
        
        // Instagram permissions
        public string? InstagramPermissions { get; set; } // JSON array of granted permissions
        
        // Business fields
        public string PlanTier { get; set; } = "starter"; // starter, pro, enterprise
        public string? SettingsJson { get; set; } // JSON for seller preferences
        
        // Navigation properties
        public AppUser User { get; set; } = null!;
    }
}
