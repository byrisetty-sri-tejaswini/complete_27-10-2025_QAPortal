using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Configurations;

namespace QAPortal_Backend.DataAccessLayer.Data;

public class QAPortalDbContext : DbContext
{
    public QAPortalDbContext(DbContextOptions<QAPortalDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<ApprovalRequest> ApprovalRequests { get; set; }
    public virtual DbSet<Vote> Votes { get; set; }
    public virtual DbSet<Comment> Comments { get; set; }
    public DbSet<PushSubscription> PushSubscriptions{ get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new QuestionConfiguration());
        modelBuilder.ApplyConfiguration(new AnswerConfiguration());
        modelBuilder.ApplyConfiguration(new ApprovalRequestConfiguration());
        modelBuilder.ApplyConfiguration(new PushSubscriptionConfiguration());


        base.OnModelCreating(modelBuilder);

    }
}

