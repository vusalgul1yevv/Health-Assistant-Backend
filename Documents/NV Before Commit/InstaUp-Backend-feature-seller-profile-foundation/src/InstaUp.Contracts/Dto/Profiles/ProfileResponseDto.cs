using InstaUp.Contracts.Dto.Instagram;

namespace InstaUp.Contracts.Dto.Profiles;

public class ProfileResponseDto
{
    public string UserId { get; set; } = default!;
    public string? Email { get; set; }
    public string Role { get; set; } = default!;

    public Guid SellerId { get; set; }
    public string? BusinessName { get; set; }
    public string? OwnerName { get; set; }
    public string? Phone { get; set; }
    public string PlanTier { get; set; } = default!;

    public InstagramStatusDto Instagram { get; set; } = new();
    public ProfileSummaryDto Summary { get; set; } = new();

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
