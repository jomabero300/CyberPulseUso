using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberPulseUso.Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class LnpaChargeType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Lnpa",
                table: "NormativeArticles",
                type: "varchar(7000)",
                maxLength: 7000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(2700)",
                oldMaxLength: 2700);

            migrationBuilder.AddColumn<int>(
                name: "ChargeTypeId",
                schema: "Lnpa",
                table: "Charges",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DirectGroupId",
                schema: "Admi",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ChargeTypes",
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
                    table.PrimaryKey("PK_ChargeTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargeTypes_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectGroups",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    Description = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    StatuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectGroups_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectLRPs",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 170, nullable: false),
                    StatuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectLRPs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectLRPs_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectLRPOVs",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DLRPId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<double>(type: "float", nullable: false),
                    StatuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectLRPOVs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectLRPOVs_DirectLRPs_DLRPId",
                        column: x => x.DLRPId,
                        principalSchema: "Lnpa",
                        principalTable: "DirectLRPs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectLRPOVs_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectLRPVs",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DLRPId = table.Column<int>(type: "int", nullable: false),
                    DirectGroupId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Value = table.Column<double>(type: "float", nullable: false),
                    StatuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectLRPVs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectLRPVs_DirectGroups_DirectGroupId",
                        column: x => x.DirectGroupId,
                        principalSchema: "Lnpa",
                        principalTable: "DirectGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectLRPVs_DirectLRPs_DLRPId",
                        column: x => x.DLRPId,
                        principalSchema: "Lnpa",
                        principalTable: "DirectLRPs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectLRPVs_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectPayrollConcepts",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    StatuId = table.Column<int>(type: "int", nullable: false),
                    DLRPId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectPayrollConcepts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectPayrollConcepts_DirectLRPs_DLRPId",
                        column: x => x.DLRPId,
                        principalSchema: "Lnpa",
                        principalTable: "DirectLRPs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectPayrollConcepts_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectPayrollSettlements",
                schema: "Lnpa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ChargeId = table.Column<int>(type: "int", nullable: false),
                    DirectPayrollConceptId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<int>(type: "int", maxLength: 80, nullable: false),
                    UnitValue = table.Column<double>(type: "float", maxLength: 80, nullable: false),
                    AccruedValue = table.Column<double>(type: "float", maxLength: 80, nullable: false),
                    DeductedValue = table.Column<double>(type: "float", maxLength: 80, nullable: false),
                    StatuId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectPayrollSettlements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectPayrollSettlements_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "Admi",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectPayrollSettlements_Charges_ChargeId",
                        column: x => x.ChargeId,
                        principalSchema: "Lnpa",
                        principalTable: "Charges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectPayrollSettlements_DirectPayrollConcepts_DirectPayrollConceptId",
                        column: x => x.DirectPayrollConceptId,
                        principalSchema: "Lnpa",
                        principalTable: "DirectPayrollConcepts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DirectPayrollSettlements_Status_StatuId",
                        column: x => x.StatuId,
                        principalSchema: "Gene",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Charges_ChargeTypeId",
                schema: "Lnpa",
                table: "Charges",
                column: "ChargeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_DirectGroupId",
                schema: "Admi",
                table: "AspNetUsers",
                column: "DirectGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTypes_Name",
                schema: "Lnpa",
                table: "ChargeTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTypes_StatuId",
                schema: "Lnpa",
                table: "ChargeTypes",
                column: "StatuId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectGroups_Name",
                schema: "Lnpa",
                table: "DirectGroups",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DirectGroups_StatuId",
                schema: "Lnpa",
                table: "DirectGroups",
                column: "StatuId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectLRPOVs_DLRPId",
                schema: "Lnpa",
                table: "DirectLRPOVs",
                column: "DLRPId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectLRPOVs_StatuId",
                schema: "Lnpa",
                table: "DirectLRPOVs",
                column: "StatuId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectLRPs_Name",
                schema: "Lnpa",
                table: "DirectLRPs",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DirectLRPs_StatuId",
                schema: "Lnpa",
                table: "DirectLRPs",
                column: "StatuId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectLRPVs_DirectGroupId",
                schema: "Lnpa",
                table: "DirectLRPVs",
                column: "DirectGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectLRPVs_DLRPId",
                schema: "Lnpa",
                table: "DirectLRPVs",
                column: "DLRPId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectLRPVs_StatuId",
                schema: "Lnpa",
                table: "DirectLRPVs",
                column: "StatuId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectPayrollConcepts_DLRPId",
                schema: "Lnpa",
                table: "DirectPayrollConcepts",
                column: "DLRPId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectPayrollConcepts_StatuId",
                schema: "Lnpa",
                table: "DirectPayrollConcepts",
                column: "StatuId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectPayrollSettlements_ChargeId",
                schema: "Lnpa",
                table: "DirectPayrollSettlements",
                column: "ChargeId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectPayrollSettlements_DirectPayrollConceptId",
                schema: "Lnpa",
                table: "DirectPayrollSettlements",
                column: "DirectPayrollConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectPayrollSettlements_StatuId",
                schema: "Lnpa",
                table: "DirectPayrollSettlements",
                column: "StatuId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectPayrollSettlements_UserId",
                schema: "Lnpa",
                table: "DirectPayrollSettlements",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_DirectGroups_DirectGroupId",
                schema: "Admi",
                table: "AspNetUsers",
                column: "DirectGroupId",
                principalSchema: "Lnpa",
                principalTable: "DirectGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Charges_ChargeTypes_ChargeTypeId",
                schema: "Lnpa",
                table: "Charges",
                column: "ChargeTypeId",
                principalSchema: "Lnpa",
                principalTable: "ChargeTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_DirectGroups_DirectGroupId",
                schema: "Admi",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Charges_ChargeTypes_ChargeTypeId",
                schema: "Lnpa",
                table: "Charges");

            migrationBuilder.DropTable(
                name: "ChargeTypes",
                schema: "Lnpa");

            migrationBuilder.DropTable(
                name: "DirectLRPOVs",
                schema: "Lnpa");

            migrationBuilder.DropTable(
                name: "DirectLRPVs",
                schema: "Lnpa");

            migrationBuilder.DropTable(
                name: "DirectPayrollSettlements",
                schema: "Lnpa");

            migrationBuilder.DropTable(
                name: "DirectGroups",
                schema: "Lnpa");

            migrationBuilder.DropTable(
                name: "DirectPayrollConcepts",
                schema: "Lnpa");

            migrationBuilder.DropTable(
                name: "DirectLRPs",
                schema: "Lnpa");

            migrationBuilder.DropIndex(
                name: "IX_Charges_ChargeTypeId",
                schema: "Lnpa",
                table: "Charges");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_DirectGroupId",
                schema: "Admi",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ChargeTypeId",
                schema: "Lnpa",
                table: "Charges");

            migrationBuilder.DropColumn(
                name: "DirectGroupId",
                schema: "Admi",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Lnpa",
                table: "NormativeArticles",
                type: "varchar(2700)",
                maxLength: 2700,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(7000)",
                oldMaxLength: 7000);
        }
    }
}
