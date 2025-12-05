using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SporSalonuRandevuSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompensationSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompensationExpirationType",
                table: "Tenants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Monthly");

            migrationBuilder.AddColumn<int>(
                name: "MaxCompensationHours",
                table: "Tenants",
                type: "int",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.CreateIndex(
                name: "IX_ShiftAssignments_TenantId_Date",
                table: "ShiftAssignments",
                columns: new[] { "TenantId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_CompensationCredits_TenantId",
                table: "CompensationCredits",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Status_DateTime",
                table: "Appointments",
                columns: new[] { "Status", "DateTime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShiftAssignments_TenantId_Date",
                table: "ShiftAssignments");

            migrationBuilder.DropIndex(
                name: "IX_CompensationCredits_TenantId",
                table: "CompensationCredits");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_Status_DateTime",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "CompensationExpirationType",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "MaxCompensationHours",
                table: "Tenants");
        }
    }
}
