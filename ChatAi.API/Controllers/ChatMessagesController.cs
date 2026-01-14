using ChatAi.API.Contracts;
using ChatAi.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ChatAi.API.Controllers;
[Route("api/[controller]/[action]")]
[ApiController]
public class ChatMessagesController(IChatMessageService chatMessageService) : ControllerBase
{
    private readonly IChatMessageService _chatMessageService = chatMessageService;

    [HttpPost("")]
    public async Task<IActionResult> Ask([FromBody] ChatMessageRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Question is required");

        try
        {
            var result = await _chatMessageService.AskAsync(request);

            if (result == null)
                return BadRequest("No response received from the service");

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "An error occurred while processing your request", message = ex.Message });
        }
    }
}
