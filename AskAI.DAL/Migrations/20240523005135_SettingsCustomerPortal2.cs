using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SettingsCustomerPortal2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StripeCustomerPortalUrl",
                table: "Settings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StripeCustomerPortalUrl",
                table: "Settings");
        }
    }
}
