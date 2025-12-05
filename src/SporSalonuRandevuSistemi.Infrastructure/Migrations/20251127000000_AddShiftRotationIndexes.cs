using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SporSalonuRandevuSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddShiftRotationIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add index for tenant-based monthly shift queries
            // This index optimizes queries that filter by TenantId and Date range (month)
            migrationBuilder.CreateIndex(
                name: "IX_ShiftAssignments_TenantId_Date",
                table: "ShiftAssignments",
                columns: new[] { "TenantId", "Date" });

            // Explicitly name the existing Holiday index for consistency
            migrationBuilder.DropIndex(
                name: "IX_Holidays_TenantId_Date",
                table: "Holidays");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_TenantId_Date",
                table: "Holidays",
                columns: new[] { "TenantId", "Date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShiftAssignments_TenantId_Date",
                table: "ShiftAssignments");

            migrationBuilder.DropIndex(
                name: "IX_Holidays_TenantId_Date",
                table: "Holidays");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_TenantId_Date",
                table: "Holidays",
                columns: new[] { "TenantId", "Date" });
        }
    }
}
