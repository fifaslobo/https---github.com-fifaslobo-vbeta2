using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechTechRepair.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIntervencoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Intervencoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ReparacaoId = table.Column<int>(type: "INTEGER", nullable: false),
                    DataIntervencao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DescricaoTrabalho = table.Column<string>(type: "TEXT", nullable: false),
                    PecasUtilizadas = table.Column<string>(type: "TEXT", nullable: true),
                    TempoTrabalho = table.Column<decimal>(type: "TEXT", nullable: false),
                    CustoPecas = table.Column<decimal>(type: "TEXT", nullable: false),
                    CustoMaoObra = table.Column<decimal>(type: "TEXT", nullable: false),
                    Observacoes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Intervencoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Intervencoes_Reparacoes_ReparacaoId",
                        column: x => x.ReparacaoId,
                        principalTable: "Reparacoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Intervencoes_ReparacaoId",
                table: "Intervencoes",
                column: "ReparacaoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Intervencoes");
        }
    }
}
