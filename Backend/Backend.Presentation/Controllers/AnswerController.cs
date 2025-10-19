using System.Security.Claims;
using Backend.Bussiness;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using shared;

namespace Backend.Presentation;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AnswerController:BaseApiController
{   
    private readonly IAnswerService answerService;
    public AnswerController(IAnswerService answerService)
    {
        this.answerService = answerService;
    }
    [HttpGet("questions/{questionId}")]
    public async Task<IActionResult> GetAnswersWithQuestionId(int questionId)
    {
       
        var ans=await answerService.GetAnswersByQuestionId(questionId);
        return Ok(ans);
    }

    [HttpGet("my-responses")]
    public async Task<IActionResult> GetAnswersWithUserId()
    {
        int.TryParse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value,out int userId);
        var res = await answerService.GetAnswersByUserId(userId);
        return Ok(res);
    }
    [Authorize(Policy = "ContributorOnly")]
    [HttpPost()]
    public async Task<IActionResult> AddAnswer(AnswerPostDto answer)
    {
        await answerService.AddAnswerAsync(answer);
        return CreatedAtAction(null, new {data=answer }, null);
    }
    // [Authorize(Roles ="Admin")]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateAnswer(int id, AnswerDto answer)
    {
         var role = HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        Console.WriteLine(role);
        await answerService.UpdateAnswerAsync(id, answer, role, userId);
        return NoContent();
    }
    [Authorize(Roles ="Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAnswer(int id)
    {
         var role = HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
        var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        await answerService.DeleteAnswerAsync(id,role,userId);
        return NoContent();
    }    
}
