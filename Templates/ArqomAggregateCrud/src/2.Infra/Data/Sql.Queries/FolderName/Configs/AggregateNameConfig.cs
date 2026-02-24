using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ArqomTemplate.Infra.Data.Sql.Queries.FolderName.Entities;

namespace ArqomTemplate.Infra.Data.Sql.Queries.FolderName.Configs;

public sealed class AggregateNameConfig : IEntityTypeConfiguration<AggregateName>
{
    public void Configure(EntityTypeBuilder<AggregateName> builder)
    {
        builder.Property(c => c.BusinessId).IsRequired();
        builder.HasIndex(c => c.BusinessId).IsUnique();
    }
}