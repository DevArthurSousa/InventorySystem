using InventorySystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
#nullable disable
namespace InventorySystem.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261209010000_CriacaoInicialPostgres")]
partial class CriacaoInicialPostgres
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.12")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);
        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("InventorySystem.Domain.Entities.Setor", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid").HasColumnName("id");
            b.Property<string>("Nome").IsRequired().HasMaxLength(150).HasColumnType("character varying(150)").HasColumnName("nome");
            b.Property<int>("NumeroSala").HasColumnType("integer").HasColumnName("numero_sala");
            b.Property<string>("Sigla").IsRequired().HasMaxLength(20).HasColumnType("character varying(20)").HasColumnName("sigla");
            b.HasKey("Id");
            b.ToTable("setores", (string)null);
        });
        modelBuilder.Entity("InventorySystem.Domain.Entities.Equipamento", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid").HasColumnName("id");
            b.Property<string>("Nome").IsRequired().HasMaxLength(150).HasColumnType("character varying(150)").HasColumnName("nome");
            b.Property<string>("NumeroPatrimonio").IsRequired().HasMaxLength(50).HasColumnType("character varying(50)").HasColumnName("numero_patrimonio");
            b.Property<Guid>("SetorId").HasColumnType("uuid").HasColumnName("setor_id");
            b.Property<decimal>("Valor").HasPrecision(18, 2).HasColumnType("numeric(18,2)").HasColumnName("valor");
            b.HasKey("Id");
            b.HasIndex("SetorId");
            b.ToTable("equipamentos", (string)null);
        });
        modelBuilder.Entity("InventorySystem.Domain.Entities.Equipamento", b =>
        {
            b.HasOne("InventorySystem.Domain.Entities.Setor", "Setor").WithMany("Equipamentos")
                .HasForeignKey("SetorId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Setor");
        });
        modelBuilder.Entity("InventorySystem.Domain.Entities.Setor", b => b.Navigation("Equipamentos"));
    }
}
