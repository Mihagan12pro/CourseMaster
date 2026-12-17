using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseMaster.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261213130148_FixSaltId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "id",
            table: "Salts",
            newName: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Id",
            table: "Salts",
            newName: "id");
    }
}
