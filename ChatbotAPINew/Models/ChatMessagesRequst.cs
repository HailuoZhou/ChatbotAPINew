namespace ChatbotAPINew.Models
{
    public class ChatMessagesRequst
    {
        public List<Message> Messages { get; set; } = new List<Message>();
        public string BenefitType { get; set; } = string.Empty;
    }
}
