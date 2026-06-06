using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnhanceExerciseCatalogStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExerciseType",
                table: "Exercises");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Exercises",
                newName: "Warnings");

            migrationBuilder.RenameColumn(
                name: "ApplicableParameters",
                table: "Exercises",
                newName: "Tips");

            migrationBuilder.AddColumn<int>(
                name: "ExerciseId",
                table: "SuggestedExercises",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "SuggestedExercises",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Exercises",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Instructions",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "DurationMinutes",
                table: "Exercises",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Difficulty",
                table: "Exercises",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Exercises",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "Benefits",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Calories",
                table: "Exercises",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Exercises",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Equipment",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Exercises",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullDescription",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Images",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Intensity",
                table: "Exercises",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeatured",
                table: "Exercises",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPremium",
                table: "Exercises",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Metadata",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShortDescription",
                table: "Exercises",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Exercises",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Steps",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TargetMuscles",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailUrl",
                table: "Exercises",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Exercises",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Exercises",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoUrl",
                table: "Exercises",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.Sql(@"
UPDATE [Exercises]
SET [ExternalId] = CONCAT('legacy-', [Id])
WHERE [ExternalId] IS NULL OR LTRIM(RTRIM([ExternalId])) = '';");

            migrationBuilder.Sql(@"
;WITH DuplicateExternalIds AS
(
    SELECT [Id], ROW_NUMBER() OVER (PARTITION BY [ExternalId] ORDER BY [Id]) AS [RowNum]
    FROM [Exercises]
)
UPDATE e
SET [ExternalId] = CONCAT(e.[ExternalId], '-', e.[Id])
FROM [Exercises] e
INNER JOIN DuplicateExternalIds d ON e.[Id] = d.[Id]
WHERE d.[RowNum] > 1;");

            migrationBuilder.Sql(@"
UPDATE [Exercises]
SET [Slug] = CONCAT('exercise-', [Id])
WHERE [Slug] IS NULL OR LTRIM(RTRIM([Slug])) = '';");

            migrationBuilder.Sql(@"
;WITH DuplicateSlugs AS
(
    SELECT [Id], ROW_NUMBER() OVER (PARTITION BY [Slug] ORDER BY [Id]) AS [RowNum]
    FROM [Exercises]
)
UPDATE e
SET [Slug] = CONCAT(e.[Slug], '-', e.[Id])
FROM [Exercises] e
INNER JOIN DuplicateSlugs d ON e.[Id] = d.[Id]
WHERE d.[RowNum] > 1;");

            migrationBuilder.CreateIndex(
                name: "IX_SuggestedExercises_ExerciseId",
                table: "SuggestedExercises",
                column: "ExerciseId");

            migrationBuilder.CreateIndex(
                name: "IX_SuggestedExercises_UserId_ExerciseId",
                table: "SuggestedExercises",
                columns: new[] { "UserId", "ExerciseId" },
                unique: true,
                filter: "[ExerciseId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_ExternalId",
                table: "Exercises",
                column: "ExternalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_IsActive_Category_Difficulty",
                table: "Exercises",
                columns: new[] { "IsActive", "Category", "Difficulty" });

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_Name",
                table: "Exercises",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_Slug",
                table: "Exercises",
                column: "Slug",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SuggestedExercises_Exercises_ExerciseId",
                table: "SuggestedExercises",
                column: "ExerciseId",
                principalTable: "Exercises",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuggestedExercises_Exercises_ExerciseId",
                table: "SuggestedExercises");

            migrationBuilder.DropIndex(
                name: "IX_SuggestedExercises_ExerciseId",
                table: "SuggestedExercises");

            migrationBuilder.DropIndex(
                name: "IX_SuggestedExercises_UserId_ExerciseId",
                table: "SuggestedExercises");

            migrationBuilder.DropIndex(
                name: "IX_Exercises_ExternalId",
                table: "Exercises");

            migrationBuilder.DropIndex(
                name: "IX_Exercises_IsActive_Category_Difficulty",
                table: "Exercises");

            migrationBuilder.DropIndex(
                name: "IX_Exercises_Name",
                table: "Exercises");

            migrationBuilder.DropIndex(
                name: "IX_Exercises_Slug",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "ExerciseId",
                table: "SuggestedExercises");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "SuggestedExercises");

            migrationBuilder.DropColumn(
                name: "Benefits",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Calories",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Equipment",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "FullDescription",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Images",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Intensity",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "IsFeatured",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "IsPremium",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Metadata",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "ShortDescription",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Steps",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "TargetMuscles",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "ThumbnailUrl",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "VideoUrl",
                table: "Exercises");

            migrationBuilder.RenameColumn(
                name: "Warnings",
                table: "Exercises",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "Tips",
                table: "Exercises",
                newName: "ApplicableParameters");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Exercises",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Instructions",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DurationMinutes",
                table: "Exercises",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Difficulty",
                table: "Exercises",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Exercises",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<string>(
                name: "ExerciseType",
                table: "Exercises",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

        }
    }
}
