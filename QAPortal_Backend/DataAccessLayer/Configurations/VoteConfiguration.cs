using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Configurations
{
    public class VoteConfiguration : IEntityTypeConfiguration<Vote>
    {
        public void Configure(EntityTypeBuilder<Vote> entity)
        {

            entity.HasKey(v => v.Id);
            entity.HasOne(v => v.Answer)
                  .WithMany(a => a.Votes)
                  .HasForeignKey(v => v.AnswerId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            // Ensure one vote per user per answer
            entity.HasIndex(v => new { v.UserId, v.AnswerId })
                  .IsUnique();
        }
    }
}
