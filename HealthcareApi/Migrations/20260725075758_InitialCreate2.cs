using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthcareApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Billing_Appointments_AppointmentId",
                table: "Billing");

            migrationBuilder.DropForeignKey(
                name: "FK_Billing_Patients_PatientId",
                table: "Billing");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Billing",
                table: "Billing");

            migrationBuilder.RenameTable(
                name: "Billing",
                newName: "Billings");

            migrationBuilder.RenameIndex(
                name: "IX_Billing_PatientId",
                table: "Billings",
                newName: "IX_Billings_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_Billing_AppointmentId",
                table: "Billings",
                newName: "IX_Billings_AppointmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Billings",
                table: "Billings",
                column: "BillId");

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_Appointments_AppointmentId",
                table: "Billings",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_Patients_PatientId",
                table: "Billings",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Billings_Appointments_AppointmentId",
                table: "Billings");

            migrationBuilder.DropForeignKey(
                name: "FK_Billings_Patients_PatientId",
                table: "Billings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Billings",
                table: "Billings");

            migrationBuilder.RenameTable(
                name: "Billings",
                newName: "Billing");

            migrationBuilder.RenameIndex(
                name: "IX_Billings_PatientId",
                table: "Billing",
                newName: "IX_Billing_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_Billings_AppointmentId",
                table: "Billing",
                newName: "IX_Billing_AppointmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Billing",
                table: "Billing",
                column: "BillId");

            migrationBuilder.AddForeignKey(
                name: "FK_Billing_Appointments_AppointmentId",
                table: "Billing",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Billing_Patients_PatientId",
                table: "Billing",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id");
        }
    }
}
