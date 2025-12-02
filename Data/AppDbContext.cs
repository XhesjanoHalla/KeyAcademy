using KeyAcademyBackend.Identity;
using KeyAcademyBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KeyAcademyBackend.Data
{
    public class AppDbContext
        : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<EventCondition> EventConditions { get; set; }
        public DbSet<EventReward> EventRewards { get; set; }
        public DbSet<EventParticipant> EventParticipants { get; set; }
        public DbSet<EventWinner> EventWinners { get; set; }
        public DbSet<RewardCodePool> RewardCodePools { get; set; }
        public DbSet<Merchant> Merchants { get; set; }
        public DbSet<MerchantCategory> MerchantCategories { get; set; }
        public DbSet<BankingTransaction> BankingTransactions { get; set; }
        public DbSet<EventAuditLog> EventAuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Required for Identity
            base.OnModelCreating(modelBuilder);

            // -------------------------
            // EVENT
            // -------------------------
            modelBuilder.Entity<Event>()
                .HasMany(e => e.Conditions)
                .WithOne(c => c.Event)
                .HasForeignKey(c => c.EventId);

            modelBuilder.Entity<Event>()
                .HasMany(e => e.Rewards)
                .WithOne(r => r.Event)
                .HasForeignKey(r => r.EventId);

            modelBuilder.Entity<Event>()
                .HasMany(e => e.Participants)
                .WithOne(p => p.Event)
                .HasForeignKey(p => p.EventId);

            modelBuilder.Entity<Event>()
                .HasMany(e => e.AuditLogs)
                .WithOne(a => a.Event)
                .HasForeignKey(a => a.EventId);

            // -------------------------
            // EVENT PARTICIPANT (1 winner max)
            // -------------------------
            modelBuilder.Entity<EventParticipant>()
                .HasOne(p => p.Winner)
                .WithOne(w => w.Participant)
                .HasForeignKey<EventWinner>(w => w.ParticipantId);

            // -------------------------
            // EVENT WINNER
            // -------------------------
            modelBuilder.Entity<EventWinner>()
                .HasOne(w => w.Reward)
                .WithMany(r => r.Winners)
                .HasForeignKey(w => w.RewardId);

            modelBuilder.Entity<EventWinner>()
                .HasOne(w => w.RewardCode)
                .WithOne()
                .HasForeignKey<EventWinner>(w => w.RewardCodePoolId)
                .IsRequired(false);

            // -------------------------
            // MERCHANT CATEGORY
            // -------------------------
            modelBuilder.Entity<MerchantCategory>()
                .HasMany(c => c.Merchants)
                .WithOne(m => m.Category)
                .HasForeignKey(m => m.MerchantCategoryId);

            // -------------------------
            // MERCHANT -> TRANSACTION
            // -------------------------
            modelBuilder.Entity<Merchant>()
                .HasMany(m => m.Transactions)
                .WithOne(t => t.Merchant)
                .HasForeignKey(t => t.MerchantId);

            // -------------------------
            // REWARD CODE POOL
            // -------------------------
            modelBuilder.Entity<RewardCodePool>()
                .HasOne(rc => rc.Reward)
                .WithMany(r => r.RewardCodes)
                .HasForeignKey(rc => rc.EventRewardId);
        }
    }
}
