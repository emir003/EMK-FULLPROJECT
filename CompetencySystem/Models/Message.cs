using System;

namespace CompetencySystem.Models
{
    public class Message
    {
        public int Id { get; set; }

        public int SenderId { get; set; }
        public string SenderType { get; set; }  // "patient" или "doctor"

        public int ReceiverId { get; set; }
        public string ReceiverType { get; set; }  // "patient" или "doctor"

        public string MessageText { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
