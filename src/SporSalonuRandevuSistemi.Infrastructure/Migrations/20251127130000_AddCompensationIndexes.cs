using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SporSalonuRandevuSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompensationIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add index on CompensationCredits(TenantId) for tenant-based queries
            migrationBuilder.CreateIndex(
                name: "IX_CompensationCredits_TenantId",
                table: "CompensationCredits",
                column: "TenantId");

            // Add index on Appointments(Status, DateTime) for cancellation reports
            // Note: This is different from the existing IX_Appointments_DateTime_Status
            // Column order matters for query optimization
            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Status_DateTime",
                table: "Appointments",
                columns: new[] { "Status", "DateTime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompensationCredits_TenantId",
                table: "CompensationCredits");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_Status_DateTime",
                table: "Appointments");
        }
    }
}
