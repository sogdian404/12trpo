using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _12trpo.Migrations
{
    /// <inheritdoc />
    public partial class AddedHaveProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HaveProfile",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HaveProfile",
                table: "Users");
        }
    }
}
