using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoAssetManagement.API.Migrations;

/// <inheritdoc />
public partial class _20261213012546_SeedInitialAssets : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Assets",
            columns: new[] { "Id", "AssetType", "Description", "Latitude", "Longitude", "Name" },
            values: new object[,]
            {
                { 1, "Building", "Main administrative office", 38.8977, -77.036500000000004, "Washington Office" },
                { 2, "Monument", "Historic national monument", 38.889299999999999, -77.050200000000004, "Lincoln Memorial" },
                { 3, "Transportation", "Washington DC transportation hub", 38.8977, -77.006399999999999, "Union Station" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Assets",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Assets",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Assets",
            keyColumn: "Id",
            keyValue: 3);
    }
}
