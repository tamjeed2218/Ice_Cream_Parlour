using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IceCreamParlour.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFeedbackSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Feedbacks",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Feedbacks");
        }
    }
}
