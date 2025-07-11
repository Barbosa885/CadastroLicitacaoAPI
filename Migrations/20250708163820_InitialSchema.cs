using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BidsRegistrationAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ItensGenericos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Nome = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DescricaoTecnicaDetalhada = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UnidadeMedida = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PrecoReferenciaPadrao = table.Column<decimal>(type: "decimal(65,30)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensGenericos", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Licitacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    DataHoraCadastro = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DataHoraAberturaProcesso = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CodigoComprador = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DataHoraInicioPropostas = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DataHoraFimPropostas = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Observacoes = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Resumo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NumeroLicitacao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Licitacoes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ItensLicitacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LicitacaoId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ItemGenericoRefId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ItemGenericoId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Quantidade = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    PrecoUnitarioEstimado = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    DescricaoComplementar = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensLicitacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItensLicitacoes_ItensGenericos_ItemGenericoId",
                        column: x => x.ItemGenericoId,
                        principalTable: "ItensGenericos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItensLicitacoes_Licitacoes_LicitacaoId",
                        column: x => x.LicitacaoId,
                        principalTable: "Licitacoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ItensLicitacoes_ItemGenericoId",
                table: "ItensLicitacoes",
                column: "ItemGenericoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItensLicitacoes_LicitacaoId",
                table: "ItensLicitacoes",
                column: "LicitacaoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItensLicitacoes");

            migrationBuilder.DropTable(
                name: "ItensGenericos");

            migrationBuilder.DropTable(
                name: "Licitacoes");
        }
    }
}
