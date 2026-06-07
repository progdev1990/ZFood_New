using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<LotteryCampaign> Campaigns { get; set; }
        public DbSet<LotteryRegistration> Registrations { get; set; }
        public DbSet<Winner> Winners { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<SmsTemplate> SmsTemplates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - UserProfile (1-to-1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Profile)
                .WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.UserId);

            // Campaign - Registration (1-to-N)
            modelBuilder.Entity<LotteryRegistration>()
                .HasOne(r => r.Campaign)
                .WithMany(c => c.Registrations)
                .HasForeignKey(r => r.CampaignId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Registration (1-to-N)
            modelBuilder.Entity<LotteryRegistration>()
                .HasOne(r => r.User)
                .WithMany(u => u.Registrations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SystemSetting>().HasKey(s => s.Key);
        }
    }
}
