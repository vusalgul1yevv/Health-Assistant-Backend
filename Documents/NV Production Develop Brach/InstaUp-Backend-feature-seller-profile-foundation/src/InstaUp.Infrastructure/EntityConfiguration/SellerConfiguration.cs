using InstaUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InstaUp.Infrastructure.EntityConfiguration
{
    public class SellerConfiguration : IEntityTypeConfiguration<Seller>
    {
        public void Configure(EntityTypeBuilder<Seller> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.UserId)
                .IsRequired()
                .HasMaxLength(450);

            // Instagram Business fields
            builder.Property(s => s.InstagramId)
                .HasMaxLength(100);

            builder.Property(s => s.InstagramUsername)
                .HasMaxLength(100);

            builder.Property(s => s.InstagramAccountType)
                .HasMaxLength(20);

            // Facebook/Instagram Business integration
            builder.Property(s => s.FacebookPageId)
                .HasMaxLength(100);

            builder.Property(s => s.PageAccessTokenEncrypted)
                .HasColumnType("text");

            builder.Property(s => s.TokenStatus)
                .HasMaxLength(20)
                .HasDefaultValue("missing");

            builder.Property(s => s.InstagramPermissions)
                .HasColumnType("text");

            // Business fields
            builder.Property(s => s.PlanTier)
                .HasMaxLength(50)
                .HasDefaultValue("starter");

            builder.Property(s => s.SettingsJson)
                .HasColumnType("text");

            builder.Property(s => s.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(s => s.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Unique constraint on Instagram ID to prevent duplicates
            builder.HasIndex(s => s.InstagramId)
                .IsUnique()
                .HasFilter("InstagramId IS NOT NULL");

            // Index for token status monitoring
            builder.HasIndex(s => s.TokenStatus);

            // Foreign key relationship
            builder.HasOne(s => s.User)
                .WithOne()
                .HasForeignKey<Seller>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("Sellers");
        }
    }
}
