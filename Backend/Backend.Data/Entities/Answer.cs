using System.ComponentModel.DataAnnotations;

namespace Backend.Data;

public class Answer:BaseEntity
{
    [MinLength(10)]
    public string Content { get; set; } = string.Empty;

    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;

    public int? UserId { get; set; }
    public User? User { get; set; } = null!;
}
