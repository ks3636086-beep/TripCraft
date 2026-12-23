using Microsoft.EntityFrameworkCore;
using TripCraft.Models;

namespace TripCraft.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<TourPackage> TourPackages => Set<TourPackage>();
    public DbSet<TripInquiry> TripInquiries => Set<TripInquiry>();
    public DbSet<Destination> Destinations { get; set; }
    public DbSet<Offer> Offers { get; set; }

    public DbSet<CustomTourRequest> CustomTourRequests { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TourPackage>(entity =>
        {
            entity.Property(p => p.Price)
                  .HasColumnType("decimal(10,2)");

            entity.Property(p => p.CreatedAt)
                  .HasDefaultValueSql("GETDATE()");
        });
    }

}