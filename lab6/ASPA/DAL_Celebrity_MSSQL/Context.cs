using DAL_Celebrity;
using Microsoft.EntityFrameworkCore;

namespace DAL_Celebrity_MSSQL;

public sealed class Context(string connectionString) : DbContext
{
    private readonly string _connectionString =
        connectionString ?? throw new ArgumentNullException(nameof(connectionString));

    public DbSet<Celebrity> Celebrities => Set<Celebrity>();
    public DbSet<Lifeevent> Lifeevents => Set<Lifeevent>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(_connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Celebrity>(entity =>
        {
            entity.ToTable("Celebrities");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.FullName).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Nationality).HasMaxLength(2).IsRequired();
            entity.Property(item => item.ReqPhotoPath).HasMaxLength(260);
        });

        modelBuilder.Entity<Lifeevent>(entity =>
        {
            entity.ToTable("Lifeevents");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Description).HasMaxLength(1000).IsRequired();
            entity.Property(item => item.ReqPhotoPath).HasMaxLength(260);
            entity
                .HasOne<Celebrity>()
                .WithMany()
                .HasForeignKey(item => item.CelebrityId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
