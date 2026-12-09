using InventorySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace InventorySystem.Infrastructure.Data.Configurations;

public class EquipamentoConfiguration : IEntityTypeConfiguration<Equipamento>
{
    public void Configure(EntityTypeBuilder<Equipamento> builder)
    {
        builder.ToTable("equipamentos");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.Nome).HasColumnName("nome").IsRequired().HasMaxLength(150);
        builder.Property(e => e.NumeroPatrimonio).HasColumnName("numero_patrimonio").IsRequired().HasMaxLength(50);
        builder.Property(e => e.Valor).HasColumnName("valor").HasPrecision(18, 2);
        builder.Property(e => e.SetorId).HasColumnName("setor_id");
        builder.HasOne(e => e.Setor).WithMany(s => s.Equipamentos)
            .HasForeignKey(e => e.SetorId).OnDelete(DeleteBehavior.Restrict);
    }
}
