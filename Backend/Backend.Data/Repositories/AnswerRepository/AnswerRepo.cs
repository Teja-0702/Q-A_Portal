using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AnswerRepo : GenericRepo<Answer>, IAnswerRepo
{
    private readonly AppDbContext _context;
    public AnswerRepo(AppDbContext context) : base(context)
    {
        _context = context;
    }
    // public async Task<Answer[]> GetAnswersByQuestionIdAsync(int id)
    // {
    //     // Console.WriteLine(userId);
    //     return await _context.Answers.Where(a => a.QuestionId == id).Include(a => a.User).ToArrayAsync();
    // }
    // public async Task<Answer[]> GetAnswersByUserId(int id)
    // {
    //     return await _context.Answers.Where(a => a.UserId == id).Include(q=>q.Question).ToArrayAsync();
    // }
    // public async Task AddAsync(Answer answer)
    // {
    //     await base.AddAsync(answer);
    // }

    // public async Task UpdateAsync(Answer answer)
    // {
    //     await base.UpdateAsync(answer);
    // }

    // public async Task DeleteAsync(int id)
    // {
    //     await base.DeleteAsync(id);
    // }
}