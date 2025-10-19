using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using shared;

namespace Backend.Presentation;

[Authorize]
public class QuestionController(IQuestionService questionService) : BaseApiController
{
    //     [HttpGet("questions-only")]
    //     public async Task<IActionResult> GetAllQuestions()
    //     {
    //         var res = await questionService.GetAllQuestionsAsync();
    //         return Ok(res);
    //     }
    [AllowAnonymous]
    [HttpGet("questions-with-users")]
    public async Task<IActionResult> GetQuestionsWithUsers()
    {
        var res = await questionService.GetAllQuestionsWithUsersAsync();
        return Ok(res);
    }
    
    // [HttpGet("questions-with-answers")]
    // public async Task<IActionResult> GetQuestionsWithAnswers()
    // {
    //     var res = await questionService.GetAllQuestionsWithAnswersAsync();
    //     return Ok(res);
    // }
    [Authorize(Policy = "ContributorOnly")]
    [HttpPost()]
    public async Task<IActionResult> AddQuestion(QuestionPostDto question)
    {
        await questionService.AddQuestionAsync(question);
        return CreatedAtAction(null, new {data=question }, null);
    }
    // [Authorize(Roles ="Admin")]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateQuestion( int id, QuestionUpdateDto question)
    {
        //  var role = HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
        // var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        await questionService.UpdateQuestionAsync(id, question,CurrentUserRole.ToString(),CurrentUserId);
        return NoContent();
    }
    [Authorize(Roles ="Admin")]
    [HttpPatch("{questionId}/toggle-conversation")]
    public async Task<IActionResult> ToggleConversation(int id)
    {
        await questionService.ToggleConversation(id);
        return NoContent();
    }
    // [Authorize(Roles ="Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuestion(int id)
    {
        //  var role = HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
        // var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        await questionService.DeleteQuestionAsync(id,CurrentUserRole.ToString(),CurrentUserId);
        return NoContent();
    }
}
