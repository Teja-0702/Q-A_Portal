using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Backend.Data;

public class AnswerConfiguration:IEntityTypeConfiguration<Answer>
{
     public void Configure(EntityTypeBuilder<Answer> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Content)
               .IsRequired()
               .HasMaxLength(200); // Optional: limit length for performance

              // Many-to-One with User
              builder.HasOne(a => a.User)
                     .WithMany() // User can have many Answers
                     .HasForeignKey(a => a.UserId)
               .OnDelete(DeleteBehavior.SetNull);

        // Many-to-One with Question
        builder.HasOne(a => a.Question)
               .WithMany(q => q.Answers) // Question has collection of Answers
               .HasForeignKey(a => a.QuestionId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
