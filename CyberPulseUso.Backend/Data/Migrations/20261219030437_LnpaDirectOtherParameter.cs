using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberPulseUso.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class LnpaDirectOtherParameter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Lnpa",
                table: "NormativeArticles",
                type: "varchar(8000)",
                maxLength: 8000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(7000)",
                oldMaxLength: 7000);

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "Lnpa",
                table: "DirectLRPOVs",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.CreateTable(
                name: "DirectOVCs",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    StatuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectOVCs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectOVCs_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectOVs",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DirectOVCId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<double>(type: "float", nullable: false),
                    StatuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectOVs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectOVs_DirectOVCs_DirectOVCId",
                        column: x => x.DirectOVCId,
                        principalSchema: "Lnpa",
                        principalTable: "DirectOVCs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectOVs_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DirectOVCs_Name",
                schema: "Lnpa",
                table: "DirectOVCs",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DirectOVCs_StatuId",
                schema: "Lnpa",
                table: "DirectOVCs",
                column: "StatuId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectOVs_DirectOVCId",
                schema: "Lnpa",
                table: "DirectOVs",
                column: "DirectOVCId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectOVs_StatuId",
                schema: "Lnpa",
                table: "DirectOVs",
                column: "StatuId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DirectOVs",
                schema: "Lnpa");

            migrationBuilder.DropTable(
                name: "DirectOVCs",
                schema: "Lnpa");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Lnpa",
                table: "NormativeArticles",
                type: "varchar(7000)",
                maxLength: 7000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(8000)",
                oldMaxLength: 8000);

            migrationBuilder.AlterColumn<double>(
                name: "Value",
                schema: "Lnpa",
                table: "DirectLRPOVs",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");
        }
    }
}
