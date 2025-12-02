using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartWord.Migrations
{
    /// <inheritdoc />
    public partial class Bateria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carro",
                columns: table => new
                {
                    CarroId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Modelo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Placa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersBateria = table.Column<double>(type: "float", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UsuarioId1 = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carro", x => x.CarroId);
                    table.ForeignKey(
                        name: "FK_Carro_AspNetUsers_UsuarioId1",
                        column: x => x.UsuarioId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HistoricoDeRecarga",
                columns: table => new
                {
                    HistoricoDeRecargaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DiaDaRecarga = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Lugar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Relatório = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CarroId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricoDeRecarga", x => x.HistoricoDeRecargaId);
                    table.ForeignKey(
                        name: "FK_HistoricoDeRecarga_Carro_CarroId",
                        column: x => x.CarroId,
                        principalTable: "Carro",
                        principalColumn: "CarroId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carro_UsuarioId1",
                table: "Carro",
                column: "UsuarioId1");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricoDeRecarga_CarroId",
                table: "HistoricoDeRecarga",
                column: "CarroId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistoricoDeRecarga");

            migrationBuilder.DropTable(
                name: "Carro");
        }
    }
}
