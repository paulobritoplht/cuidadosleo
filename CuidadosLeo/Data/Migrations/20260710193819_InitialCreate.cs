using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CuidadosLeo.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Configuracoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FcBombinha = table.Column<int>(type: "int", nullable: false),
                    FcOxigenio = table.Column<int>(type: "int", nullable: false),
                    Spo2Alvo = table.Column<int>(type: "int", nullable: false),
                    HoraDeitar = table.Column<TimeSpan>(type: "time", nullable: false),
                    EdredomIntervaloDias = table.Column<int>(type: "int", nullable: false),
                    Notificacoes = table.Column<bool>(type: "bit", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configuracoes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cuidadoras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cuidadoras", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Higienes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EdredomUltimaLavagem = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RegistradoPor = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Higienes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MochilaItens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemCodigo = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Obrigatorio = table.Column<bool>(type: "bit", nullable: false),
                    Checked = table.Column<bool>(type: "bit", nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AtualizadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MochilaItens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Texto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CriadoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plantoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    CuidadoraNome = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plantoes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Registros",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistradoPor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TaskId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Spo2 = table.Column<int>(type: "int", nullable: true),
                    Fc = table.Column<int>(type: "int", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Esforco = table.Column<byte>(type: "tinyint", nullable: true),
                    Temp = table.Column<decimal>(type: "decimal(4,1)", nullable: true),
                    Refeicao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Aceitacao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OQue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Evento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoraDormiu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoraAcordou = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Monitor = table.Column<bool>(type: "bit", nullable: true),
                    Subtipo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Origem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Peso = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Altura = table.Column<decimal>(type: "decimal(5,1)", nullable: true),
                    Obs = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registros", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfigRefeicoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConfiguracaoId = table.Column<int>(type: "int", nullable: false),
                    RefeicaoCodigo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hora = table.Column<TimeSpan>(type: "time", nullable: false),
                    Obrigatoria = table.Column<bool>(type: "bit", nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigRefeicoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfigRefeicoes_Configuracoes_ConfiguracaoId",
                        column: x => x.ConfiguracaoId,
                        principalTable: "Configuracoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConfigTempHorarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConfiguracaoId = table.Column<int>(type: "int", nullable: false),
                    Horario = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigTempHorarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfigTempHorarios_Configuracoes_ConfiguracaoId",
                        column: x => x.ConfiguracaoId,
                        principalTable: "Configuracoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConfigVitaisHorarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConfiguracaoId = table.Column<int>(type: "int", nullable: false),
                    Horario = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigVitaisHorarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConfigVitaisHorarios_Configuracoes_ConfiguracaoId",
                        column: x => x.ConfiguracaoId,
                        principalTable: "Configuracoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Configuracoes",
                columns: new[] { "Id", "AtualizadoEm", "EdredomIntervaloDias", "FcBombinha", "FcOxigenio", "HoraDeitar", "Notificacoes", "Spo2Alvo" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15, 130, 140, new TimeSpan(0, 19, 0, 0, 0), true, 92 });

            migrationBuilder.InsertData(
                table: "Higienes",
                columns: new[] { "Id", "EdredomUltimaLavagem", "RegistradoPor" },
                values: new object[] { 1, null, null });

            migrationBuilder.InsertData(
                table: "MochilaItens",
                columns: new[] { "Id", "AtualizadoEm", "AtualizadoPor", "Checked", "ItemCodigo", "Nome", "Obrigatorio", "Ordem" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "bico", "Bico", true, 1 },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "mam1", "Mamadeira com água (1)", true, 2 },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "mam2", "Mamadeira com água (2)", false, 3 },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "fruta", "🍌 Banana, 🍎 maçã ou um lanche", true, 4 },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "casaco", "Casaco bom", true, 5 },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "bombinhas", "Bombinhas + espaçador", true, 6 },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "capacarrinho", "Capa anti-ácaro do carrinho", true, 7 },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "oximetro", "Oxímetro portátil", true, 8 },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "cartao", "Cartão de emergência (diagnóstico + contatos + hospital)", true, 9 },
                    { 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "medicacoes", "Medicações de uso contínuo", false, 10 },
                    { 11, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "troca", "Troca de roupa", false, 11 },
                    { 12, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "lencos", "Lenços umedecidos", false, 12 }
                });

            migrationBuilder.InsertData(
                table: "ConfigRefeicoes",
                columns: new[] { "Id", "ConfiguracaoId", "Hora", "Nome", "Obrigatoria", "Ordem", "RefeicaoCodigo" },
                values: new object[,]
                {
                    { 1, 1, new TimeSpan(0, 7, 30, 0, 0), "Café da manhã", true, 1, "cafe" },
                    { 2, 1, new TimeSpan(0, 10, 30, 0, 0), "Refeição das 10:30", true, 2, "r1030" },
                    { 3, 1, new TimeSpan(0, 16, 0, 0, 0), "Refeição pós-soneca", true, 3, "possoneca" },
                    { 4, 1, new TimeSpan(0, 18, 0, 0, 0), "Refeição das 18:00", true, 4, "r1800" },
                    { 5, 1, new TimeSpan(0, 18, 40, 0, 0), "Mamadeira (suco ou leite reduzida)", true, 5, "mamadeira" }
                });

            migrationBuilder.InsertData(
                table: "ConfigTempHorarios",
                columns: new[] { "Id", "ConfiguracaoId", "Horario" },
                values: new object[,]
                {
                    { 1, 1, new TimeSpan(0, 8, 0, 0, 0) },
                    { 2, 1, new TimeSpan(0, 15, 0, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "ConfigVitaisHorarios",
                columns: new[] { "Id", "ConfiguracaoId", "Horario" },
                values: new object[,]
                {
                    { 1, 1, new TimeSpan(0, 7, 0, 0, 0) },
                    { 2, 1, new TimeSpan(0, 10, 0, 0, 0) },
                    { 3, 1, new TimeSpan(0, 13, 0, 0, 0) },
                    { 4, 1, new TimeSpan(0, 16, 0, 0, 0) },
                    { 5, 1, new TimeSpan(0, 19, 0, 0, 0) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConfigRefeicoes_ConfiguracaoId",
                table: "ConfigRefeicoes",
                column: "ConfiguracaoId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigTempHorarios_ConfiguracaoId",
                table: "ConfigTempHorarios",
                column: "ConfiguracaoId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigVitaisHorarios_ConfiguracaoId",
                table: "ConfigVitaisHorarios",
                column: "ConfiguracaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cuidadoras_Nome",
                table: "Cuidadoras",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MochilaItens_ItemCodigo",
                table: "MochilaItens",
                column: "ItemCodigo",
                unique: true,
                filter: "[ItemCodigo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Plantoes_Data",
                table: "Plantoes",
                column: "Data",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Registros_Timestamp",
                table: "Registros",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_Registros_Tipo_Timestamp",
                table: "Registros",
                columns: new[] { "Tipo", "Timestamp" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfigRefeicoes");

            migrationBuilder.DropTable(
                name: "ConfigTempHorarios");

            migrationBuilder.DropTable(
                name: "ConfigVitaisHorarios");

            migrationBuilder.DropTable(
                name: "Cuidadoras");

            migrationBuilder.DropTable(
                name: "Higienes");

            migrationBuilder.DropTable(
                name: "MochilaItens");

            migrationBuilder.DropTable(
                name: "Notas");

            migrationBuilder.DropTable(
                name: "Plantoes");

            migrationBuilder.DropTable(
                name: "Registros");

            migrationBuilder.DropTable(
                name: "Configuracoes");
        }
    }
}
