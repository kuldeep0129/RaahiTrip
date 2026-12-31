using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class inventorythree : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InventoryBlocks",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomTypeId = table.Column<long>(type: "bigint", nullable: false),
                    InventoryUnitId = table.Column<long>(type: "bigint", nullable: true),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    BlockReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryBlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryBlocks_InventoryUnits_InventoryUnitId",
                        column: x => x.InventoryUnitId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryBlocks_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalSchema: "Inventory",
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryDaily",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomTypeId = table.Column<long>(type: "bigint", nullable: false),
                    InventoryDate = table.Column<DateTime>(type: "date", nullable: false),
                    TotalUnits = table.Column<int>(type: "int", nullable: false),
                    BlockedUnits = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    HeldUnits = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    BookedUnits = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryDaily", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryDaily_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalSchema: "Inventory",
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryHolds",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<long>(type: "bigint", nullable: true),
                    RoomTypeId = table.Column<long>(type: "bigint", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "date", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "date", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    HoldStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryHolds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryHolds_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalSchema: "Inventory",
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBlocks_InventoryUnitId",
                schema: "Inventory",
                table: "InventoryBlocks",
                column: "InventoryUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBlocks_RoomTypeId_StartDate_EndDate",
                schema: "Inventory",
                table: "InventoryBlocks",
                columns: new[] { "RoomTypeId", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryDaily_RoomTypeId_InventoryDate",
                schema: "Inventory",
                table: "InventoryDaily",
                columns: new[] { "RoomTypeId", "InventoryDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryHolds_ExpiresAt",
                schema: "Inventory",
                table: "InventoryHolds",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryHolds_RoomTypeId_CheckInDate_CheckOutDate_HoldStatus",
                schema: "Inventory",
                table: "InventoryHolds",
                columns: new[] { "RoomTypeId", "CheckInDate", "CheckOutDate", "HoldStatus" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryBlocks",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "InventoryDaily",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "InventoryHolds",
                schema: "Inventory");
        }
    }
}
