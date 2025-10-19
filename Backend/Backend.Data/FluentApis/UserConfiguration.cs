using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using shared;

namespace Backend.Data;

public class UserConfiguration:IEntityTypeConfiguration<User>
{
     public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(u => u.Email)
               .IsRequired()
               .HasMaxLength(256);

        builder.Property(u => u.Password)
               .IsRequired();

        builder.Property(u => u.Role)
               .IsRequired()
               .HasDefaultValue(UserRole.User);

       //  builder.HasIndex(u => u.Email).IsUnique();
    }
}
