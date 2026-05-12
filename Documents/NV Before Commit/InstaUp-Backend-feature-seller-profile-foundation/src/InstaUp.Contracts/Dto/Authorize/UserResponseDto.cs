namespace InstaUp.Contracts.Dto.Authorize
{
    public sealed class UserResponseDto
    {
        public string Id { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}
