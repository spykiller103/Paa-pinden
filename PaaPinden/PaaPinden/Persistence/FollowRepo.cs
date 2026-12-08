using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class FollowRepo : IFollowRepo
    {
        private readonly PaaPindenContext _context;

        public FollowRepo(PaaPindenContext context)
        {
            _context = context;
        }
        public async Task AddFollowAsync(ApplicationUser currentUser, ApplicationUser userToFollow)
        {
            Follow follow = new Follow(currentUser, userToFollow);

            _context.Follows.Add(follow);

            await _context.SaveChangesAsync();

        }
        public Task RemoveFollowAsync(ApplicationUser user, ApplicationUser userToUnfollow)
        {
            throw new NotImplementedException();
        }

        public Task<List<ApplicationUser>> GetFollowersAsync(ApplicationUser user)
        {
            throw new NotImplementedException();
        }

        public Task<List<ApplicationUser>> GetFollowingAsync(ApplicationUser user)
        {
            throw new NotImplementedException();
        }
    }
}
