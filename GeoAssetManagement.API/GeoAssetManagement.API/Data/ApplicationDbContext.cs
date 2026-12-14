using GeoAssetManagement.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssetManagement.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Asset> Assets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Asset>().HasData(
                new Asset
                {
                    Id = 1,
                    Name = "Washington Office",
                    AssetType = "Building",
                    Description = "Main administrative office",
                    Latitude = 38.8977,
                    Longitude = -77.0365
                },
                new Asset
                {
                    Id = 2,
                    Name = "Lincoln Memorial",
                    AssetType = "Monument",
                    Description = "Historic national monument",
                    Latitude = 38.8893,
                    Longitude = -77.0502
                },
                new Asset
                {
                    Id = 3,
                    Name = "Union Station",
                    AssetType = "Transportation",
                    Description = "Washington DC transportation hub",
                    Latitude = 38.8977,
                    Longitude = -77.0064
                }
            );
        }
    }
}
