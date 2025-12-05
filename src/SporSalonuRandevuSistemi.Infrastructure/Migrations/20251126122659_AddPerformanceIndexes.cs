using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SporSalonuRandevuSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CustomerPackages_CustomerId_IsActive",
                table: "CustomerPackages");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPackages_CustomerId_IsActive_EndDate",
                table: "CustomerPackages",
                columns: new[] { "CustomerId", "IsActive", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_CustomerId",
                table: "Appointments",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DateTime",
                table: "Appointments",
                column: "DateTime");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DateTime_Status",
                table: "Appointments",
                columns: new[] { "DateTime", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_CustomerPackages_CustomerId_IsActive_EndDate",
                table: "CustomerPackages");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_CustomerId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_DateTime",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_DateTime_Status",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPackages_CustomerId_IsActive",
                table: "CustomerPackages",
                columns: new[] { "CustomerId", "IsActive" });
        }
    }
}
