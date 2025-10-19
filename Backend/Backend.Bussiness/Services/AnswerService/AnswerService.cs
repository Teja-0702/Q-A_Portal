using System.Net;
using AutoMapper;
using Backend.Data;
using Microsoft.EntityFrameworkCore;
using shared;

namespace Backend.Bussiness
{
    public class AnswerService(IMapper mapper, IAnswerRepo answerRepo) : IAnswerService
    {
        public async Task AddAnswerAsync(AnswerPostDto answer)
        {
            var a = mapper.Map<Answer>(answer);
            await answerRepo.AddAsync(a);
        }

        public async Task<List<AnswerGetDto>> GetAnswersByQuestionId(int id)
        {
            var answers =await answerRepo.GetAll().Where(a=>a.QuestionId==id).ToListAsync();
            return mapper.Map<List<AnswerGetDto>>(answers);
        }
        public async Task<List<AnswerWithQuestionDto>> GetAnswersByUserId(int userId)
        {
            var ans = await answerRepo.GetAll().Where(a=>a.UserId==userId).Include(a=>a.Question).ToListAsync();
            var res = mapper.Map<List<AnswerWithQuestionDto>>(ans);
            return res;
        }

        public async Task UpdateAnswerAsync(int id, AnswerDto answer, string? role, string? userId)
        {
            // var ans = mapper.Map<Answer>(answer);
            var ans=await answerRepo.GetByIdAsync(id);
            if (ans == null)
            {
                throw new KeyNotFoundException("answer does not exist!!");
            }
            if (role != "Admin" && ans.UserId.ToString() != userId)
            {
                throw new ForbiddenException("user cannot access this resource",403);
            }
            ans.Content = answer.Content;
            await answerRepo.UpdateAsync(ans);
        }

        public async Task DeleteAnswerAsync(int id, string? role, string? userId)
        {
            var ans = await answerRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Answer record not available!");
            if (role != "Admin" && ans.UserId.ToString() != userId)
            {
                throw new ForbiddenException("user cannot access this resource",403);
            }
            await answerRepo.DeleteAsync(id);
        }
    }
}