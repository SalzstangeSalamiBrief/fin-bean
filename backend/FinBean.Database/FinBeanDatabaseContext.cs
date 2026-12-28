using System.ComponentModel.DataAnnotations;
using FinBean.Database.Models;
using FinBean.Database.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FinBean.Database;

public class FinBeanDatabaseContext(IOptions<DatabaseOptions> databaseOptions): DbContext
{
    public DbSet<UserProfile> UserProfiles { get; set; }
    
    public DbSet<AnxietySituation> AnxietySituations { get; set; }
    
    public DbSet<AnxietySituationSnapshot> AnxietySituationSnapshots { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(databaseOptions.Value.GetConnectionString());
    }
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>()
            .HasKey(up => up.Id);

        modelBuilder.Entity<UserProfile>()
            .HasIndex(up => up.KeycloakUserId)
            .IsUnique();

        modelBuilder.Entity<AnxietySituation>()
            .HasKey(a => a.Id);
        modelBuilder.Entity<AnxietySituation>()
            .HasMany(situation => situation.AnxietySituationSnapshots)
            .WithOne(situationSnapshot => situationSnapshot.Situation)
            .HasForeignKey(snapshot => snapshot.SituationId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
    
    public override int SaveChanges()
    {
        ValidateEntities();
        ApplyAuditFields();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ValidateEntities();
        ApplyAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ValidateEntities()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.Entity is AnxietySituationSnapshot or AnxietySituation
                && entry.State is EntityState.Added or EntityState.Modified)
            {
                Validator.ValidateObject(entry.Entity, new ValidationContext(entry.Entity), validateAllProperties: true);
            }
        }
    }

    private void ApplyAuditFields()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                    break;

                case EntityState.Modified:
                    entry.Property(e => e.CreatedAt).IsModified = false; // never overwrite
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }
    }
}