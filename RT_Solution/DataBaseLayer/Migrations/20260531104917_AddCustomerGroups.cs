using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataBaseLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerGroupId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CustomerGroups",
                columns: table => new
                {
                    CustomerGroupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getutcdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getutcdate())"),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    ShopId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerGroups", x => x.CustomerGroupId);
                    table.ForeignKey(
                        name: "FK_CustomerGroups_Companies",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "CompanyId");
                    table.ForeignKey(
                        name: "FK_CustomerGroups_Shops",
                        column: x => x.ShopId,
                        principalTable: "Shops",
                        principalColumn: "ShopId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CustomerGroupId",
                table: "Customers",
                column: "CustomerGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerGroups_CompanyId",
                table: "CustomerGroups",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerGroups_ShopId",
                table: "CustomerGroups",
                column: "ShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_CustomerGroups",
                table: "Customers",
                column: "CustomerGroupId",
                principalTable: "CustomerGroups",
                principalColumn: "CustomerGroupId");

            // Seed CustomerGroups
            migrationBuilder.Sql("INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt) VALUES ('Walk-in', 'Walk-in customer group', 1, GETUTCDATE(), GETUTCDATE())");
            migrationBuilder.Sql("INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt) VALUES ('Foodpanda', 'Foodpanda online delivery customer group', 1, GETUTCDATE(), GETUTCDATE())");
            migrationBuilder.Sql("INSERT INTO CustomerGroups (GroupName, Description, IsActive, CreatedAt, UpdatedAt) VALUES ('Online Delivery', 'General online delivery customer group', 1, GETUTCDATE(), GETUTCDATE())");

            // Link existing customers to the "Walk-in" group by default
            migrationBuilder.Sql("UPDATE Customers SET CustomerGroupId = (SELECT TOP 1 CustomerGroupId FROM CustomerGroups WHERE GroupName = 'Walk-in') WHERE CustomerGroupId IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_CustomerGroups",
                table: "Customers");

            migrationBuilder.DropTable(
                name: "CustomerGroups");

            migrationBuilder.DropIndex(
                name: "IX_Customers_CustomerGroupId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CustomerGroupId",
                table: "Customers");
        }
    }
}
