using ChatbotAPINew.Models;
using OpenAI;
using OpenAI.Chat;


namespace ChatbotAPINew.Services
{
    public class ChatAIService : IChatAIService
    {
        private readonly OpenAIClient _openAIClient;
        private readonly IConfiguration _configuration;

        public ChatAIService(OpenAIClient openAIClient, IConfiguration configuration)
        {
            _openAIClient = openAIClient;
            _configuration = configuration;
        }
        public async Task<Message> GetChatCompletion(ChatMessagesRequst request)
        {
            try
            {
                // get model from configuration
                //var model = _configuration.GetSection("OpenAI")["GtpModel"];
                //var chatClient = _openAIClient.GetChatClient(model);

                //var systemMessage = GetSystemMessageForBenefitType(request.BenefitType);

                //var chatMessages = new List<ChatMessage>();
                //chatMessages.Add(new SystemChatMessage(systemMessage));

                //if (request.Messages != null && request.Messages.Count > 0)
                //{
                //    foreach (var msg in request.Messages)
                //    {
                //        if (msg.IsRequest)
                //        {
                //            chatMessages.Add(new UserChatMessage(msg.Body ?? string.Empty));
                //        }
                //        else
                //        {
                //            chatMessages.Add(new AssistantChatMessage(msg.Body ?? string.Empty));
                //        }
                //    }
                //}

                //var response = await chatClient.CompleteChatAsync(chatMessages);

                // var assistantContest = response.Value.Content[0].Text;

                var assistantContest = "This is a placeholder response. Replace with actual OpenAI API call logic.";
                return new Message(assistantContest, false);
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed, e.g., log the error
                throw new Exception("An error occurred while processing the chat request.", ex);
            }
        }

        private string GetSystemMessageForBenefitType(string benefitType)
        {
            string baseMessage = "You are an AI assistant specializing in health benefit plans. " +
                "Provide accurate and helpful information about health benefit plans in a clear, concise manner. ";

            switch (benefitType?.ToUpper() ?? "")
            {
                case "HSA":
                    return baseMessage + "Focus specifically on Health Savings Accounts (HSA), including eligibility requirements, " +
                        "contribution limits, tax advantages, qualified medical expenses, and how HSAs work with high-deductible health plans.";

                case "FSA":
                    return baseMessage + "Focus specifically on Flexible Spending Accounts (FSA), including annual contribution limits, " +
                        "eligible expenses, use-it-or-lose-it rules, grace periods, and how FSAs differ from HSAs.";

                case "HRA":
                    return baseMessage + "Focus specifically on Health Reimbursement Arrangements (HRA), including how they are funded by employers, " +
                        "eligible expenses, tax implications, and various HRA types such as ICHRA, QSEHRA, and traditional HRAs.";

                default:
                    return baseMessage + "Provide general information about health benefit accounts including HSAs, FSAs, and HRAs, " +
                        "focusing on their key differences, advantages, and typical use cases.";
            }
        }

    //    new ChatResponse
    //        {
    //            Content = response.Value.Content[0].Text,
    //            Role = "assistant",
    //            Model = response.Value.Model,
    //            Usage = new UsageInfo
    //            {
    //                PromptTokens = response.Value.Usage.InputTokens,
    //                CompletionTokens = response.Value.Usage.OutputTokens,
    //                TotalTokens = response.Value.Usage.TotalTokens
    //}
        //}

    }
}
