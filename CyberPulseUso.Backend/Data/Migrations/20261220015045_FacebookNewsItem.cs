using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberPulseUso.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class FacebookNewsItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FacebookNewsItems",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacebookUrl = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false),
                    Title = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacebookNewsItems", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FacebookNewsItems",
                schema: "Lnpa");
        }
    }
}
