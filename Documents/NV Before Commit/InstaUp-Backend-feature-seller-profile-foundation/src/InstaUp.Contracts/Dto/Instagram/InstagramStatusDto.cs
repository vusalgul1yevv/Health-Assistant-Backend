namespace InstaUp.Contracts.Dto.Instagram;

public class InstagramStatusDto
{
    public bool Connected { get; set; }
    public string Status { get; set; } = default!;
    public string? InstagramUsername { get; set; }
    public string? InstagramId { get; set; }
    public string? AccountType { get; set; }
    public string? TokenStatus { get; set; }
    public string[] Permissions { get; set; } = Array.Empty<string>();
}