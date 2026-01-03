using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessPlannerMVC.Migrations
{
    /// <inheritdoc />
    public partial class MealTypeAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MealType",
                table: "DietMeals",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MealType",
                table: "DietMeals");
        }
    }
}
