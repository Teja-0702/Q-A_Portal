using shared;

namespace Backend.Bussiness;

public interface IAnswerService
{
    Task AddAnswerAsync(AnswerPostDto answer);
    Task UpdateAnswerAsync(int id, AnswerDto answer, string? role, string? userId);
    Task DeleteAnswerAsync(int id, string? role, string? userId);
    Task<List<AnswerGetDto>> GetAnswersByQuestionId(int id);
    Task<List<AnswerWithQuestionDto>> GetAnswersByUserId(int userId);
}