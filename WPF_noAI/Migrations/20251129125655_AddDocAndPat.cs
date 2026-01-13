using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WPF_noAI.Migrations
{
    /// <inheritdoc />
    public partial class AddDocAndPat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DoctorId",
                table: "Apointments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PatientId",
                table: "Apointments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Apointments_DoctorId",
                table: "Apointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Apointments_PatientId",
                table: "Apointments",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Apointments_Doctors_DoctorId",
                table: "Apointments",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Apointments_Patients_PatientId",
                table: "Apointments",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Apointments_Doctors_DoctorId",
                table: "Apointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Apointments_Patients_PatientId",
                table: "Apointments");

            migrationBuilder.DropIndex(
                name: "IX_Apointments_DoctorId",
                table: "Apointments");

            migrationBuilder.DropIndex(
                name: "IX_Apointments_PatientId",
                table: "Apointments");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "Apointments");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "Apointments");
        }
    }
}
