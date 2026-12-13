using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiTec.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hoteles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Direccion = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    CorreoContacto = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    TipoContrato = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hoteles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegistrosNotificaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrdenTrabajoId = table.Column<int>(type: "INTEGER", nullable: false),
                    HotelId = table.Column<int>(type: "INTEGER", nullable: false),
                    HotelNombre = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    CorreoDestino = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Mensaje = table.Column<string>(type: "TEXT", maxLength: 600, nullable: false),
                    FechaEnvio = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosNotificaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Repuestos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    StockDisponible = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repuestos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tecnicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NombreCompleto = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Especialidad = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Telefono = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tecnicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumeroSerie = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Marca = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    UbicacionEnHotel = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    FechaInstalacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UltimoMantenimiento = table.Column<DateTime>(type: "TEXT", nullable: true),
                    HotelId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoEquipo = table.Column<string>(type: "TEXT", maxLength: 21, nullable: false),
                    CapacidadBtu = table.Column<int>(type: "INTEGER", nullable: true),
                    TipoRefrigerante = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    EnTaller = table.Column<bool>(type: "INTEGER", nullable: true),
                    FechaIngresoTaller = table.Column<DateTime>(type: "TEXT", nullable: true),
                    MotivoTraslado = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    NumeroPisos = table.Column<int>(type: "INTEGER", nullable: true),
                    CapacidadKg = table.Column<int>(type: "INTEGER", nullable: true),
                    PresionMaximaBar = table.Column<double>(type: "REAL", nullable: true),
                    HorasOperacionAcumuladas = table.Column<int>(type: "INTEGER", nullable: true),
                    TemperaturaMinimaPermitidaC = table.Column<double>(type: "REAL", nullable: true),
                    TemperaturaMaximaPermitidaC = table.Column<double>(type: "REAL", nullable: true),
                    UltimaTemperaturaRegistradaC = table.Column<double>(type: "REAL", nullable: true),
                    FechaUltimaMedicion = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PotenciaKva = table.Column<int>(type: "INTEGER", nullable: true),
                    HorasUsoMotor = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipos_Hoteles_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hoteles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CertificacionesTecnicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TecnicoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CodigoCertificacion = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificacionesTecnicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificacionesTecnicos_Tecnicos_TecnicoId",
                        column: x => x.TecnicoId,
                        principalTable: "Tecnicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesTrabajo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    EquipoId = table.Column<int>(type: "INTEGER", nullable: false),
                    TecnicoAsignadoId = table.Column<int>(type: "INTEGER", nullable: true),
                    DescripcionFalla = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Estado = table.Column<int>(type: "INTEGER", nullable: false),
                    Prioridad = table.Column<int>(type: "INTEGER", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaLimite = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "TEXT", nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "TEXT", nullable: true),
                    FechaCierre = table.Column<DateTime>(type: "TEXT", nullable: true),
                    HorasTrabajadas = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    TemperaturaRegistradaEnVisitaC = table.Column<double>(type: "REAL", nullable: true),
                    ObservacionesCierre = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesTrabajo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesTrabajo_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesTrabajo_Tecnicos_TecnicoAsignadoId",
                        column: x => x.TecnicoAsignadoId,
                        principalTable: "Tecnicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenRepuestos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrdenTrabajoId = table.Column<int>(type: "INTEGER", nullable: false),
                    RepuestoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Cantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    CostoUnitarioAplicado = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenRepuestos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenRepuestos_OrdenesTrabajo_OrdenTrabajoId",
                        column: x => x.OrdenTrabajoId,
                        principalTable: "OrdenesTrabajo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenRepuestos_Repuestos_RepuestoId",
                        column: x => x.RepuestoId,
                        principalTable: "Repuestos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CertificacionesTecnicos_TecnicoId_CodigoCertificacion",
                table: "CertificacionesTecnicos",
                columns: new[] { "TecnicoId", "CodigoCertificacion" });

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_HotelId",
                table: "Equipos",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_NumeroSerie",
                table: "Equipos",
                column: "NumeroSerie",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_Codigo",
                table: "OrdenesTrabajo",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_EquipoId",
                table: "OrdenesTrabajo",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_Estado_FechaLimite",
                table: "OrdenesTrabajo",
                columns: new[] { "Estado", "FechaLimite" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_TecnicoAsignadoId_Estado",
                table: "OrdenesTrabajo",
                columns: new[] { "TecnicoAsignadoId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenRepuestos_OrdenTrabajoId_RepuestoId",
                table: "OrdenRepuestos",
                columns: new[] { "OrdenTrabajoId", "RepuestoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenRepuestos_RepuestoId",
                table: "OrdenRepuestos",
                column: "RepuestoId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosNotificaciones_FechaEnvio",
                table: "RegistrosNotificaciones",
                column: "FechaEnvio");

            migrationBuilder.CreateIndex(
                name: "IX_Repuestos_Codigo",
                table: "Repuestos",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CertificacionesTecnicos");

            migrationBuilder.DropTable(
                name: "OrdenRepuestos");

            migrationBuilder.DropTable(
                name: "RegistrosNotificaciones");

            migrationBuilder.DropTable(
                name: "OrdenesTrabajo");

            migrationBuilder.DropTable(
                name: "Repuestos");

            migrationBuilder.DropTable(
                name: "Equipos");

            migrationBuilder.DropTable(
                name: "Tecnicos");

            migrationBuilder.DropTable(
                name: "Hoteles");
        }
    }
}
