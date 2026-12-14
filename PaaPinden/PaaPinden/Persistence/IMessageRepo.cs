using PaaPinden.Models;



namespace PaaPinden.Persistence
{
    public interface IMessageRepo
    {
        Task<Message?> GetMessageByIdAsync(int id);
        Task DeleteMessageAsync(int id);
        Task<List<Message>> GetConversationAsync(string userA, string userB);
        Task AddMessageAsync(Message message);
    }
}
