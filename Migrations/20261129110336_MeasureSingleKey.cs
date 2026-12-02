using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipePlanner.Migrations
{
    /// <inheritdoc />
    public partial class MeasureSingleKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Measure",
                table: "Measure");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Measure",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Measure",
                table: "Measure",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Measure_RecipeId",
                table: "Measure",
                column: "RecipeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Measure",
                table: "Measure");

            migrationBuilder.DropIndex(
                name: "IX_Measure_RecipeId",
                table: "Measure");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Measure",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Measure",
                table: "Measure",
                columns: new[] { "RecipeId", "Id" });
        }
    }
}
