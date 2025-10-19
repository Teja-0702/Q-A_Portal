using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class QuestionRepo : GenericRepo<Question>, IQuestionRepo
{
    private readonly AppDbContext _context;

    public QuestionRepo(AppDbContext context) : base(context)
    {
        _context = context;
    }

    // public async Task<Question?> GetQuestionByIdAsync(int id)
    // {
    //     return await base.GetByIdAsync(id);
    // }

    // public  async Task<IEnumerable<Question>> GetAllAsync()
    // {
    //     return await base.GetAllAsync();
    // }
    // public async Task<List<Question>> GetAllQuestionsWithUsersAsync()
    // {
    //     return await _context.Questions
    //     .Include(q => q.User)
    //     .ToListAsync();
    // }

    // public async Task<IEnumerable<Question>> GetAllQuestionsWithAnswersAsync()
    // {
    //     return await _context.Questions
    //     .Include(q => q.Answers)
    //         .ThenInclude(a => a.User)
    //     .Include(q => q.User)
    //     .ToListAsync();
    // }

    // public async Task ToggleConversation(int id)
    // {
    //     var ques = await _context.Questions.FindAsync(id);
    //     ques.isOpen = !ques.isOpen;
    //     await _context.SaveChangesAsync();
    // }

    // public async Task<List<Question>> GetQuestionsWithUserIdAsync(int userId)
    // {
    //     return await _context.Questions.Where(q => q.UserId == userId).ToListAsync();
    // }

    // public async Task AddAsync(Question question)
    // {
    //     await base.AddAsync(question);
    // }

    // public async Task UpdateAsync(Question question)
    // {
    //     await base.UpdateAsync(question);
    // }

    // public async Task DeleteAsync(int id)
    // {
    //     await base.DeleteAsync(id);
    // }

}
