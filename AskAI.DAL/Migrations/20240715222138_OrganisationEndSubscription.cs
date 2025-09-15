using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class OrganisationEndSubscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add the SubscriptionEndDate column as nullable initially
            migrationBuilder.AddColumn<DateTime>(
                name: "SubscriptionEndDate",
                table: "Organisations",
                type: "datetime2",
                nullable: true);

            // Update the newly added column for existing records to be 1 month from the current UTC date
            migrationBuilder.Sql("UPDATE Organisations SET SubscriptionEndDate = DATEADD(month, 1, GETUTCDATE())");

            // Alter the column to be non-nullable after updating existing records
            migrationBuilder.AlterColumn<DateTime>(
                name: "SubscriptionEndDate",
                table: "Organisations",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "DATEADD(month, 1, GETUTCDATE())");
       
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop the SubscriptionEndDate column in the Down method
            migrationBuilder.DropColumn(
                name: "SubscriptionEndDate",
                table: "Organisations");
        }
    }
}
