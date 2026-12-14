using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WorkOrders.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222123221_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CarParts",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PartNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Brand = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                UnitPriceNet = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                StockQuantity = table.Column<int>(type: "integer", nullable: false),
                MinimumStockThreshold = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CarParts", x => x.Id);
                table.CheckConstraint("CK_CarParts_MinimumStockThreshold_NonNegative", "\"MinimumStockThreshold\" >= 0");
                table.CheckConstraint("CK_CarParts_StockQuantity_NonNegative", "\"StockQuantity\" >= 0");
                table.CheckConstraint("CK_CarParts_UnitPriceNet_NonNegative", "\"UnitPriceNet\" >= 0");
            });

        migrationBuilder.CreateTable(
            name: "WorkOrders",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Title = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                VehicleId = table.Column<int>(type: "integer", nullable: false),
                CustomerId = table.Column<int>(type: "integer", nullable: false),
                MechanicId = table.Column<int>(type: "integer", nullable: true),
                OdometerKm = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkOrders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "WorkOrderLines",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                WorkOrderId = table.Column<int>(type: "integer", nullable: false),
                Title = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                VatRate = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false),
                LineType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Type = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                CarPartId = table.Column<int>(type: "integer", nullable: true),
                Quantity = table.Column<int>(type: "integer", nullable: true),
                UnitPriceNet = table.Column<decimal>(type: "numeric", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkOrderLines", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkOrderLines_WorkOrders_WorkOrderId",
                    column: x => x.WorkOrderId,
                    principalTable: "WorkOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_WorkOrderLines_WorkOrderId",
            table: "WorkOrderLines",
            column: "WorkOrderId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CarParts");

        migrationBuilder.DropTable(
            name: "WorkOrderLines");

        migrationBuilder.DropTable(
            name: "WorkOrders");
    }
}
