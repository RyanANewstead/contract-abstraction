using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Contracts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractID = table.Column<int>(type: "int", nullable: false),
                    ContractNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContractDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierID = table.Column<int>(type: "int", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CommencementDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPerpetual = table.Column<bool>(type: "bit", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierContactName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerContactName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Term = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Risk = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScopeOfWork = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationOfWork = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WarrantyTerms = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AwardedByContactName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AwardDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstimatedCompletionDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContractSumExTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AgreementNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contracts_Organisations_OrganisationId",
                        column: x => x.OrganisationId,
                        principalTable: "Organisations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContractMilestone",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MilestoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MilestoneTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PlannedDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractMilestone", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractMilestone_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ContractRenewal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Option = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReferenceNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Criteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ForecastDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionLengthYears = table.Column<int>(type: "int", nullable: false),
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractRenewal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractRenewal_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ScheduleOfRate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleOfRate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduleOfRate_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContractMilestone_ContractId",
                table: "ContractMilestone",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRenewal_ContractId",
                table: "ContractRenewal",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_OrganisationId",
                table: "Contracts",
                column: "OrganisationId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleOfRate_ContractId",
                table: "ScheduleOfRate",
                column: "ContractId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContractMilestone");

            migrationBuilder.DropTable(
                name: "ContractRenewal");

            migrationBuilder.DropTable(
                name: "ScheduleOfRate");

            migrationBuilder.DropTable(
                name: "Contracts");
        }
    }
}
