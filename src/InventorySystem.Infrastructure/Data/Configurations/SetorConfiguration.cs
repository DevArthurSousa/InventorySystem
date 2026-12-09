using InventorySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace InventorySystem.Infrastructure.Data.Configurations;

public class SetorConfiguration : IEntityTypeConfiguration<Setor>
{
    public void Configure(EntityTypeBuilder<Setor> builder)
    {
        builder.ToTable("setores");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.Nome).HasColumnName("nome").IsRequired().HasMaxLength(150);
        builder.Property(s => s.Sigla).HasColumnName("sigla").IsRequired().HasMaxLength(20);
        builder.Property(s => s.NumeroSala).HasColumnName("numero_sala");
    }
}
