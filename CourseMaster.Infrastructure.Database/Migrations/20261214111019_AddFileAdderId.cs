using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseMaster.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261214111019_AddFileAdderId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CourseFiles_Courses_CourseId",
            table: "CourseFiles");

        migrationBuilder.DropPrimaryKey(
            name: "PK_CourseFiles",
            table: "CourseFiles");

        migrationBuilder.RenameTable(
            name: "CourseFiles",
            newName: "CoursesFiles");

        migrationBuilder.RenameIndex(
            name: "IX_CourseFiles_CourseId",
            table: "CoursesFiles",
            newName: "IX_CoursesFiles_CourseId");

        migrationBuilder.AddColumn<Guid>(
            name: "AdderId",
            table: "CoursesFiles",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddPrimaryKey(
            name: "PK_CoursesFiles",
            table: "CoursesFiles",
            column: "Id");

        migrationBuilder.CreateIndex(
            name: "IX_CoursesFiles_AdderId",
            table: "CoursesFiles",
            column: "AdderId");

        migrationBuilder.AddForeignKey(
            name: "FK_CoursesFiles_Courses_CourseId",
            table: "CoursesFiles",
            column: "CourseId",
            principalTable: "Courses",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_CoursesFiles_Users_AdderId",
            table: "CoursesFiles",
            column: "AdderId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CoursesFiles_Courses_CourseId",
            table: "CoursesFiles");

        migrationBuilder.DropForeignKey(
            name: "FK_CoursesFiles_Users_AdderId",
            table: "CoursesFiles");

        migrationBuilder.DropPrimaryKey(
            name: "PK_CoursesFiles",
            table: "CoursesFiles");

        migrationBuilder.DropIndex(
            name: "IX_CoursesFiles_AdderId",
            table: "CoursesFiles");

        migrationBuilder.DropColumn(
            name: "AdderId",
            table: "CoursesFiles");

        migrationBuilder.RenameTable(
            name: "CoursesFiles",
            newName: "CourseFiles");

        migrationBuilder.RenameIndex(
            name: "IX_CoursesFiles_CourseId",
            table: "CourseFiles",
            newName: "IX_CourseFiles_CourseId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_CourseFiles",
            table: "CourseFiles",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_CourseFiles_Courses_CourseId",
            table: "CourseFiles",
            column: "CourseId",
            principalTable: "Courses",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
