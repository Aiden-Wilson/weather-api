using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Weather_API.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureEndpointTextStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Endpoint",
                table: "WeatherRequestStats",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Endpoint",
                table: "WeatherRequestStats",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

        }
    }
}
