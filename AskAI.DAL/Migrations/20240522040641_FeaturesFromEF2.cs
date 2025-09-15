using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FeaturesFromEF2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StripeProductPrices");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "StripeProducts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "StripeProducts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Features",
                table: "StripeProducts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentLink",
                table: "StripeProducts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlanId",
                table: "StripeProducts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrialPeriodDays",
                table: "StripeProducts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OrganisationsRequireSubscription",
                table: "Settings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SubscribeText",
                table: "Settings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ActiveSubscription",
                table: "Organisations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "StripeCustomerId",
                table: "Organisations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DeviceLoginRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AuthenticationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceLoginRequests", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeviceLoginRequests");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "StripeProducts");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "StripeProducts");

            migrationBuilder.DropColumn(
                name: "Features",
                table: "StripeProducts");

            migrationBuilder.DropColumn(
                name: "PaymentLink",
                table: "StripeProducts");

            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "StripeProducts");

            migrationBuilder.DropColumn(
                name: "TrialPeriodDays",
                table: "StripeProducts");

            migrationBuilder.DropColumn(
                name: "OrganisationsRequireSubscription",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "SubscribeText",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "ActiveSubscription",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "StripeCustomerId",
                table: "Organisations");

            migrationBuilder.CreateTable(
                name: "StripeProductPrices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Default = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Features = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Interval = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlanId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StripeProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StripeProductPrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StripeProductPrices_StripeProducts_StripeProductId",
                        column: x => x.StripeProductId,
                        principalTable: "StripeProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StripeProductPrices_StripeProductId",
                table: "StripeProductPrices",
                column: "StripeProductId");
        }
    }
}
