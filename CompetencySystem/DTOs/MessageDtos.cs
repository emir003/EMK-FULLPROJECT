namespace CompetencySystem.DTOs
{
    public class SendMessageDto
    {
        public int ReceiverId { get; set; }
        public string ReceiverType { get; set; }  // "doctor" или "patient"
        public string MessageText { get; set; }
    }
}
