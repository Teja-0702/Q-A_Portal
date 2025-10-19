using Backend.Data;
using shared;

public interface IQuestionService
{
    Task<Question?> GetQuestionByIdAsync(int id);
    // Task<List<QuestionGetDto>> GetAllQuestionsAsync();
    Task AddQuestionAsync(QuestionPostDto question);
    Task<List<QuestionGetDto>> GetAllQuestionsWithUsersAsync();
    // Task<List<QuestionGetAnsDto>> GetAllQuestionsWithAnswersAsync();
    Task UpdateQuestionAsync(int id, QuestionUpdateDto question,string role,int userId);
    Task DeleteQuestionAsync(int id,string role,int userId);
    Task ToggleConversation(int id);
}