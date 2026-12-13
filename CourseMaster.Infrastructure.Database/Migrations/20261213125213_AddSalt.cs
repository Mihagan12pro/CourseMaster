using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseMaster.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261213125213_AddSalt : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "SaltId",
            table: "Users",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateTable(
            name: "Salts",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                Value = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Salts", x => x.id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Salts");

        migrationBuilder.DropColumn(
            name: "SaltId",
            table: "Users");
    }
}
