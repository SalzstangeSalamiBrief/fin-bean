using FinBean.Database.Seeds;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinBean.Database.Migrations;

/// <inheritdoc />
public partial class _20261230150651_SeedInitialAnxietySituations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        var seed = FileSeeder.ReadSeed("1_InitialAnxietySituations.sql");
        migrationBuilder.Sql(seed);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {

    }
}
