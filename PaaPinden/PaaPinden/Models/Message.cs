using PaaPinden.Data;

namespace PaaPinden.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string SenderId { get; set; } = "";
        public ApplicationUser? Sender { get; set; }
        public string ReceiverId { get; set; } = "";
        public ApplicationUser? Receiver { get; set; }
        public string Text { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.Now;
     
    }
}
