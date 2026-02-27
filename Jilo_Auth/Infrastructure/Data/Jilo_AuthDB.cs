namespace Jilo_Auth.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Jilo_Auth.Domain.Model;

public class Jilo_AuthDB: DbContext
{
    
    public Jilo_AuthDB(DbContextOptions<Jilo_AuthDB> options) : base(options)
    {
        
    }
    
    public DbSet<User> User { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("uuid-ossp");
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("user");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("uuid_generate_v4()")
                .ValueGeneratedOnAdd()
                .IsRequired();
            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(100);
            entity.Property(e => e.HashedPassword)
                .HasColumnName("Hashedpassword")
                .IsRequired();
            entity.Property(e => e.PhoneNumber)
                .HasColumnName("PhoneNumber")
                .IsRequired();
            entity.Property(e => e.Online)
                .HasColumnName("Online")
                .IsRequired();
        });
    }
}