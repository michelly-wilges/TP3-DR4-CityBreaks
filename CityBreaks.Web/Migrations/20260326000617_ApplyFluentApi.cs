using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CityBreaks.Web.Migrations
{
    /// <inheritdoc />
    public partial class ApplyFluentApi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PricePerNight",
                table: "Properties",
                newName: "price_per_night");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Properties",
                newName: "property_name");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "Properties",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "CountryName",
                table: "Countries",
                newName: "country_name");

            migrationBuilder.RenameColumn(
                name: "CountryCode",
                table: "Countries",
                newName: "country_code");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Cities",
                newName: "city_name");

            migrationBuilder.AlterColumn<decimal>(
                name: "price_per_night",
                table: "Properties",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "property_name",
                table: "Properties",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "price_per_night",
                table: "Properties",
                newName: "PricePerNight");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "Properties",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "country_name",
                table: "Countries",
                newName: "CountryName");

            migrationBuilder.RenameColumn(
                name: "country_code",
                table: "Countries",
                newName: "CountryCode");

            migrationBuilder.RenameColumn(
                name: "city_name",
                table: "Cities",
                newName: "Name");

            migrationBuilder.AlterColumn<decimal>(
                name: "PricePerNight",
                table: "Properties",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");
        }
    }
}
