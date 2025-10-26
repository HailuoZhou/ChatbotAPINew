using ChatbotAPINew.Models;
using ChatbotAPINew.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatbotAPINew.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChatBenefitController : ControllerBase
    {
        private readonly ILogger<ChatBenefitController> _logger;
        private readonly IChatAIService _chatService;

        public ChatBenefitController(IChatAIService chatService, ILogger<ChatBenefitController> logger)
        {
            _chatService = chatService;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Message), 200)]
        [Produces("application/json")]
        public async Task<IActionResult> GetAiMessage([FromBody]ChatMessagesRequst request)
        {
            try
            {
                var response = await _chatService.GetChatCompletion(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest($"Error: {ex.Message}");
            }
        }
    }
}
