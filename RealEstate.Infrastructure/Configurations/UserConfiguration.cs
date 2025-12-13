using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.EntityConfigurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.UserName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);

            // Hashlenmiş şifre saklanacak, uzunluk yeterli olmalı
            builder.Property(x => x.PasswordHash)
                .IsRequired()
                .HasMaxLength(500); // Hash uzun olur


            builder.Property(u => u.CreatedDate)
                .IsRequired();

            // Unique index örneği (kullanıcı adı benzersiz olsun)
            builder.HasIndex(u => u.UserName).IsUnique();
            builder.HasIndex(u => u.Email).IsUnique();

            // Soft delete ve audit kolonlar zaten BaseEntity'de varsa otomatik kullanılır
        }
    }
}
