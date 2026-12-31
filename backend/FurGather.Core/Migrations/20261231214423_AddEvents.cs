using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FurGather.Core.Migrations;

/// <inheritdoc />
public partial class _20261231214423_AddEvents : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Events",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                HostId = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: false),
                StartTimeUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                EndTimeUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                Country = table.Column<string>(type: "TEXT", nullable: true),
                City = table.Column<string>(type: "TEXT", nullable: true),
                State = table.Column<string>(type: "TEXT", nullable: true),
                Zip = table.Column<string>(type: "TEXT", nullable: true),
                Address = table.Column<string>(type: "TEXT", nullable: true),
                VenueName = table.Column<string>(type: "TEXT", nullable: true),
                Latitude = table.Column<double>(type: "REAL", nullable: true),
                Longitude = table.Column<double>(type: "REAL", nullable: true),
                Capacity = table.Column<int>(type: "INTEGER", nullable: true),
                MinimumAge = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Events", x => x.Id);
                table.ForeignKey(
                    name: "FK_Events_AspNetUsers_HostId",
                    column: x => x.HostId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EventPhotos",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                EventId = table.Column<int>(type: "INTEGER", nullable: false),
                UploadedById = table.Column<string>(type: "TEXT", nullable: false),
                StorageKey = table.Column<string>(type: "TEXT", nullable: false),
                AltText = table.Column<string>(type: "TEXT", nullable: true),
                Width = table.Column<int>(type: "INTEGER", nullable: false),
                Height = table.Column<int>(type: "INTEGER", nullable: false),
                SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventPhotos", x => x.Id);
                table.ForeignKey(
                    name: "FK_EventPhotos_AspNetUsers_UploadedById",
                    column: x => x.UploadedById,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_EventPhotos_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EventRsvps",
            columns: table => new
            {
                EventId = table.Column<int>(type: "INTEGER", nullable: false),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                RsvpName = table.Column<string>(type: "TEXT", nullable: true),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventRsvps", x => new { x.EventId, x.UserId });
                table.ForeignKey(
                    name: "FK_EventRsvps_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EventRsvps_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_EventPhotos_EventId",
            table: "EventPhotos",
            column: "EventId");

        migrationBuilder.CreateIndex(
            name: "IX_EventPhotos_UploadedById",
            table: "EventPhotos",
            column: "UploadedById");

        migrationBuilder.CreateIndex(
            name: "IX_EventRsvps_UserId",
            table: "EventRsvps",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Events_HostId",
            table: "Events",
            column: "HostId");

        migrationBuilder.CreateIndex(
            name: "IX_Events_StartTimeUtc",
            table: "Events",
            column: "StartTimeUtc");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EventPhotos");

        migrationBuilder.DropTable(
            name: "EventRsvps");

        migrationBuilder.DropTable(
            name: "Events");
    }
}
