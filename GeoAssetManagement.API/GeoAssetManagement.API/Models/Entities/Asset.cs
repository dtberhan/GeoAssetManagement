using System.ComponentModel.DataAnnotations;

namespace GeoAssetManagement.API.Models.Entities
{
    public class Asset
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string AssetType { get; set; } = string.Empty;
        public string? Description { get; set; }

        [Range(-90, 90)]
        public double Latitude { get; set; }
        [Range(-180, 180)]
        public double Longitude { get; set; }
    }
}
