using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseMaster.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261213153239_FixAddCourseAuthorsPivotTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CourseAuthor_Courses_CourseId",
            table: "CourseAuthor");

        migrationBuilder.DropForeignKey(
            name: "FK_CourseAuthor_Users_AuthorId",
            table: "CourseAuthor");

        migrationBuilder.DropPrimaryKey(
            name: "PK_CourseAuthor",
            table: "CourseAuthor");

        migrationBuilder.RenameTable(
            name: "CourseAuthor",
            newName: "CourseAuthors");

        migrationBuilder.RenameIndex(
            name: "IX_CourseAuthor_CourseId",
            table: "CourseAuthors",
            newName: "IX_CourseAuthors_CourseId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_CourseAuthors",
            table: "CourseAuthors",
            columns: new[] { "AuthorId", "CourseId" });

        migrationBuilder.AddForeignKey(
            name: "FK_CourseAuthors_Courses_CourseId",
            table: "CourseAuthors",
            column: "CourseId",
            principalTable: "Courses",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_CourseAuthors_Users_AuthorId",
            table: "CourseAuthors",
            column: "AuthorId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CourseAuthors_Courses_CourseId",
            table: "CourseAuthors");

        migrationBuilder.DropForeignKey(
            name: "FK_CourseAuthors_Users_AuthorId",
            table: "CourseAuthors");

        migrationBuilder.DropPrimaryKey(
            name: "PK_CourseAuthors",
            table: "CourseAuthors");

        migrationBuilder.RenameTable(
            name: "CourseAuthors",
            newName: "CourseAuthor");

        migrationBuilder.RenameIndex(
            name: "IX_CourseAuthors_CourseId",
            table: "CourseAuthor",
            newName: "IX_CourseAuthor_CourseId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_CourseAuthor",
            table: "CourseAuthor",
            columns: new[] { "AuthorId", "CourseId" });

        migrationBuilder.AddForeignKey(
            name: "FK_CourseAuthor_Courses_CourseId",
            table: "CourseAuthor",
            column: "CourseId",
            principalTable: "Courses",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_CourseAuthor_Users_AuthorId",
            table: "CourseAuthor",
            column: "AuthorId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
