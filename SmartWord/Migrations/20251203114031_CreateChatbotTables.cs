using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartWord.Migrations
{
    /// <inheritdoc />
    public partial class CreateChatbotTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carro_AspNetUsers_UsuarioId1",
                table: "Carro");

            migrationBuilder.DropForeignKey(
                name: "FK_HistoricoDeRecarga_Carro_CarroId",
                table: "HistoricoDeRecarga");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HistoricoDeRecarga",
                table: "HistoricoDeRecarga");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Carro",
                table: "Carro");

            migrationBuilder.RenameTable(
                name: "HistoricoDeRecarga",
                newName: "Historicos");

            migrationBuilder.RenameTable(
                name: "Carro",
                newName: "Carros");

            migrationBuilder.RenameIndex(
                name: "IX_HistoricoDeRecarga_CarroId",
                table: "Historicos",
                newName: "IX_Historicos_CarroId");

            migrationBuilder.RenameIndex(
                name: "IX_Carro_UsuarioId1",
                table: "Carros",
                newName: "IX_Carros_UsuarioId1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Historicos",
                table: "Historicos",
                column: "HistoricoDeRecargaId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Carros",
                table: "Carros",
                column: "CarroId");

            migrationBuilder.CreateTable(
                name: "ChatbotPerguntas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pergunta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatbotPerguntas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChatbotRespostas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Resposta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatbotRespostas", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Carros_AspNetUsers_UsuarioId1",
                table: "Carros",
                column: "UsuarioId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Historicos_Carros_CarroId",
                table: "Historicos",
                column: "CarroId",
                principalTable: "Carros",
                principalColumn: "CarroId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carros_AspNetUsers_UsuarioId1",
                table: "Carros");

            migrationBuilder.DropForeignKey(
                name: "FK_Historicos_Carros_CarroId",
                table: "Historicos");

            migrationBuilder.DropTable(
                name: "ChatbotPerguntas");

            migrationBuilder.DropTable(
                name: "ChatbotRespostas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Historicos",
                table: "Historicos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Carros",
                table: "Carros");

            migrationBuilder.RenameTable(
                name: "Historicos",
                newName: "HistoricoDeRecarga");

            migrationBuilder.RenameTable(
                name: "Carros",
                newName: "Carro");

            migrationBuilder.RenameIndex(
                name: "IX_Historicos_CarroId",
                table: "HistoricoDeRecarga",
                newName: "IX_HistoricoDeRecarga_CarroId");

            migrationBuilder.RenameIndex(
                name: "IX_Carros_UsuarioId1",
                table: "Carro",
                newName: "IX_Carro_UsuarioId1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HistoricoDeRecarga",
                table: "HistoricoDeRecarga",
                column: "HistoricoDeRecargaId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Carro",
                table: "Carro",
                column: "CarroId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carro_AspNetUsers_UsuarioId1",
                table: "Carro",
                column: "UsuarioId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_HistoricoDeRecarga_Carro_CarroId",
                table: "HistoricoDeRecarga",
                column: "CarroId",
                principalTable: "Carro",
                principalColumn: "CarroId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
