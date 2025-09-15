using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class MenusInvoicingAndAI : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Menus (Id, [Name],Url,[Order],Icon,MenuId) SELECT NEWID(),'AI Assistant','/AI/Assistant',30,'fas fa-robot nav-icon',null");
            migrationBuilder.Sql("INSERT INTO Menus (Id, [Name],Url,[Order],Icon,MenuId) SELECT NEWID(),'Invoicing','/Administration/Invoicing',30,'fas fa-file-invoice-dollar',null");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
