using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Compartilhaai.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_COMPARTILHAAI_EQUIPAMENTOS",
                columns: table => new
                {
                    EquipamentoId = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nome = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Categoria = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    NumeroSerie = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    EstadoConservacao = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "DATE", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_COMPARTILHAAI_EQUIPAMENTOS", x => x.EquipamentoId);
                });

            migrationBuilder.CreateTable(
                name: "TB_COMPARTILHAAI_NOTIFICACOES",
                columns: table => new
                {
                    NotificacaoId = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    DestinatarioEmail = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Titulo = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Mensagem = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    Lida = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DataEnvio = table.Column<DateTime>(type: "DATE", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_COMPARTILHAAI_NOTIFICACOES", x => x.NotificacaoId);
                });

            migrationBuilder.CreateTable(
                name: "TB_COMPARTILHAAI_PONTOS_COLETA",
                columns: table => new
                {
                    PontoColetaId = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nome = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Endereco = table.Column<string>(type: "NVARCHAR2(250)", maxLength: 250, nullable: false),
                    Cidade = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    Estado = table.Column<string>(type: "NVARCHAR2(2)", maxLength: 2, nullable: false),
                    Cep = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    HorarioFuncionamento = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    Ativo = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_COMPARTILHAAI_PONTOS_COLETA", x => x.PontoColetaId);
                });

            migrationBuilder.CreateTable(
                name: "TB_COMPARTILHAAI_INSPECOES",
                columns: table => new
                {
                    InspecaoId = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ResponsavelTecnico = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Resultado = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    LaudoTecnico = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    DataInspecao = table.Column<DateTime>(type: "DATE", nullable: false),
                    EquipamentoId = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_COMPARTILHAAI_INSPECOES", x => x.InspecaoId);
                    table.ForeignKey(
                        name: "FK_TB_COMPARTILHAAI_INSPECOES_TB_COMPARTILHAAI_EQUIPAMENTOS_EquipamentoId",
                        column: x => x.EquipamentoId,
                        principalTable: "TB_COMPARTILHAAI_EQUIPAMENTOS",
                        principalColumn: "EquipamentoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TB_COMPARTILHAAI_DESCARTES",
                columns: table => new
                {
                    DescarteId = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    DataDescarte = table.Column<DateTime>(type: "DATE", nullable: false),
                    Status = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    Observacao = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    PesoEstimadoKg = table.Column<decimal>(type: "NUMBER(10,2)", nullable: false),
                    EquipamentoId = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    PontoColetaId = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_COMPARTILHAAI_DESCARTES", x => x.DescarteId);
                    table.ForeignKey(
                        name: "FK_TB_COMPARTILHAAI_DESCARTES_TB_COMPARTILHAAI_EQUIPAMENTOS_EquipamentoId",
                        column: x => x.EquipamentoId,
                        principalTable: "TB_COMPARTILHAAI_EQUIPAMENTOS",
                        principalColumn: "EquipamentoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TB_COMPARTILHAAI_DESCARTES_TB_COMPARTILHAAI_PONTOS_COLETA_PontoColetaId",
                        column: x => x.PontoColetaId,
                        principalTable: "TB_COMPARTILHAAI_PONTOS_COLETA",
                        principalColumn: "PontoColetaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TB_COMPARTILHAAI_DESCARTES_EquipamentoId",
                table: "TB_COMPARTILHAAI_DESCARTES",
                column: "EquipamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_TB_COMPARTILHAAI_DESCARTES_PontoColetaId",
                table: "TB_COMPARTILHAAI_DESCARTES",
                column: "PontoColetaId");

            migrationBuilder.CreateIndex(
                name: "IX_TB_COMPARTILHAAI_EQUIPAMENTOS_NumeroSerie",
                table: "TB_COMPARTILHAAI_EQUIPAMENTOS",
                column: "NumeroSerie",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TB_COMPARTILHAAI_INSPECOES_EquipamentoId",
                table: "TB_COMPARTILHAAI_INSPECOES",
                column: "EquipamentoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_COMPARTILHAAI_DESCARTES");

            migrationBuilder.DropTable(
                name: "TB_COMPARTILHAAI_INSPECOES");

            migrationBuilder.DropTable(
                name: "TB_COMPARTILHAAI_NOTIFICACOES");

            migrationBuilder.DropTable(
                name: "TB_COMPARTILHAAI_PONTOS_COLETA");

            migrationBuilder.DropTable(
                name: "TB_COMPARTILHAAI_EQUIPAMENTOS");
        }
    }
}
