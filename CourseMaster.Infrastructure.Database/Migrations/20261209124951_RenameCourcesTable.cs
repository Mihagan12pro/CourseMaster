using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseMaster.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261209124951_RenameCourcesTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_Cources",
            table: "Cources");

        migrationBuilder.RenameTable(
            name: "Cources",
            newName: "Courses");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Courses",
            table: "Courses",
            column: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_Courses",
            table: "Courses");

        migrationBuilder.RenameTable(
            name: "Courses",
            newName: "Cources");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Cources",
            table: "Cources",
            column: "Id");
    }
}
