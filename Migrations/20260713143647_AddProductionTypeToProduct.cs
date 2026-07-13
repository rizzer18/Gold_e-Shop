using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gold_e_Shop.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionTypeToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductionType",
                table: "products",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Autorská");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductionType",
                table: "products");
        }
    }
}
