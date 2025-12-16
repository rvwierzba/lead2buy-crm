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

        public DbSet<Lead> Leads { get; set; } = null!;
        public DbSet<Contact> Contacts { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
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

            // USERS
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<User>()
                .Property(u => u.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            // Default UUID para várias entidades
            modelBuilder.Entity<Contact>()
                .Property(c => c.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<Lead>()
                .Property(l => l.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<CrmTask>()
                .Property(t => t.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<Interaction>()
                .Property(i => i.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<NetworkContact>()
                .Property(n => n.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<ChatJob>()
                .Property(j => j.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<FunnelStage>()
                .Property(f => f.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            modelBuilder.Entity<StageResponsibility>()
                .Property(s => s.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            // LEAD
            modelBuilder.Entity<Lead>(entity =>
            {
                entity.ToTable("Leads");

                entity.HasKey(l => l.Id);

                entity.Property(l => l.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(l => l.Phone)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(l => l.Email)
                    .HasMaxLength(150);

                entity.Property(l => l.Source)
                    .HasMaxLength(50);

                entity.Property(l => l.Gender)
                    .HasMaxLength(20);

                entity.Property(l => l.Cep)
                    .HasMaxLength(9);

                entity.Property(l => l.Street)
                    .HasMaxLength(200);

                entity.Property(l => l.Number)
                    .HasMaxLength(20);

                entity.Property(l => l.Neighborhood)
                    .HasMaxLength(100);

                entity.Property(l => l.City)
                    .HasMaxLength(100);

                entity.Property(l => l.State)
                    .HasMaxLength(2);

                entity.HasOne(l => l.FunnelStage)
                    .WithMany(f => f.Leads)
                    .HasForeignKey(l => l.FunnelStageId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.ResponsibleUser)
                    .WithMany()
                    .HasForeignKey(l => l.ResponsibleUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // CONTACT (estratégico)
            modelBuilder.Entity<Contact>(entity =>
            {
                entity.ToTable("Contacts");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.Phone)
                    .HasMaxLength(20);

                entity.Property(c => c.Email)
                    .HasMaxLength(150);

                entity.Property(c => c.Facebook)
                    .HasMaxLength(300);

                entity.Property(c => c.Instagram)
                    .HasMaxLength(300);

                entity.Property(c => c.Whatsapp)
                    .HasMaxLength(100);

                entity.Property(c => c.X)
                    .HasMaxLength(300);

                entity.Property(c => c.Youtube)
                    .HasMaxLength(300);

                entity.Property(c => c.Description)
                    .HasMaxLength(1000);

                entity.HasOne(c => c.User)
                    .WithMany()
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // FUNNEL STAGE
            modelBuilder.Entity<FunnelStage>(entity =>
            {
                entity.ToTable("FunnelStages");

                entity.HasKey(f => f.Id);

                entity.Property(f => f.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(f => f.Order)
                    .IsRequired();

                entity.Property(f => f.IsFinal)
                    .IsRequired();
            });

            // USER ACTIVITY (AGORA BASEADO EM LEAD)
            modelBuilder.Entity<UserActivity>(b =>
            {
                b.ToTable("UserActivities");

                b.HasKey(x => x.Id);

                b.Property(x => x.Id)
                    .HasDefaultValueSql("gen_random_uuid()");

                b.Property(x => x.OccurredAt)
                    .IsRequired();

                b.Property(x => x.ActionType)
                    .HasMaxLength(50)
                    .IsRequired();

                b.Property(x => x.Details)
                    .HasMaxLength(500);

                b.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(x => x.Lead)
                    .WithMany() // se depois você criar ICollection<UserActivity> em Lead, ajusta aqui
                    .HasForeignKey(x => x.LeadId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // USER PREFERENCES (lista de strings)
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
