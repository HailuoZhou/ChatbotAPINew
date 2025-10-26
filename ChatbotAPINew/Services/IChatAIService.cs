using ChatbotAPINew.Models;

namespace ChatbotAPINew.Services
{
    public interface IChatAIService
    {
        Task<Message> GetChatCompletion(ChatMessagesRequst request);
    }
}
