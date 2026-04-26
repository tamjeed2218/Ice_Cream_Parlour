using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IceCreamParlour.Migrations
{
    /// <inheritdoc />
    public partial class AddPrepTimeToRecipes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PrepTime",
                table: "Recipes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrepTime",
                table: "Recipes");
        }
    }
}
