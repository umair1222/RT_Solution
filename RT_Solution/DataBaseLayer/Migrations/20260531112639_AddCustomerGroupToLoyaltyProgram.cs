using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataBaseLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerGroupToLoyaltyProgram : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerGroupId",
                table: "LoyaltyProgram",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyProgram_CustomerGroupId",
                table: "LoyaltyProgram",
                column: "CustomerGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyProgram_CustomerGroups_CustomerGroupId",
                table: "LoyaltyProgram",
                column: "CustomerGroupId",
                principalTable: "CustomerGroups",
                principalColumn: "CustomerGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyProgram_CustomerGroups_CustomerGroupId",
                table: "LoyaltyProgram");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyProgram_CustomerGroupId",
                table: "LoyaltyProgram");

            migrationBuilder.DropColumn(
                name: "CustomerGroupId",
                table: "LoyaltyProgram");
        }
    }
}
