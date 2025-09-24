using EmployeeManagement.Services.ChatBot;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/gemini")]
    [ApiController]
    public class GeminiChatController : ControllerBase
    {
        private readonly GeminiService _geminiService;

        public GeminiChatController(GeminiService geminiService)
        {
            _geminiService = geminiService;
        }

        [Authorize]
        [HttpPost("chat-gemini")]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("User message cannot be empty.");

            try
            {
                var responseText = await _geminiService.GetGeminiResponse(request.Message);

                if (string.IsNullOrWhiteSpace(responseText))
                    return StatusCode(500, "Empty response from Gemini API.");

                return Ok(responseText);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; }
    }
}
