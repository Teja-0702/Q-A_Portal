namespace shared;   
public class AnswerWithQuestionDto
{
    public int Id { get; set; }
    // public string questionId { get; set; } = "";
    public QuestionUpdateDto Question { get; set; } = null;
    // public int userId{ get; set; }
    public string Content { get; set; } = string.Empty;
}