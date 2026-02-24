using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class RegionConfig: IEntityTypeConfiguration<Region>
    {
      
        public void Configure(EntityTypeBuilder<Region> builder)
        {
            builder.ToTable("Regions", "Banco_Finandina");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnName("Regi_id");

            builder.Property(x => x.Name)
                .HasColumnName("Regi_name")
                .HasMaxLength(400)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("Regi_description")
                .IsRequired();

            builder.Property(x => x.State)
                .HasColumnName("Regi_state")
                .IsRequired();

            builder.Property(x => x.Created)
                .HasColumnName("Regi_cratedate");

            builder.Property(x => x.CreatedBy)
                .HasColumnName("Regi_createby");

            builder.Property(x => x.LastModified)
                .HasColumnName("Regi_updatedate");

            builder.Property(x => x.ExternalId)
                .HasColumnName("Regi_externalId");

        }
    }
}
