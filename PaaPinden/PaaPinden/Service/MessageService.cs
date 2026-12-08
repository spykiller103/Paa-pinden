using PaaPinden.Models;
using PaaPinden.Persistence;

namespace PaaPinden.Service
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepo _messageRepo;
        private readonly ICurrentUserService _currentUser;


        public MessageService(IMessageRepo messageRepo, ICurrentUserService currentUser)
        {
            _messageRepo = messageRepo;
            _currentUser = currentUser;
        }

        public async Task DeleteMessageAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Message>> GetConversationAsync(string userB)
        {
            var userA = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");
            return await _messageRepo.GetConversationAsync(userA, userB);
        }

     

        public async Task<Message?> GetMessageByIdAsync(int id)
        {
            var userA = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");
            return await _messageRepo.GetMessageByIdAsync(id);
        }




        public async Task<Message> SendMessageAsync(string receiverId, string text)
        {
            var sender = await _currentUser.GetUserIdAsync()
             ?? throw new UnauthorizedAccessException("Du skal være logget ind.");
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Beskeden er tom.");

            Message? message = new Message { SenderId = sender, ReceiverId = receiverId, Text = text.Trim() };
            await _messageRepo.AddMessageAsync(message);
            return message;
        }


      
    }
}
