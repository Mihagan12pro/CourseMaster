using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseMaster.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261210154125_AddMigrationSolutions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ModerationSolutions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                IsAccepted = table.Column<bool>(type: "boolean", nullable: false),
                CourseId = table.Column<Guid>(type: "uuid", nullable: false),
                DateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Comment = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ModerationSolutions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ModerationSolutions_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ModerationSolutions_CourseId",
            table: "ModerationSolutions",
            column: "CourseId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ModerationSolutions");
    }
}
