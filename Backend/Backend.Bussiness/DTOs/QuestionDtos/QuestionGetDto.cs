namespace shared;

public class QuestionGetDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool isOpen { get; set; } = true;
    public UserDto User { get; set; } = new();
}
