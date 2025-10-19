using System.ComponentModel.DataAnnotations;

namespace Backend.Data;

public class Question:BaseEntity
{
    [MinLength(10)]
    public string Content { get; set; } = string.Empty;
    public bool isOpen { get; set; } = true;
    public int? UserId { get; set; }
    public User? User { get; set; } = null!;

    public List<Answer> Answers { get; set; } = new List<Answer>();
}
