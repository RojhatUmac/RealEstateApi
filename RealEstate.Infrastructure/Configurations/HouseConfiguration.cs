using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.EntityConfigurations
{
    public class HouseConfiguration : IEntityTypeConfiguration<House>
    {
        public void Configure(EntityTypeBuilder<House> builder)
        {
            builder.ToTable("Houses");

            builder.HasKey(h => h.Id);

            builder.Property(h => h.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(h => h.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(h => h.City)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(h => h.District)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(h => h.Neighborhood)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(h => h.FullAddress)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(h => h.RoomCount)
                .IsRequired();

            builder.Property(h => h.SquareMeter)
                .IsRequired();

            builder.Property(h => h.BuildingAge)
                .IsRequired();

            builder.Property(h => h.CreatedUserId)
                .IsRequired();

            builder.Property(h => h.IsDeleted)
                .HasDefaultValue(false);

            // Index örneği: şehir + ilçe ile arama hızlı olsun
            builder.HasIndex(h => new { h.City, h.District });
        }
    }
}
