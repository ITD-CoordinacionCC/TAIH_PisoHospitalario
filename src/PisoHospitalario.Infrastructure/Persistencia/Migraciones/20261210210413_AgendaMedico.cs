using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PisoHospitalario.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AgendaMedico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "EventosAgenda",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<int>(
                name: "DuracionMinutos",
                table: "EventosAgenda",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "EventosAgenda",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRealizado",
                table: "EventosAgenda",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoCambio",
                table: "EventosAgenda",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                table: "EventosAgenda",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HorariosMedico",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MedicoUuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosMedico", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventosAgenda_ResponsableUuid_FechaProgramada",
                table: "EventosAgenda",
                columns: new[] { "ResponsableUuid", "FechaProgramada" });

            migrationBuilder.CreateIndex(
                name: "IX_HorariosMedico_MedicoUuid_Fecha",
                table: "HorariosMedico",
                columns: new[] { "MedicoUuid", "Fecha" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HorariosMedico");

            migrationBuilder.DropIndex(
                name: "IX_EventosAgenda_ResponsableUuid_FechaProgramada",
                table: "EventosAgenda");

            migrationBuilder.DropColumn(
                name: "DuracionMinutos",
                table: "EventosAgenda");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "EventosAgenda");

            migrationBuilder.DropColumn(
                name: "FechaRealizado",
                table: "EventosAgenda");

            migrationBuilder.DropColumn(
                name: "MotivoCambio",
                table: "EventosAgenda");

            migrationBuilder.DropColumn(
                name: "Observaciones",
                table: "EventosAgenda");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "EventosAgenda",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);
        }
    }
}
