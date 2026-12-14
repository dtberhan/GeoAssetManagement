using GeoAssetManagement.API.Data;
using GeoAssetManagement.API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoAssetManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        public AssetsController(ApplicationDbContext _context)
        {
            context = _context;
        }

        //Get: api/assets
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Asset>>> GetAssets()

        {
            var assets = await context.Assets.ToListAsync(); ;
            return Ok(assets);
        }

        //Get: api/assets/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Asset>> GetAsset(int id)
        {
            var asset = await context.Assets.FindAsync(id);
            if (asset == null)
            {
                return NotFound();
            }
            return Ok(asset);
        }

        //Post: api/assets
        [HttpPost]
        public async Task<ActionResult<Asset>> CreateAsset(Asset asset)
        {
            context.Assets.Add(asset);
            await context.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetAsset),
                new { id = asset.Id },
                asset
                );
        }

        // UPDATE: Modify existing asset
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsset(
            int id,
            Asset updatedAsset)
        {
            var asset = await context.Assets.FindAsync(id);

            if (asset == null)
                return NotFound();

            asset.Name = updatedAsset.Name;
            asset.AssetType = updatedAsset.AssetType;
            asset.Description = updatedAsset.Description;
            asset.Latitude = updatedAsset.Latitude;
            asset.Longitude = updatedAsset.Longitude;

            await context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: Remove asset
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            var asset = await context.Assets.FindAsync(id);

            if (asset == null)
                return NotFound();

            context.Assets.Remove(asset);

            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
