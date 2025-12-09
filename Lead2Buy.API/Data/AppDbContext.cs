using Microsoft.EntityFrameworkCore;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lead2Buy.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Contact> Contacts { get; set; } = null!;
        public DbSet<Interaction> Interactions { get; set; } = null!;
        public DbSet<CrmTask> CrmTasks { get; set; } = null!;
        public DbSet<ChatJob> ChatJobs { get; set; } = null!;
        public DbSet<NetworkContact> NetworkContacts { get; set; } = null!;
        public DbSet<FunnelStage> FunnelStages { get; set; } = null!;
        public DbSet<StageResponsibility> StageResponsibilities { get; set; } = null!;
        public DbSet<UserActivity> UserActivities { get; set; } = null!;
        public DbSet<UserPreferences> UserPreferences { get; set; } = null!;
        public DbSet<Campaign> Campaigns { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("pgcrypto");

            // 🔑 Força EF a usar "Users" com U maiúsculo
            modelBuilder.Entity<User>().ToTable("Users");

            modelBuilder.Entity<User>().Property(u => u.Id).HasDefaultValueSql("gen_random_uuid()");
            modelBuilder.Entity<Contact>().Property(c => c.Id).HasDefaultValueSql("gen_random_uuid()");
            modelBuilder.Entity<CrmTask>().Property(t => t.Id).HasDefaultValueSql("gen_random_uuid()");
            modelBuilder.Entity<Interaction>().Property(i => i.Id).HasDefaultValueSql("gen_random_uuid()");
            modelBuilder.Entity<NetworkContact>().Property(n => n.Id).HasDefaultValueSql("gen_random_uuid()");
            modelBuilder.Entity<ChatJob>().Property(j => j.Id).HasDefaultValueSql("gen_random_uuid()");
            modelBuilder.Entity<FunnelStage>().Property(f => f.Id).HasDefaultValueSql("gen_random_uuid()");
            modelBuilder.Entity<StageResponsibility>().Property(s => s.Id).HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<UserActivity>(b =>
            {
                b.ToTable("UserActivities");
                b.HasKey(x => x.Id);
                b.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
                b.Property(x => x.OccurredAt).IsRequired();
                b.Property(x => x.ActionType).HasMaxLength(50).IsRequired();
                b.Property(x => x.Details).HasMaxLength(500);

                b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                b.HasOne(x => x.Contact).WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserPreferences>(b =>
            {
                b.HasKey(x => x.UserId);

                var stringListConverter = new ValueConverter<List<string>, string>(
                    v => v == null ? string.Empty : string.Join(';', v),
                    v => string.IsNullOrWhiteSpace(v)
                        ? new List<string>()
                        : v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
                );

                var stringListComparer = new ValueComparer<List<string>>(
                    (c1, c2) => (c1 ?? new List<string>()).SequenceEqual(c2 ?? new List<string>()),
                    c => (c ?? new List<string>()).Aggregate(
                        0,
                        (acc, item) => HashCode.Combine(acc, item == null ? 0 : item.GetHashCode())
                    ),
                    c => c == null ? new List<string>() : c.ToList()
                );

                b.Property(x => x.ActiveWidgets)
                    .HasConversion(stringListConverter)
                    .Metadata.SetValueComparer(stringListComparer);
            });
        }
    }
}
