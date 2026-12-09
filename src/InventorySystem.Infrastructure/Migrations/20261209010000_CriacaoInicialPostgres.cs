using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace InventorySystem.Infrastructure.Migrations;

public partial class CriacaoInicialPostgres : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "setores",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                sigla = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                numero_sala = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table => { table.PrimaryKey("PK_setores", x => x.id); });
        migrationBuilder.CreateTable(
            name: "equipamentos",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                numero_patrimonio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                setor_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_equipamentos", x => x.id);
                table.ForeignKey(name: "FK_equipamentos_setores_setor_id", column: x => x.setor_id,
                    principalTable: "setores", principalColumn: "id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex(name: "IX_equipamentos_setor_id", table: "equipamentos", column: "setor_id");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "equipamentos");
        migrationBuilder.DropTable(name: "setores");
    }
}
