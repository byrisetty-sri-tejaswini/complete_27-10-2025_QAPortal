// DataAccessLayer/Configurations/PushSubscriptionConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Configurations
{
    public class PushSubscriptionConfiguration : IEntityTypeConfiguration<PushSubscription>
    {
        public void Configure(EntityTypeBuilder<PushSubscription> entity)
        {
            entity.HasKey(ps => ps.Id);
            entity.Property(ps => ps.Endpoint).IsRequired();
            entity.Property(ps => ps.P256dh).IsRequired();
            entity.Property(ps => ps.Auth).IsRequired();
            entity.Property(ps => ps.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(ps => ps.User)
                  .WithMany()
                  .HasForeignKey(ps => ps.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(ps => new { ps.UserId, ps.Endpoint }).IsUnique();
        }
    }
}