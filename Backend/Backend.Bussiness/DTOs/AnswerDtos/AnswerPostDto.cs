namespace shared;
public class AnswerPostDto
{

    public string Content { get; set; } = string.Empty;
    public int QuestionId { get; set; }
    public int UserId { get; set; }
}