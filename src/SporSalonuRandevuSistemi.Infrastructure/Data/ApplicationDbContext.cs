using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Common;
using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor? httpContextAccessor = null)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<ShiftDefinition> ShiftDefinitions { get; set; }
    public DbSet<ShiftAssignment> ShiftAssignments { get; set; }
    public DbSet<Holiday> Holidays { get; set; }
    public DbSet<EducationPackage> EducationPackages { get; set; }
    public DbSet<CustomerPackage> CustomerPackages { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<CompensationCredit> CompensationCredits { get; set; }
    public DbSet<BonusRule> BonusRules { get; set; }
    public DbSet<Bonus> Bonuses { get; set; }
    public DbSet<EmailReminder> EmailReminders { get; set; }
    public DbSet<TenantEmailSettings> TenantEmailSettings { get; set; }
    public DbSet<EmailTemplate> EmailTemplates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply multi-tenant query filter to all entities that inherit from BaseEntity
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(ApplicationDbContext)
                    .GetMethod(nameof(GetTenantFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)?
                    .MakeGenericMethod(entityType.ClrType);

                if (method != null)
                {
                    var filter = method.Invoke(null, new object[] { this });
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter((System.Linq.Expressions.LambdaExpression)filter!);
                }
            }
        }

        // Configure entities
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ContactEmail).IsRequired().HasMaxLength(200);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.MaxCompensationHours).IsRequired().HasDefaultValue(10);
            entity.Property(e => e.CompensationExpirationType).IsRequired().HasMaxLength(20).HasDefaultValue("Monthly");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).IsRequired();
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasIndex(e => new { e.Email, e.TenantId }).IsUnique();
            entity.HasIndex(e => e.Email)
                .HasDatabaseName("IX_Users_Email");
            
            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Level).IsRequired();
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Capacity).IsRequired();
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();
        });

        modelBuilder.Entity<ShiftDefinition>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();
        });

        modelBuilder.Entity<ShiftAssignment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.IsHoliday).IsRequired();
            entity.Property(e => e.IsOvertimeWork).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasOne(e => e.Trainer)
                .WithMany(t => t.ShiftAssignments)
                .HasForeignKey(e => e.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ShiftDefinition)
                .WithMany(s => s.Assignments)
                .HasForeignKey(e => e.ShiftDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index for trainer-specific shift queries
            entity.HasIndex(e => new { e.TrainerId, e.Date })
                .HasDatabaseName("IX_ShiftAssignments_TrainerId_Date");

            // Index for tenant-based monthly shift queries (rotation system)
            entity.HasIndex(e => new { e.TenantId, e.Date })
                .HasDatabaseName("IX_ShiftAssignments_TenantId_Date");
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.Description).IsRequired().HasMaxLength(200);
            entity.Property(e => e.TenantId).IsRequired();

            // Index for tenant-based holiday queries (rotation system)
            entity.HasIndex(e => new { e.TenantId, e.Date })
                .HasDatabaseName("IX_Holidays_TenantId_Date");
        });

        modelBuilder.Entity<EducationPackage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.WeeklyLessonCount).IsRequired();
            entity.Property(e => e.HourlyRate).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.DurationDays).IsRequired();
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();
        });

        modelBuilder.Entity<CustomerPackage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.EndDate).IsRequired();
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Packages)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.EducationPackage)
                .WithMany(p => p.CustomerPackages)
                .HasForeignKey(e => e.EducationPackageId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.CustomerId, e.IsActive, e.EndDate })
                .HasDatabaseName("IX_CustomerPackages_CustomerId_IsActive_EndDate");
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DateTime).IsRequired();
            entity.Property(e => e.DurationMinutes).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.IsCompensation).IsRequired();
            entity.Property(e => e.IsHolidayWork).IsRequired();
            entity.Property(e => e.AttendanceConfirmed).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Appointments)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Trainer)
                .WithMany(t => t.Appointments)
                .HasForeignKey(e => e.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Room)
                .WithMany(r => r.Appointments)
                .HasForeignKey(e => e.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CompensationCredit)
                .WithOne(c => c.UsedInAppointment)
                .HasForeignKey<Appointment>(e => e.CompensationCreditId)
                .OnDelete(DeleteBehavior.Restrict);

            // Single column indexes
            entity.HasIndex(e => e.DateTime)
                .HasDatabaseName("IX_Appointments_DateTime");
            entity.HasIndex(e => e.CustomerId)
                .HasDatabaseName("IX_Appointments_CustomerId");
            entity.HasIndex(e => e.TrainerId)
                .HasDatabaseName("IX_Appointments_TrainerId");
            entity.HasIndex(e => e.RoomId)
                .HasDatabaseName("IX_Appointments_RoomId");
            
            // Composite indexes
            entity.HasIndex(e => new { e.DateTime, e.Status })
                .HasDatabaseName("IX_Appointments_DateTime_Status");
            entity.HasIndex(e => new { e.Status, e.DateTime })
                .HasDatabaseName("IX_Appointments_Status_DateTime");
            entity.HasIndex(e => new { e.DateTime, e.RoomId });
            entity.HasIndex(e => new { e.DateTime, e.TrainerId });
            entity.HasIndex(e => new { e.CustomerId, e.DateTime });
        });

        modelBuilder.Entity<CompensationCredit>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.ExpiresAt).IsRequired();
            entity.Property(e => e.IsUsed).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.CompensationCredits)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.MissedAppointment)
                .WithMany()
                .HasForeignKey(e => e.MissedAppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Composite index for active credits queries
            entity.HasIndex(e => new { e.CustomerId, e.IsUsed, e.ExpiresAt })
                .HasDatabaseName("IX_CompensationCredits_CustomerId_IsUsed_ExpiresAt");
            
            // Index for tenant-based queries
            entity.HasIndex(e => e.TenantId)
                .HasDatabaseName("IX_CompensationCredits_TenantId");
        });

        modelBuilder.Entity<BonusRule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CalculationType).IsRequired();
            entity.Property(e => e.Value).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasOne(e => e.EducationPackage)
                .WithMany(p => p.BonusRules)
                .HasForeignKey(e => e.EducationPackageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Bonus>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.CalculatedAt).IsRequired();
            entity.Property(e => e.IsPaid).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            entity.HasOne(e => e.Trainer)
                .WithMany(t => t.Bonuses)
                .HasForeignKey(e => e.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Appointment)
                .WithOne(a => a.Bonus)
                .HasForeignKey<Bonus>(e => e.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.BonusRule)
                .WithMany(r => r.Bonuses)
                .HasForeignKey(e => e.BonusRuleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.TrainerId, e.CalculatedAt });
            entity.HasIndex(e => new { e.TrainerId, e.IsPaid });
        });

        modelBuilder.Entity<EmailReminder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AppointmentId).IsRequired();
            entity.Property(e => e.CustomerId).IsRequired();
            entity.Property(e => e.ScheduledSendTime).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.RetryCount).IsRequired().HasDefaultValue(0);
            entity.Property(e => e.SentAt);
            entity.Property(e => e.ErrorMessage);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.TenantId).IsRequired();

            // Performance indexes
            entity.HasIndex(e => new { e.ScheduledSendTime, e.Status })
                .HasDatabaseName("IX_EmailReminders_ScheduledSendTime_Status");
            entity.HasIndex(e => e.AppointmentId)
                .HasDatabaseName("IX_EmailReminders_AppointmentId");
            entity.HasIndex(e => e.TenantId)
                .HasDatabaseName("IX_EmailReminders_TenantId");
        });

        modelBuilder.Entity<TenantEmailSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TenantId).IsRequired();
            entity.Property(e => e.SmtpHost).IsRequired().HasMaxLength(255);
            entity.Property(e => e.SmtpPort).IsRequired();
            entity.Property(e => e.UseSsl).IsRequired();
            entity.Property(e => e.SenderEmail).IsRequired().HasMaxLength(255);
            entity.Property(e => e.SenderName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.EncryptedPassword).IsRequired();
            entity.Property(e => e.IsEnabled).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.LastTestedAt);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint on TenantId (one settings per tenant)
            entity.HasIndex(e => e.TenantId)
                .IsUnique()
                .HasDatabaseName("IX_TenantEmailSettings_TenantId");
        });

        modelBuilder.Entity<EmailTemplate>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TenantId).IsRequired();
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(500);
            entity.Property(e => e.BodyTemplate).IsRequired();
            entity.Property(e => e.IsDefault).IsRequired().HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint on TenantId (one template per tenant)
            entity.HasIndex(e => e.TenantId)
                .IsUnique()
                .HasDatabaseName("IX_EmailTemplates_TenantId");
        });
    }

    public override int SaveChanges()
    {
        SetTenantId();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetTenantId();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetTenantId()
    {
        var currentTenantId = GetCurrentTenantId();

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added && entry.Entity.TenantId == 0)
            {
                entry.Entity.TenantId = currentTenantId;
            }
        }
    }

    private int GetCurrentTenantId()
    {
        var tenantIdClaim = _httpContextAccessor?.HttpContext?.User?.FindFirst("TenantId")?.Value;
        if (int.TryParse(tenantIdClaim, out var tenantId))
        {
            return tenantId;
        }
        return 0;
    }

    private static System.Linq.Expressions.Expression<Func<TEntity, bool>> GetTenantFilter<TEntity>(ApplicationDbContext context)
        where TEntity : BaseEntity
    {
        return e => e.TenantId == context.GetCurrentTenantId();
    }
}
