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
}