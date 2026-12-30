using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class room : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoomTypes",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    AccommodationTypeId = table.Column<long>(type: "bigint", nullable: false),
                    RoomTypeName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    RoomTypeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InventoryMode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MaxAdults = table.Column<short>(type: "smallint", nullable: false),
                    MaxChildren = table.Column<short>(type: "smallint", nullable: false),
                    TotalCapacity = table.Column<short>(type: "smallint", nullable: false),
                    BedConfiguration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SizeSqFt = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    BaseOccupancy = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomTypes_AccommodationTypes_AccommodationTypeId",
                        column: x => x.AccommodationTypeId,
                        principalSchema: "Inventory",
                        principalTable: "AccommodationTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoomTypes_AccommodationTypeId",
                schema: "Inventory",
                table: "RoomTypes",
                column: "AccommodationTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoomTypes",
                schema: "Inventory");
        }
    }
}
