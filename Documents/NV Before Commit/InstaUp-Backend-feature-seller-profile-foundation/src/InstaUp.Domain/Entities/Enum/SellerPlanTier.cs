namespace InstaUp.Domain.Entities.Enum;

public static class SellerPlanTier
{
    public const string Starter = "starter";
    public const string Growth = "growth";
    public const string Enterprise = "enterprise";

    public static readonly string[] All =
    {
        Starter,
        Growth,
        Enterprise
    };
}