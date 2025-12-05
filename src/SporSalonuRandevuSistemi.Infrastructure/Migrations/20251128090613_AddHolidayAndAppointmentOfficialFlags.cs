using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SporSalonuRandevuSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHolidayAndAppointmentOfficialFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOfficial",
                table: "Holidays",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsOfficialHolidayAppointment",
                table: "Appointments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // Add indexes for better query performance
            migrationBuilder.CreateIndex(
                name: "IX_Holidays_Date_IsOfficial",
                table: "Holidays",
                columns: new[] { "Date", "IsOfficial" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_IsOfficialHolidayAppointment",
                table: "Appointments",
                column: "IsOfficialHolidayAppointment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOfficial",
                table: "Holidays");

            migrationBuilder.DropColumn(
                name: "IsOfficialHolidayAppointment",
                table: "Appointments");

            // Drop indexes
            migrationBuilder.DropIndex(
                name: "IX_Holidays_Date_IsOfficial",
                table: "Holidays");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_IsOfficialHolidayAppointment",
                table: "Appointments");
        }
    }
}
