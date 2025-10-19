using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Data;

public class QuestionConfiguration:IEntityTypeConfiguration<Question>
{
     public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.HasKey(q => q.Id);
              builder.Property(q => q.isOpen)
                    .HasDefaultValue(true);
              builder.Property(q => q.Content)
                     .IsRequired()
               .HasMaxLength(50); // Adjust as needed

              // Many-to-One with User
              builder.HasOne(q => q.User)
                     .WithMany() // If you later add User.Questions, update this
                     .HasForeignKey(q => q.UserId)
               .OnDelete(DeleteBehavior.SetNull);

        // One-to-Many with Answer
        builder.HasMany(q => q.Answers)
               .WithOne(a => a.Question)
               .HasForeignKey(a => a.QuestionId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
