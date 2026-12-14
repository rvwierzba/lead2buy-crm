using Lead2Buy.API.Domain;
using Lead2Buy.API.Enums;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ENTIDADES PRINCIPAIS
        public DbSet<User> Users => Set<User>();
        public DbSet<Lead> Leads => Set<Lead>();
        public DbSet<LeadSource> LeadSources => Set<LeadSource>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Interaction> Interactions => Set<Interaction>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<ActionItem> Actions => Set<ActionItem>();
        public DbSet<Opportunity> Opportunities => Set<Opportunity>();
        public DbSet<ConvertedClient> ConvertedClients => Set<ConvertedClient>();
        public DbSet<GoalAudit> GoalAudits { get; set; }
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<Goal> Goals => Set<Goal>();
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<NetworkContact> NetworkContacts => Set<NetworkContact>();
        public DbSet<Proposal> Proposals => Set<Proposal>();
        public DbSet<LeadFile> LeadFiles => Set<LeadFile>();
        public DbSet<NotificationItem> Notifications => Set<NotificationItem>();
        public DbSet<UserPreference> UserPreferences => Set<UserPreference>();
        public DbSet<ChatConversation> ChatConversations => Set<ChatConversation>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================
            // GOALS (ENUM COMO STRING)
            // ============================
            modelBuilder.Entity<Goal>()
                .Property(g => g.Type)
                .HasConversion<string>() // salva como texto no banco
                .HasMaxLength(20);

            modelBuilder.Entity<Goal>()
                .Property(g => g.Period)
                .HasMaxLength(20);

            modelBuilder.Entity<Goal>()
                .HasOne(g => g.User)
                .WithMany()
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ============================
            // LEAD → ADDRESS (1:1)
            // ============================
            modelBuilder.Entity<Lead>()
                .HasOne(l => l.Address)
                .WithOne(a => a.Lead)
                .HasForeignKey<Address>(a => a.LeadId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================
            // LEAD → OPPORTUNITY (1:1)
            // ============================
            modelBuilder.Entity<Lead>()
                .HasOne(l => l.Opportunity)
                .WithOne(o => o.Lead)
                .HasForeignKey<Opportunity>(o => o.LeadId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================
            // LEAD → CONVERTED CLIENT (1:1)
            // ============================
            modelBuilder.Entity<Lead>()
                .HasOne(l => l.ConvertedClient)
                .WithOne(c => c.Lead)
                .HasForeignKey<ConvertedClient>(c => c.LeadId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================
            // LEAD → ACTIONS (1:N)
            // ============================
            modelBuilder.Entity<ActionItem>()
                .HasOne(a => a.Lead)
                .WithMany(l => l.Actions)
                .HasForeignKey(a => a.LeadId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================
            // LEAD → APPOINTMENTS (1:N)
            // ============================
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Lead)
                .WithMany(l => l.Appointments)
                .HasForeignKey(a => a.LeadId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================
            // LEAD → INTERACTIONS (1:N)
            // ============================
            modelBuilder.Entity<Interaction>()
                .HasOne(i => i.Lead)
                .WithMany(l => l.Interactions)
                .HasForeignKey(i => i.LeadId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================
            // USER → ACTIONS (1:N)
            // ============================
            modelBuilder.Entity<ActionItem>()
                .HasOne(a => a.ResponsibleUser)
                .WithMany()
                .HasForeignKey(a => a.ResponsibleUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ============================
            // USER → APPOINTMENTS (1:N)
            // ============================
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.ResponsibleUser)
                .WithMany()
                .HasForeignKey(a => a.ResponsibleUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ============================
            // USER → LEADS (1:N)
            // ============================
            modelBuilder.Entity<Lead>()
                .HasOne(l => l.ResponsibleUser)
                .WithMany()
                .HasForeignKey(l => l.ResponsibleUserId)
                .OnDelete(DeleteBehavior.SetNull);


            /*====================================
               USER <--- ---> COMPANY
            =====================================*/
            modelBuilder.Entity<Company>()
                .HasIndex(c => c.NormalizedName)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Company)
                .WithMany(c => c.Users)
                .HasForeignKey(u => u.CompanyId);
            

            // ============================
            // LEAD → SOURCE (N:1)
            // ============================
            modelBuilder.Entity<Lead>()
                .HasOne(l => l.Source)
                .WithMany()
                .HasForeignKey(l => l.SourceId)
                .OnDelete(DeleteBehavior.SetNull);

            // ============================
            // ÍNDICES IMPORTANTES
            // ============================
            modelBuilder.Entity<Lead>()
                .HasIndex(l => l.Email);

            modelBuilder.Entity<Lead>()
                .HasIndex(l => l.Phone);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
