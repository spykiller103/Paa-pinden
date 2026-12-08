using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class MessageRepo : IMessageRepo
    {
        
        private readonly DbContextOptions<PaaPindenContext> _options;

        public MessageRepo(DbContextOptions<PaaPindenContext> options)
        {
            _options = options;
        }

        public async Task AddMessageAsync(Message message)
        {
            using var context = new PaaPindenContext(_options);
            context.Messages.Add(message);
            await context.SaveChangesAsync();
        }

        public Task DeleteMessageAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Message>> GetConversationAsync(string userA, string userB)
        {
            using var context = new PaaPindenContext(_options);
            return await context.Messages
                .Include(m => m.Receiver)
                .Include(m => m.Sender)
                .Where(m => (m.SenderId == userA && m.ReceiverId == userB) ||
                            (m.SenderId == userB && m.ReceiverId == userA))
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<Message?> GetMessageByIdAsync(int id)
        {
            using var context = new PaaPindenContext(_options);
            return await context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
