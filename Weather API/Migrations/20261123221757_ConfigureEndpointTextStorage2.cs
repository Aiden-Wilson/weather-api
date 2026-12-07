using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Weather_API.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureEndpointTextStorage2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                 UPDATE "WeatherRequestStats"
                 SET "Endpoint" = CASE "Endpoint"
                    WHEN '0' THEN 'day'
                    WHEN '1' THEN 'week'
                    ELSE "Endpoint"
                 END;
                 """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            ALTER TABLE "WeatherRequestStats"
            ALTER COLUMN "Endpoint" TYPE integer
            USING CASE "Endpoint"
                WHEN 'day' THEN 0
                WHEN 'week' THEN 1
            END;
            """);
        }
    }
}
