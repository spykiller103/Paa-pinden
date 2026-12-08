using PaaPinden.Models;

namespace PaaPinden.Service
{
    public interface IMessageService
    {
        Task<Message?> GetMessageByIdAsync(int id);
        Task DeleteMessageAsync(int id);
        Task<Message> SendMessageAsync(string receiverId, string text);
        Task<List<Message>> GetConversationAsync(string userB);
        



    }
}
