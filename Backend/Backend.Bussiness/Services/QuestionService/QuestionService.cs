using AutoMapper;
using Backend.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using shared;

namespace Backend.Bussiness;

public class QuestionService(IMapper mapper, IQuestionRepo questionRepo,ILogger<QuestionService> logger) : IQuestionService
{
    public async Task<Question?> GetQuestionByIdAsync(int id)
    {
        return await questionRepo.GetByIdAsync(id);
    }

    // public async Task<List<QuestionGetDto>> GetAllQuestionsAsync()
    // {
    //     var questions = await questionRepo.GetAllAsync();
    //     var res = mapper.Map<List<QuestionGetDto>>(questions);
    //     return res;
    // }

    public async Task<List<QuestionGetDto>> GetAllQuestionsWithUsersAsync()
    {
        var questions =await questionRepo.GetAll().Include(q=>q.User).ToListAsync();
        var res = mapper.Map<List<QuestionGetDto>>(questions);
        return res;
    }


    // public async Task<List<QuestionGetAnsDto>> GetAllQuestionsWithAnswersAsync()
    // {
    //     var questions = await questionRepo.GetAllQuestionsWithAnswersAsync();
    //     var res = mapper.Map<List<QuestionGetAnsDto>>(questions);
    //     return res;
    // }
    public async Task AddQuestionAsync(QuestionPostDto question)
    {
        var q = mapper.Map<Question>(question);
        await questionRepo.AddAsync(q);
        // await hubContext.Clients.All.SendAsync("0");
    }

    public async Task UpdateQuestionAsync(int id, QuestionUpdateDto question,string role,int userId)
    {
        // var q = mapper.Map<Question>(question);
        var q = await questionRepo.GetByIdAsync(id);
        if (q == null)
        {
            throw new KeyNotFoundException("question not found!!");
        }
        if (role != "Admin" && q.UserId != userId)
        {
            throw new ForbiddenException("user cannot access this resource",403);
        }
        q.Content = question.Content;
        await questionRepo.UpdateAsync(q);
    }

    public async Task DeleteQuestionAsync(int id,string role,int userId)
    {
        var ques= await questionRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Answer record not available!");
        if (role != "Admin" && ques.UserId != userId)
        {
            throw new ForbiddenException("user cannot access this resource",403);
        }
        await questionRepo.DeleteAsync(id);
    }
    public async Task ToggleConversation(int id)
    {
        var question = await questionRepo.GetByIdAsync(id);
        if (question == null)
        {
            throw new KeyNotFoundException("question is not found");
        }
        question.isOpen = !question.isOpen;
        await questionRepo.UpdateAsync(question);
        // await questionRepo.ToggleConversation(id);
    }
}
